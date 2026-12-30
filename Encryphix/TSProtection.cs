using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ThreadingTimer = global::System.Threading.Timer;

namespace Encryphix
{
    internal class TSProtection
    {

        // Format v2: [Magic (8)] [Salt (16)] [FileType (1)] [ExtLength (4)] [Extension (Variable)] [IV (16)] [HMAC (32)] [CipherData]
        // ---------------------------------------------------------------------------------------------------------
        private const int IterationCount = 210_000;         // Modern PBKDF2 iteration count
        private const int SaltSize = 16;                    // Salt Size Count
        public const string ZipExtension = ".zip";          // ZIP Extension
        public const string EncryptedExtension = ".aes";    // Encryption Extension
        // ---------------------------------------------------------------------------------------------------------
        private const byte FileType_Single = 0x01;          // Single File Hex Code
        private const byte FileType_Folder = 0x02;          // Folder (ZIP) Hex Code
        // ---------------------------------------------------------------------------------------------------------
        private const int HMACSize = 32;                    // SHA-256 HMAC for integrity verification
        private const int AesKeySize = 32;                  // AES-256 key size
        private const int AesIvSize = 16;                   // AES IV size
        // ---------------------------------------------------------------------------------------------------------

        // ======================================================================================================
        // DECRYPT SESSION CACHE
        // ======================================================================================================

        public static class DecryptSessionCache
        {
            private static readonly Dictionary<string, (byte[] EncryptionKey, byte[] HMACKey, DateTime Expiry)> _cache = new Dictionary<string, (byte[], byte[], DateTime)>();
            private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);
            private static readonly object _lock = new object();
            private const int MaxCacheEntries = 64;
            private static readonly byte[] CacheSecret = NewCacheSecret();

            private static byte[] NewCacheSecret()
            {
                byte[] key = new byte[32];
                using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(key);
                return key;
            }

            private static string MakeCacheKey(string password, byte[] salt)
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                try
                {
                    // Bind keys to both salt and password without keeping a
                    // password string or an unkeyed password verifier in cache.
                    using (var hmac = new HMACSHA256(CacheSecret))
                    {
                        hmac.TransformBlock(salt, 0, salt.Length, null, 0);
                        hmac.TransformFinalBlock(passwordBytes, 0, passwordBytes.Length);
                        return Convert.ToBase64String(hmac.Hash);
                    }
                }
                finally { Array.Clear(passwordBytes, 0, passwordBytes.Length); }
            }

            private static void RemoveEntry(string key)
            {
                if (_cache.TryGetValue(key, out var old))
                {
                    Array.Clear(old.EncryptionKey, 0, old.EncryptionKey.Length);
                    Array.Clear(old.HMACKey, 0, old.HMACKey.Length);
                    _cache.Remove(key);
                }
            }

            public static (byte[] encKey, byte[] hmacKey) GetOrCreateKeys(string password, byte[] salt)
            {
                string cacheKey = MakeCacheKey(password, salt);

                lock (_lock)
                {
                    CleanExpiredEntries();

                    if (_cache.TryGetValue(cacheKey, out var cached) && cached.Expiry > DateTime.UtcNow)
                    {
                        byte[] encKeyCopy = new byte[cached.EncryptionKey.Length];
                        byte[] hmacKeyCopy = new byte[cached.HMACKey.Length];
                        Buffer.BlockCopy(cached.EncryptionKey, 0, encKeyCopy, 0, encKeyCopy.Length);
                        Buffer.BlockCopy(cached.HMACKey, 0, hmacKeyCopy, 0, hmacKeyCopy.Length);
                        return (encKeyCopy, hmacKeyCopy);
                    }

                    using (var keyDerivation = new Rfc2898DeriveBytes(password, salt, IterationCount, HashAlgorithmName.SHA512))
                    {
                        byte[] derivedKeyMaterial = keyDerivation.GetBytes(AesKeySize + HMACSize);
                        byte[] encKey = new byte[AesKeySize];
                        byte[] hmacKey = new byte[HMACSize];
                        Buffer.BlockCopy(derivedKeyMaterial, 0, encKey, 0, AesKeySize);
                        Buffer.BlockCopy(derivedKeyMaterial, AesKeySize, hmacKey, 0, HMACSize);
                        Array.Clear(derivedKeyMaterial, 0, derivedKeyMaterial.Length);

                        byte[] encKeyCache = new byte[AesKeySize];
                        byte[] hmacKeyCache = new byte[HMACSize];
                        Buffer.BlockCopy(encKey, 0, encKeyCache, 0, AesKeySize);
                        Buffer.BlockCopy(hmacKey, 0, hmacKeyCache, 0, HMACSize);
                        if (_cache.Count >= MaxCacheEntries)
                            RemoveEntry(_cache.OrderBy(kv => kv.Value.Expiry).First().Key);
                        _cache[cacheKey] = (encKeyCache, hmacKeyCache, DateTime.UtcNow + CacheLifetime);

                        return (encKey, hmacKey);
                    }
                }
            }

            private static void CleanExpiredEntries()
            {
                var expiredKeys = _cache.Where(kv => kv.Value.Expiry <= DateTime.UtcNow).Select(kv => kv.Key).ToList();
                foreach (var key in expiredKeys)
                {
                    RemoveEntry(key);
                }
            }

            public static void ClearCache()
            {
                lock (_lock)
                {
                    foreach (var (EncryptionKey, HMACKey, _) in _cache.Values)
                    {
                        Array.Clear(EncryptionKey, 0, EncryptionKey.Length);
                        Array.Clear(HMACKey, 0, HMACKey.Length);
                    }
                    _cache.Clear();
                }
            }
        }

        // ======================================================================================================
        // CRYPTO SESSION CLASS
        // ======================================================================================================

        public sealed class CryptoSession : IDisposable
        {
            public byte[] Salt { get; private set; }
            public byte[] EncryptionKey { get; private set; }
            public byte[] HMACKey { get; private set; }
            private bool _disposed = false;

            private CryptoSession(byte[] salt, byte[] encKey, byte[] hmacKey)
            {
                Salt = salt;
                EncryptionKey = encKey;
                HMACKey = hmacKey;
            }

            public static CryptoSession CreateFromPassword(string password)
            {
                if (string.IsNullOrWhiteSpace(password))
                    throw TagError(new ArgumentException(GetErrorMessage("InvalidPassword"), nameof(password)), "InvalidPassword");

                byte[] salt = new byte[SaltSize];
                using (var rng = RandomNumberGenerator.Create())
                    rng.GetBytes(salt);

                using (var keyDerivation = new Rfc2898DeriveBytes(password, salt, IterationCount, HashAlgorithmName.SHA512))
                {
                    byte[] derivedKeyMaterial = keyDerivation.GetBytes(AesKeySize + HMACSize);
                    byte[] encKey = new byte[AesKeySize];
                    byte[] hmacKey = new byte[HMACSize];
                    Buffer.BlockCopy(derivedKeyMaterial, 0, encKey, 0, AesKeySize);
                    Buffer.BlockCopy(derivedKeyMaterial, AesKeySize, hmacKey, 0, HMACSize);
                    Array.Clear(derivedKeyMaterial, 0, derivedKeyMaterial.Length);
                    return new CryptoSession(salt, encKey, hmacKey);
                }
            }

            internal void EnsureActive()
            {
                if (_disposed) throw TagError(new InvalidOperationException(GetErrorMessage("InvalidSession")), "InvalidSession");
            }

            public void Dispose()
            {
                if (!_disposed)
                {
                    if (EncryptionKey != null) Array.Clear(EncryptionKey, 0, EncryptionKey.Length);
                    if (HMACKey != null) Array.Clear(HMACKey, 0, HMACKey.Length);
                    if (Salt != null) Array.Clear(Salt, 0, Salt.Length);
                    _disposed = true;
                }
            }
        }

        // ======================================================================================================
        // MODULE USER FRIENDLY MESSAGE SEND
        // ======================================================================================================

        public static Func<string, string> GetErrorMessage = key =>
        {
            var messages = EncryphixMain.TSProtectionErrorMessages.Messages;
            if (!string.IsNullOrEmpty(key) && messages != null &&
                messages.TryGetValue(key, out var msg) && !string.IsNullOrEmpty(msg) && msg != "N/A Langs")
                return msg;
            if (messages != null && messages.TryGetValue("UnknownError", out msg) &&
                !string.IsNullOrEmpty(msg) && msg != "N/A Langs")
                return msg;
            return key ?? "UnknownError";
        };

        // ======================================================================================================
        // FILE OPERATIONS: authenticated staging, no overwrite, verified source deletion.
        // Format v2 explicitly identifies and authenticates the header; older formats are not accepted.
        // ======================================================================================================
        private static readonly byte[] FormatMagic = Encoding.ASCII.GetBytes("TSENC002");
        private const int MaxExtensionBytes = 1024;
        private const int CopyBufferSize = 65536;
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);

        private static T TagError<T>(T error, string key) where T : Exception
        {
            error.Data["EncryphixSecurityKey"] = key;
            return error;
        }

        internal static IOException FileError(string key, Exception inner = null)
        {
            return TagError(new IOException(GetErrorMessage(key), inner), key);
        }

        private static string ParentOf(string path)
        {
            return Path.GetDirectoryName(path) ?? throw FileError("UnsafePath");
        }

        private static bool IsWithin(string path, string directory)
        {
            string parent = directory.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal)
                ? directory : directory + Path.DirectorySeparatorChar;
            return string.Equals(path, directory, StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith(parent, StringComparison.OrdinalIgnoreCase);
        }

        private static string PrepareOutputFile(string path)
        {
            string full = TSSafeFileSystem.Normalize(path);
            TSSafeFileSystem.EnsureExistingPath(ParentOf(full), true);
            if (File.Exists(full) || Directory.Exists(full)) throw FileError("ExistingOutput");
            return full;
        }

        private static void PublishFile(string staged, string output)
        {
            PrepareOutputFile(output);
            TSSafeFileSystem.EnsureExistingPath(staged, false);
            // Same volume, no overwrite: File.Move also fails closed if another process
            // creates the destination after the preflight check.
            File.Move(staged, output);
        }

        private static void PublishFolder(string staged, string output)
        {
            PrepareOutputFile(output);
            TSSafeFileSystem.EnsureExistingPath(staged, true);
            Directory.Move(staged, output);
        }

        private sealed class Tree
        {
            internal readonly List<string> Directories = new List<string>();
            internal readonly List<string> Files = new List<string>();
        }

        private static Tree InspectTree(string path, CancellationToken cancellation, bool archiveSource = false)
        {
            string root = TSSafeFileSystem.Normalize(path);
            TSSafeFileSystem.EnsureExistingPath(root, true);
            var tree = new Tree();
            int entryCount = 0;
            var pending = new Stack<string>();
            pending.Push(root);
            while (pending.Count > 0)
            {
                cancellation.ThrowIfCancellationRequested();
                string dir = pending.Pop();
                TSSafeFileSystem.EnsureExistingPath(dir, true);
                tree.Directories.Add(dir);
                foreach (string entry in Directory.EnumerateFileSystemEntries(dir))
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (archiveSource && ++entryCount > TSSafeArchive.MaxEntries)
                        throw FileError("ArchiveLimit");
                    string full = TSSafeFileSystem.Normalize(entry);
                    bool isDirectory = (File.GetAttributes(full) & FileAttributes.Directory) != 0;
                    TSSafeFileSystem.EnsureExistingPath(full, isDirectory);
                    if (isDirectory) pending.Push(full); else tree.Files.Add(full);
                }
            }
            return tree;
        }

        internal static long InspectFolderSize(string path, CancellationToken cancellation)
        {
            long total = 0;
            int entryCount = 0;
            var pending = new Stack<string>();
            pending.Push(TSSafeFileSystem.Normalize(path));
            while (pending.Count > 0)
            {
                cancellation.ThrowIfCancellationRequested();
                string dir = pending.Pop();
                TSSafeFileSystem.EnsureExistingPath(dir, true);
                foreach (string entry in Directory.EnumerateFileSystemEntries(dir))
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (++entryCount > TSSafeArchive.MaxEntries) throw FileError("ArchiveLimit");
                    bool directory = (File.GetAttributes(entry) & FileAttributes.Directory) != 0;
                    TSSafeFileSystem.EnsureExistingPath(entry, directory);
                    if (directory) pending.Push(entry);
                    else total = TSSafeArchive.ValidateExtractedBudget(total, new FileInfo(entry).Length);
                }
            }
            return total;
        }

        private sealed class RecordedSource
        {
            internal TSSafeFileSystem.SourceSnapshot Snapshot;
            internal byte[] Digest;
        }

        private static void RemoveEmptyDirectories(IEnumerable<string> directories)
        {
            bool kept = false;
            foreach (string path in directories.OrderByDescending(x => x.Length))
            {
                if (!Directory.Exists(path)) continue;
                try
                {
                    TSSafeFileSystem.EnsureExistingPath(path, true);
                    // Never recursively remove a source; newly arrived entries must survive.
                    Directory.Delete(path, false);
                }
                catch (IOException) { kept = true; }
                catch (UnauthorizedAccessException) { kept = true; }
            }
            if (kept) throw FileError("OutputSavedOriginalKept");
        }

        private static void DeleteRecorded(IEnumerable<RecordedSource> sources, bool overwrite,
            CancellationToken cancellation, IEnumerable<string> directories = null)
        {
            bool kept = false;
            Exception cause = null;
            foreach (var record in sources)
            {
                try { TSSafeFileSystem.DeleteVerified(record.Snapshot, record.Digest, overwrite, cancellation); }
                catch (Exception ex) { kept = true; if (cause == null) cause = ex; }
                finally { Array.Clear(record.Digest, 0, record.Digest.Length); }
                if (cancellation.IsCancellationRequested) break;
            }
            if (directories != null && !cancellation.IsCancellationRequested)
            {
                try { RemoveEmptyDirectories(directories); }
                catch (Exception ex) { kept = true; if (cause == null) cause = ex; }
            }
            if (kept || cancellation.IsCancellationRequested)
                throw FileError("OutputSavedOriginalKept", cause);
        }

        private static RecordedSource RecordSource(FileStream stream, string path)
        {
            var snap = TSSafeFileSystem.Capture(stream, path);
            TSSafeFileSystem.RequireSingleLink(snap);
            return new RecordedSource { Snapshot = snap };
        }

        private static void CopyData(Stream input, Stream output, byte[] buffer, CancellationToken cancellation,
            Action<long> reportBytes = null, HashAlgorithm digest = null)
        {
            try
            {
                int read;
                while (true)
                {
                    cancellation.ThrowIfCancellationRequested();
                    read = input.Read(buffer, 0, buffer.Length);
                    if (read == 0) break;
                    output.Write(buffer, 0, read);
                    digest?.TransformBlock(buffer, 0, read, null, 0);
                    reportBytes?.Invoke(read);
                }
                digest?.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
            }
            finally { Array.Clear(buffer, 0, buffer.Length); }
        }

        private static int Percent(long done, long total, int maximum)
        {
            if (total <= 0) return maximum;
            return (int)Math.Min(maximum, Math.Max(0, (done / (double)total) * maximum));
        }

        private static void FinalProgress(Action<int> progress)
        {
            // Output is already committed; a presentation callback cannot undo it.
            try { progress?.Invoke(100); } catch { }
        }

        private static void CleanupStage(string stage, bool plaintext, bool committed)
        {
            if (stage == null || !Directory.Exists(stage)) return;
            try
            {
                var tree = InspectTree(stage, CancellationToken.None);
                foreach (string file in tree.Files)
                {
                    if (plaintext) SecureDeleteFile(file);
                    else
                    {
                        TSSafeFileSystem.EnsureExistingPath(file, false);
                        File.Delete(file);
                    }
                }
                foreach (string dir in tree.Directories.OrderByDescending(x => x.Length))
                {
                    TSSafeFileSystem.EnsureExistingPath(dir, true);
                    Directory.Delete(dir, false);
                }
            }
            catch (Exception ex)
            {
                string key = committed ? "OutputSavedCleanupFailed" : "CleanupFailed";
                var error = TagError(new IOException(GetErrorMessage(key) + Environment.NewLine + stage, ex), key);
                error.Data["EncryphixCleanupPath"] = stage;
                throw error;
            }
        }

        private static void ValidateMetadata(byte type, string extension)
        {
            if (type != FileType_Single && type != FileType_Folder)
                throw FileError("InvalidMetadata");
            if (extension == null || extension.Length > 255 || StrictUtf8.GetByteCount(extension) > MaxExtensionBytes)
                throw FileError("InvalidMetadata");
            if (extension.Length != 0 && (extension[0] != '.' || extension.Length == 1 ||
                extension.EndsWith(".", StringComparison.Ordinal) || extension.EndsWith(" ", StringComparison.Ordinal) ||
                extension.Any(c => char.IsControl(c) || "\\/:*?\"<>|".IndexOf(c) >= 0)))
                throw FileError("InvalidMetadata");
            if (type == FileType_Folder && !string.Equals(extension, ZipExtension, StringComparison.OrdinalIgnoreCase))
                throw FileError("InvalidMetadata");
        }

        private sealed class EncryptedHeader
        {
            internal byte[] Salt, Metadata, IV, Mac;
            internal byte Type;
            internal string Extension;
            internal long CipherStart, CipherLength;
        }

        private static byte[] ReadExactly(Stream stream, int length, string error)
        {
            byte[] bytes = new byte[length];
            int offset = 0;
            while (offset < length)
            {
                int read = stream.Read(bytes, offset, length - offset);
                if (read == 0) throw FileError(error);
                offset += read;
            }
            return bytes;
        }

        private static EncryptedHeader ReadHeader(FileStream input)
        {
            input.Position = 0;
            var h = new EncryptedHeader();
            byte[] magic = ReadExactly(input, FormatMagic.Length, "UnsupportedFormat");
            if (!ConstantEquals(magic, FormatMagic)) throw FileError("UnsupportedFormat");
            h.Salt = ReadExactly(input, SaltSize, "SaltReadError");
            byte[] type = ReadExactly(input, 1, "FileTypeReadError");
            byte[] len = ReadExactly(input, 4, "ExtLengthReadError");
            int length = BitConverter.ToInt32(len, 0);
            if (length < 0 || length > MaxExtensionBytes ||
                input.Length - input.Position < (long)length + AesIvSize + HMACSize + 16)
                throw FileError("InvalidExtensionLength");
            byte[] extension = ReadExactly(input, length, "ExtensionReadError");
            try { h.Extension = StrictUtf8.GetString(extension); }
            catch (DecoderFallbackException ex) { throw FileError("InvalidMetadata", ex); }
            h.Type = type[0];
            ValidateMetadata(h.Type, h.Extension);
            h.IV = ReadExactly(input, AesIvSize, "IVReadError");
            h.Metadata = type.Concat(len).Concat(extension).Concat(h.IV).ToArray();
            h.Mac = ReadExactly(input, HMACSize, "HMACReadError");
            h.CipherStart = input.Position;
            h.CipherLength = input.Length - input.Position;
            if (h.CipherLength <= 0 || h.CipherLength % AesIvSize != 0)
                throw FileError("InvalidMetadata");
            return h;
        }

        private static bool ConstantEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length) return false;
            int different = 0;
            for (int i = 0; i < left.Length; i++) different |= left[i] ^ right[i];
            return different == 0;
        }

        private static byte[] Authenticate(FileStream input, EncryptedHeader h, byte[] key,
            bool recordDigest, CancellationToken cancellation, Action<int> progress)
        {
            using (var mac = new HMACSHA256(key))
            using (var digest = recordDigest ? SHA256.Create() : null)
            {
                mac.TransformBlock(FormatMagic, 0, FormatMagic.Length, null, 0);
                mac.TransformBlock(h.Salt, 0, h.Salt.Length, null, 0);
                mac.TransformBlock(h.Metadata, 0, h.Metadata.Length, null, 0);
                if (digest != null)
                {
                    digest.TransformBlock(FormatMagic, 0, FormatMagic.Length, null, 0);
                    digest.TransformBlock(h.Salt, 0, h.Salt.Length, null, 0);
                    digest.TransformBlock(h.Metadata, 0, h.Metadata.Length, null, 0);
                    digest.TransformBlock(h.Mac, 0, h.Mac.Length, null, 0);
                }
                byte[] buffer = new byte[CopyBufferSize];
                long done = 0;
                int last = -1;
                input.Position = h.CipherStart;
                try
                {
                    while (done < h.CipherLength)
                    {
                        cancellation.ThrowIfCancellationRequested();
                        int read = input.Read(buffer, 0, (int)Math.Min(buffer.Length, h.CipherLength - done));
                        if (read == 0) throw FileError("CorruptedFileOrTampered");
                        mac.TransformBlock(buffer, 0, read, null, 0);
                        digest?.TransformBlock(buffer, 0, read, null, 0);
                        done += read;
                        int pc = Percent(done, h.CipherLength, 35);
                        if (pc != last) { last = pc; progress?.Invoke(pc); }
                    }
                    mac.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                    if (!ConstantEquals(mac.Hash, h.Mac))
                        throw TagError(new InvalidDataException(GetErrorMessage("CorruptedFileOrTampered")), "CorruptedFileOrTampered");
                    digest?.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                    return digest?.Hash;
                }
                finally { Array.Clear(buffer, 0, buffer.Length); }
            }
        }

        // Encrypt and MAC ciphertext in a single write pass; do not reread a
        // freshly written ciphertext merely to compute its tag.
        private sealed class AuthenticatedWriter : Stream
        {
            private readonly Stream target;
            private readonly HMACSHA256 mac;
            internal AuthenticatedWriter(Stream target, HMACSHA256 mac) { this.target = target; this.mac = mac; }
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override void Flush() => target.Flush();
            public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count)
            {
                if (count == 0) return;
                target.Write(buffer, offset, count);
                mac.TransformBlock(buffer, offset, count, null, 0);
            }
        }

        // Framework ZipArchive's streaming writer still queries Position while
        // emitting central-directory records. Track the logical plaintext byte
        // count without exposing a seek operation or creating a plaintext ZIP.
        private sealed class PositionWriter : Stream
        {
            private readonly Stream target;
            private long position;
            internal PositionWriter(Stream target) { this.target = target; }
            public override bool CanRead => false;
            public override bool CanSeek => false;
            public override bool CanWrite => true;
            public override long Length => position;
            public override long Position { get => position; set => throw new NotSupportedException(); }
            public override void Flush() => target.Flush();
            public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException();
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
            public override void SetLength(long value) => throw new NotSupportedException();
            public override void Write(byte[] buffer, int offset, int count)
            {
                target.Write(buffer, offset, count);
                position = checked(position + count);
            }
        }

        private static void WriteEncrypted(string staged, CryptoSession session, byte type, string extension,
            Action<Stream> writePlaintext, CancellationToken cancellation, bool verifyBeforeDelete)
        {
            if (session == null) throw FileError("InvalidSession");
            session.EnsureActive();
            ValidateMetadata(type, extension);
            byte[] ext = StrictUtf8.GetBytes(extension);
            using (var output = new FileStream(staged, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None,
                CopyBufferSize, FileOptions.SequentialScan))
            using (var aes = Aes.Create())
            using (var mac = new HMACSHA256(session.HMACKey))
            {
                aes.Key = session.EncryptionKey;
                aes.GenerateIV();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                byte[] metadata = new[] { type }.Concat(BitConverter.GetBytes(ext.Length)).Concat(ext).Concat(aes.IV).ToArray();
                output.Write(FormatMagic, 0, FormatMagic.Length);
                output.Write(session.Salt, 0, SaltSize);
                output.Write(metadata, 0, metadata.Length);
                mac.TransformBlock(FormatMagic, 0, FormatMagic.Length, null, 0);
                mac.TransformBlock(session.Salt, 0, session.Salt.Length, null, 0);
                mac.TransformBlock(metadata, 0, metadata.Length, null, 0);
                long macPosition = output.Position;
                output.Write(new byte[HMACSize], 0, HMACSize);
                using (var writer = new AuthenticatedWriter(output, mac))
                using (var crypto = new CryptoStream(writer, aes.CreateEncryptor(), CryptoStreamMode.Write, true))
                {
                    writePlaintext(crypto);
                    cancellation.ThrowIfCancellationRequested();
                    crypto.FlushFinalBlock();
                }
                mac.TransformFinalBlock(Array.Empty<byte>(), 0, 0);
                output.Position = macPosition;
                output.Write(mac.Hash, 0, HMACSize);
                output.Flush(true);
            }
            if (verifyBeforeDelete)
            {
                // Read back and authenticate the complete, durable staged output
                // before any source deletion is eligible.
                using (var input = TSSafeFileSystem.OpenRead(staged))
                {
                    var header = ReadHeader(input);
                    if (!ConstantEquals(header.Salt, session.Salt))
                        throw FileError("CorruptedFileOrTampered");
                    Authenticate(input, header, session.HMACKey, false, cancellation, null);
                }
            }
        }

        internal static void EncryptFileTransaction(string inputFile, string outputFile, CryptoSession session,
            bool deleteOriginal, CancellationToken cancellation, Action<int> progress)
        {
            string source = TSSafeFileSystem.Normalize(inputFile), output = PrepareOutputFile(outputFile);
            string extension = Path.GetExtension(source);
            ValidateMetadata(FileType_Single, extension);
            string stage = null;
            bool committed = false;
            RecordedSource record = null;
            try
            {
                stage = TSSafeFileSystem.CreatePrivateDirectory(ParentOf(output));
                string staged = Path.Combine(stage, "encrypted.tmp");
                using (var input = TSSafeFileSystem.OpenRead(source))
                using (var digest = deleteOriginal ? SHA256.Create() : null)
                {
                    if (deleteOriginal) record = RecordSource(input, source);
                    long done = 0, length = input.Length;
                    int last = -1;
                    WriteEncrypted(staged, session, FileType_Single, extension, target =>
                    {
                        CopyData(input, target, new byte[CopyBufferSize], cancellation, count =>
                        {
                            done += count;
                            int pc = Percent(done, length, 90);
                            if (pc != last) { last = pc; progress?.Invoke(pc); }
                        }, digest);
                        if (done != length) throw FileError("SourceChanged");
                    }, cancellation, deleteOriginal);
                    if (record != null) record.Digest = digest.Hash;
                }
                cancellation.ThrowIfCancellationRequested();
                PublishFile(staged, output);
                committed = true;
                if (record != null) DeleteRecorded(new[] { record }, true, cancellation);
                FinalProgress(progress);
            }
            finally
            {
                if (record?.Digest != null) Array.Clear(record.Digest, 0, record.Digest.Length);
                CleanupStage(stage, false, committed);
            }
        }

        internal static void EncryptFolderTransaction(string folderPath, string outputDirectory, CryptoSession session,
            bool deleteOriginal, CompressionLevel compressionLevel, CancellationToken cancellation, Action<int> progress)
        {
            string source = TSSafeFileSystem.Normalize(folderPath);
            string outputDir = TSSafeFileSystem.Normalize(string.IsNullOrWhiteSpace(outputDirectory)
                ? ParentOf(source) : outputDirectory);
            TSSafeFileSystem.EnsureExistingPath(outputDir, true);
            if (IsWithin(outputDir, source)) throw FileError("OutputInsideSource");
            string name = Path.GetFileName(source);
            if (string.IsNullOrEmpty(name)) throw FileError("UnsafePath");
            string output = PrepareOutputFile(GetUniquePath(Path.Combine(outputDir, name + EncryptedExtension)));
            var tree = InspectTree(source, cancellation, true);
            long total = 0;
            var expectedLengths = new Dictionary<string, long>(StringComparer.Ordinal);
            foreach (string file in tree.Files)
            {
                cancellation.ThrowIfCancellationRequested();
                long length = new FileInfo(file).Length;
                total = TSSafeArchive.ValidateExtractedBudget(total, length);
                expectedLengths.Add(file, length);
            }
            // The writer must never emit an archive that its own reader would
            // refuse to extract because of entry count, names or expansion limits.
            TSSafeArchive.ValidateCreationPlan(
                tree.Directories.Skip(1).Select(dir => (dir.Substring(source.Length).TrimStart(Path.DirectorySeparatorChar).Replace(Path.DirectorySeparatorChar, (char)47) + "/", true, 0L))
                .Concat(tree.Files.Select(file => (file.Substring(source.Length).TrimStart(Path.DirectorySeparatorChar).Replace(Path.DirectorySeparatorChar, (char)47), false, expectedLengths[file]))),
                cancellation);
            var records = new List<RecordedSource>();
            string stage = null;
            bool committed = false;
            try
            {
                stage = TSSafeFileSystem.CreatePrivateDirectory(outputDir);
                string staged = Path.Combine(stage, "encrypted.tmp");
                long done = 0;
                int last = -1;
                byte[] buffer = new byte[CopyBufferSize];
                // ZipArchive in Create mode accepts non-seekable streams. The
                // ZIP goes straight into the AES writer, never into a plaintext file.
                WriteEncrypted(staged, session, FileType_Folder, ZipExtension, target =>
                {
                    using (var zipWriter = new PositionWriter(target))
                    using (var archive = new ZipArchive(zipWriter, ZipArchiveMode.Create, true))
                    {
                        foreach (string directory in tree.Directories.Skip(1))
                        {
                            cancellation.ThrowIfCancellationRequested();
                            TSSafeFileSystem.EnsureExistingPath(directory, true);
                            archive.CreateEntry(directory.Substring(source.Length).TrimStart('\\').Replace('\\', '/') + "/");
                        }
                        foreach (string file in tree.Files)
                        {
                            cancellation.ThrowIfCancellationRequested();
                            using (var input = TSSafeFileSystem.OpenRead(file))
                            using (var digest = deleteOriginal ? SHA256.Create() : null)
                            {
                                var record = deleteOriginal ? RecordSource(input, file) : null;
                                long length = input.Length, fileDone = 0;
                                if (length != expectedLengths[file]) throw FileError("SourceChanged");
                                var entry = archive.CreateEntry(file.Substring(source.Length).TrimStart('\\').Replace('\\', '/'), compressionLevel);
                                // ZIP timestamps are restricted to the DOS range.
                                DateTime lastWrite = File.GetLastWriteTime(file);
                                if (lastWrite.Year >= 1980 && lastWrite.Year <= 2107) entry.LastWriteTime = lastWrite;
                                using (var entryStream = entry.Open())
                                    CopyData(input, entryStream, buffer, cancellation, count =>
                                    {
                                        fileDone += count; done += count;
                                        int pc = Percent(done, total, 90);
                                        if (pc != last) { last = pc; progress?.Invoke(pc); }
                                    }, digest);
                                if (fileDone != length) throw FileError("SourceChanged");
                                if (record != null) { record.Digest = digest.Hash; records.Add(record); }
                            }
                        }
                    }
                }, cancellation, deleteOriginal);
                cancellation.ThrowIfCancellationRequested();
                PublishFile(staged, output);
                committed = true;
                if (deleteOriginal) DeleteRecorded(records, true, cancellation, tree.Directories);
                FinalProgress(progress);
            }
            finally
            {
                foreach (var record in records) if (record.Digest != null) Array.Clear(record.Digest, 0, record.Digest.Length);
                CleanupStage(stage, false, committed);
            }
        }

        private sealed class DecryptedData
        {
            internal EncryptedHeader Header;
            internal RecordedSource Record;
        }

        private static DecryptedData DecryptToStage(string inputFile, string staged, string password,
            bool deleteOriginal, CancellationToken cancellation, Action<int> progress)
        {
            if (string.IsNullOrWhiteSpace(password)) throw TagError(new ArgumentException(GetErrorMessage("InvalidPassword")), "InvalidPassword");
            byte[] encKey = null, macKey = null;
            RecordedSource record = null;
            try
            {
                using (var input = TSSafeFileSystem.OpenRead(inputFile))
                {
                    if (deleteOriginal) record = RecordSource(input, inputFile);
                    var h = ReadHeader(input);
                    (encKey, macKey) = DecryptSessionCache.GetOrCreateKeys(password, h.Salt);
                    byte[] digest = Authenticate(input, h, macKey, record != null, cancellation, progress);
                    if (record != null) record.Digest = digest;
                    cancellation.ThrowIfCancellationRequested();
                    input.Position = h.CipherStart;
                    using (var aes = Aes.Create())
                    {
                        aes.Key = encKey; aes.IV = h.IV;
                        aes.Mode = CipherMode.CBC; aes.Padding = PaddingMode.PKCS7;
                        using (var crypto = new CryptoStream(input, aes.CreateDecryptor(), CryptoStreamMode.Read, true))
                        using (var output = new FileStream(staged, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                            CopyBufferSize, FileOptions.SequentialScan))
                        {
                            long done = 0; int last = -1;
                            CopyData(crypto, output, new byte[CopyBufferSize], cancellation, count =>
                            {
                                done += count;
                                int pc = 35 + Percent(done, h.CipherLength, 45);
                                if (pc != last) { last = pc; progress?.Invoke(pc); }
                            });
                            output.Flush(true);
                        }
                    }
                    return new DecryptedData { Header = h, Record = record };
                }
            }
            catch
            {
                if (record?.Digest != null) Array.Clear(record.Digest, 0, record.Digest.Length);
                throw;
            }
            finally
            {
                if (encKey != null) Array.Clear(encKey, 0, encKey.Length);
                if (macKey != null) Array.Clear(macKey, 0, macKey.Length);
            }
        }

        internal static string DecryptAndPublish(string inputFile, string outputDirectory, string password,
            bool deleteOriginal, CancellationToken cancellation, Action<int> progress)
        {
            string input = TSSafeFileSystem.Normalize(inputFile), outputDir = TSSafeFileSystem.Normalize(outputDirectory);
            TSSafeFileSystem.EnsureExistingPath(outputDir, true);
            string stage = null;
            bool committed = false;
            DecryptedData result = null;
            try
            {
                stage = TSSafeFileSystem.CreatePrivateDirectory(outputDir);
                string staged = Path.Combine(stage, "plaintext.tmp");
                result = DecryptToStage(input, staged, password, deleteOriginal, cancellation, progress);
                string name = Path.GetFileNameWithoutExtension(input);
                if (string.IsNullOrWhiteSpace(name)) throw FileError("UnsafePath");
                string output;
                if (result.Header.Type == FileType_Folder)
                {
                    output = GetUniquePath(Path.Combine(outputDir, name));
                    string extracted = Path.Combine(stage, "contents");
                    Directory.CreateDirectory(extracted);
                    TSSafeArchive.Extract(staged, extracted, cancellation, value => progress?.Invoke(80 + value / 5));
                    cancellation.ThrowIfCancellationRequested();
                    PublishFolder(extracted, output);
                }
                else
                {
                    output = GetUniquePath(Path.Combine(outputDir, name + result.Header.Extension));
                    cancellation.ThrowIfCancellationRequested();
                    PublishFile(staged, output);
                }
                committed = true;
                if (result.Record != null) DeleteRecorded(new[] { result.Record }, false, cancellation);
                FinalProgress(progress);
                return output;
            }
            finally
            {
                if (result?.Record?.Digest != null) Array.Clear(result.Record.Digest, 0, result.Record.Digest.Length);
                CleanupStage(stage, true, committed);
            }
        }

        // Only delete the exact captured file with a matching digest. No recursive
        // source deletion by pathname, and no write through hard links.
        private static RecordedSource SnapshotForRemoval(string path)
        {
            using (var input = TSSafeFileSystem.OpenRead(path))
            using (var sha = SHA256.Create())
            {
                var record = RecordSource(input, path);
                record.Digest = sha.ComputeHash(input);
                return record;
            }
        }

        public static void SecureDeleteFile(string path)
        {
            if (!File.Exists(path)) return;
            DeleteRecorded(new[] { SnapshotForRemoval(path) }, true, CancellationToken.None);
        }

        public static string GetUniquePath(string originalPath)
        {
            string full = TSSafeFileSystem.Normalize(originalPath);
            string parent = ParentOf(full);
            TSSafeFileSystem.EnsureExistingPath(parent, true);
            string name = Path.GetFileNameWithoutExtension(full);
            string ext = Path.GetExtension(full);
            string candidate = full;
            int index = 1;
            while (File.Exists(candidate) || Directory.Exists(candidate))
            {
                candidate = Path.Combine(parent, name + "_" + index + ext);
                index = checked(index + 1);
            }
            return candidate;
        }


        // ============================================================
        // CLIPBOARD SECURITY: private metadata and token-based cleanup
        // ============================================================

        public static class TSClipboardSecurity
        {
            private const int ClearDelayMs = 30000;
            private static Exception ClipboardError(string key, string message)
            {
                var error = new InvalidOperationException(message);
                error.Data["EncryphixSecurityLanguageKey"] = key;
                return error;
            }
            private const int RetryCount = 10;
            private const int RetryDelayMs = 25;
            internal const uint UnicodeTextFormat = 13;
            internal const string ExcludeFormat = "ExcludeClipboardContentFromMonitorProcessing";
            internal const string HistoryFormat = "CanIncludeInClipboardHistory";
            internal const string CloudFormat = "CanUploadToCloudClipboard";
            internal const string TokenFormat = "Encryphix.ClipboardOwnership.v1";
            private static readonly object ClipboardGate = new object();
            private static readonly IClipboardPort Native = new NativeClipboardPort();
            private static Ownership current;
            private static ThreadingTimer clearTimer;

            internal sealed class Ownership
            {
                internal readonly byte[] Token;
                internal readonly uint Format;
                internal readonly uint Sequence;
                internal readonly IntPtr Owner;
                private int remainingClearRetries = 5;

                // The timer and explicit cleanup share one bounded retry budget per copy.
                internal int NextClearRetryDelay()
                {
                    if (remainingClearRetries <= 0) return Timeout.Infinite;
                    remainingClearRetries--;
                    return 2000;
                }

                internal Ownership(byte[] token, uint format, uint sequence, IntPtr owner)
                {
                    Token = token;
                    Format = format;
                    Sequence = sequence;
                    Owner = owner;
                }
            }

            internal interface IClipboardPort
            {
                uint Register(string name);
                bool Open(IntPtr owner);
                bool Close();
                bool Empty();
                bool Set(uint format, byte[] bytes);
                byte[] ReadToken(uint format);
                uint Sequence { get; }
                IntPtr Owner { get; }
            }

            internal static byte[] EncodeClipboardText(string text)
            {
                if (text == null) throw new ArgumentNullException(nameof(text));
                if (text.IndexOf('\0') >= 0)
                    throw ClipboardError("invalid_text_encoding", "Clipboard text contains an embedded null.");
                try
                {
                    // CF_UNICODETEXT is UTF-16LE with a terminating NUL.
                    byte[] result = new byte[checked(text.Length * 2 + 2)];
                    try
                    {
                        new UnicodeEncoding(false, false, true).GetBytes(text, 0, text.Length, result, 0);
                        return result;
                    }
                    catch
                    {
                        Array.Clear(result, 0, result.Length);
                        throw;
                    }
                }
                catch (EncoderFallbackException ex)
                {
                    ex.Data["EncryphixSecurityLanguageKey"] = "invalid_text_encoding";
                    throw;
                }
            }

            private static bool OpenWithRetry(IClipboardPort port, IntPtr owner)
            {
                for (int i = 0; i < RetryCount; i++)
                {
                    if (port.Open(owner)) return true;
                    if (i + 1 < RetryCount) Thread.Sleep(RetryDelayMs);
                }
                return false;
            }

            internal static Ownership Publish(IClipboardPort port, IntPtr owner, byte[] textBytes)
            {
                if (owner == IntPtr.Zero) throw ClipboardError("operation_failed", "A clipboard owner window is required.");
                uint exclude = port.Register(ExcludeFormat);
                uint history = port.Register(HistoryFormat);
                uint cloud = port.Register(CloudFormat);
                uint marker = port.Register(TokenFormat);
                if (exclude == 0 || history == 0 || cloud == 0 || marker == 0)
                    throw ClipboardError("operation_failed", "Clipboard privacy formats could not be registered.");

                byte[] token = new byte[16];
                using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(token);
                if (!OpenWithRetry(port, owner))
                    throw ClipboardError("operation_failed", "The clipboard is busy.");

                bool emptied = false;
                bool published = false;
                uint publicationSequence = 0;
                try
                {
                    if (!port.Empty())
                        throw ClipboardError("operation_failed", "Clipboard could not be emptied.");
                    emptied = true;
                    // Publish all privacy metadata and the random marker before plaintext.
                    if (!port.Set(exclude, new byte[] { 1, 0, 0, 0 }) ||
                        !port.Set(history, new byte[4]) ||
                        !port.Set(cloud, new byte[4]) ||
                        !port.Set(marker, token) ||
                        !port.Set(UnicodeTextFormat, textBytes))
                        throw ClipboardError("operation_failed", "Secure clipboard publication failed.");
                    publicationSequence = port.Sequence;
                    if (publicationSequence == 0)
                        throw ClipboardError("operation_failed", "Clipboard sequence could not be read.");
                    published = true;
                }
                finally
                {
                    try
                    {
                        if (emptied && !published) port.Empty();
                    }
                    finally
                    {
                        if (!port.Close())
                        {
                            // Nothing else can replace clipboard data while our open lock is held.
                            // If closure failed, remove any published secret before retrying close.
                            try
                            {
                                if (emptied) port.Empty();
                            }
                            finally { port.Close(); }
                            throw ClipboardError("operation_failed", "Clipboard could not be closed.");
                        }
                    }
                }
                // Windows can synthesize additional clipboard formats when CloseClipboard
                // commits the transaction. Capture the committed sequence, not the open transaction.
                uint committedSequence = port.Sequence;
                return new Ownership(token, marker, committedSequence == 0 ? publicationSequence : committedSequence, owner);
            }

            internal static bool TryClear(IClipboardPort port, Ownership owned)
            {
                if (owned == null) return true;
                if (!OpenWithRetry(port, IntPtr.Zero)) return false;
                try
                {
                    // Verify under the same open lock used to clear. Never read plaintext.
                    uint sequence = port.Sequence;
                    if (sequence == 0) return false;
                    if (sequence != owned.Sequence) return true;
                    // Do not adopt a replacement published by another window between
                    // closing the write transaction and reading the committed sequence.
                    IntPtr actualOwner = port.Owner;
                    if (actualOwner != IntPtr.Zero && actualOwner != owned.Owner) return true;
                    byte[] token = port.ReadToken(owned.Format);
                    if (token == null) return false;
                    if (token.Length != owned.Token.Length) return true;
                    int difference = 0;
                    for (int i = 0; i < token.Length; i++)
                        difference |= token[i] ^ owned.Token[i];
                    if (difference != 0) return true;
                    return port.Empty();
                }
                finally
                {
                    port.Close();
                }
            }

            public static void CopyText(string text) => CopyTextCore(text, GetActiveWindow());

            private static void CopyTextCore(string text, IntPtr owner)
            {
                byte[] bytes = EncodeClipboardText(text);
                try
                {
                    lock (ClipboardGate)
                    {
                        Ownership owned = Publish(Native, owner, bytes);
                        clearTimer?.Dispose();
                        current = owned;
                        clearTimer = new ThreadingTimer(OnClearDue, owned, ClearDelayMs, Timeout.Infinite);
                    }
                }
                finally
                {
                    Array.Clear(bytes, 0, bytes.Length);
                }
            }

            private static void OnClearDue(object state)
            {
                lock (ClipboardGate)
                {
                    if (!ReferenceEquals(state, current)) return;
                    ClearCurrent();
                }
            }

            private static void ClearCurrent()
            {
                clearTimer?.Dispose();
                clearTimer = null;
                try
                {
                    if (TryClear(Native, current)) current = null;
                }
                catch { }

                // Retry transient contention with token-only state, never plaintext.
                // After the bounded budget, retain the token for explicit lock/exit cleanup.
                if (current != null)
                {
                    int delay = current.NextClearRetryDelay();
                    if (delay != Timeout.Infinite)
                        clearTimer = new ThreadingTimer(OnClearDue, current, delay, Timeout.Infinite);
                }
            }

            public static void ClearOwnClipboardIfPresent()
            {
                lock (ClipboardGate) ClearCurrent();
            }

            private static readonly ConditionalWeakTable<TextBoxBase, ProtectedTextBox> ProtectedBoxes =
                new ConditionalWeakTable<TextBoxBase, ProtectedTextBox>();

            public static void ProtectTextBox(TextBoxBase textBox, Action onCopyFailed, Func<string, string> localize, Func<bool> canCopy = null)
            {
                if (textBox == null) throw new ArgumentNullException(nameof(textBox));
                if (localize == null) throw new ArgumentNullException(nameof(localize));
                ProtectedBoxes.GetValue(textBox, box => new ProtectedTextBox(box, onCopyFailed, localize, canCopy));
            }

            internal enum EditAction { None, Copy, Cut, Paste, SelectAll, Undo, Delete }

            internal static EditAction ClassifyEditKey(Keys key, bool control, bool shift, bool alt)
            {
                if (alt) return !control && !shift && key == Keys.Back ? EditAction.Undo : EditAction.None;
                if (control && !shift)
                {
                    if (key == Keys.C || key == Keys.Insert) return EditAction.Copy;
                    if (key == Keys.X) return EditAction.Cut;
                    if (key == Keys.V) return EditAction.Paste;
                    if (key == Keys.A) return EditAction.SelectAll;
                    if (key == Keys.Z) return EditAction.Undo;
                }
                if (!control && shift)
                {
                    if (key == Keys.Delete) return EditAction.Cut;
                    if (key == Keys.Insert) return EditAction.Paste;
                }
                return EditAction.None;
            }

            internal static bool IsCopyAllowed(bool masked, bool readOnly, bool cut, int selectedLength)
            {
                return !masked && selectedLength > 0 && (!cut || !readOnly);
            }

            private sealed class ProtectedTextBox : NativeWindow, IMessageFilter
            {
                private readonly TextBoxBase box;
                private readonly Action onCopyFailed;
                private readonly Func<string, string> localize;
                private readonly Func<bool> canCopy;
                private readonly ContextMenuStrip menu = new ContextMenuStrip();
                private readonly ToolStripMenuItem undo = new ToolStripMenuItem();
                private readonly ToolStripMenuItem delete = new ToolStripMenuItem();
                private readonly ToolStripMenuItem copy = new ToolStripMenuItem();
                private readonly ToolStripMenuItem cut = new ToolStripMenuItem();
                private readonly ToolStripMenuItem paste = new ToolStripMenuItem();
                private readonly ToolStripMenuItem selectAll = new ToolStripMenuItem();

                internal ProtectedTextBox(TextBoxBase textBox, Action failed, Func<string, string> translate, Func<bool> allowed)
                {
                    box = textBox;
                    onCopyFailed = failed;
                    localize = translate;
                    canCopy = allowed;
                    // Disable native shortcuts/context actions; provide secure replacements.
                    box.ShortcutsEnabled = false;
                    menu.Items.AddRange(new ToolStripItem[] { undo, new ToolStripSeparator(), cut, copy, paste, delete, new ToolStripSeparator(), selectAll });
                    undo.Click += (s, e) => Perform(EditAction.Undo);
                    delete.Click += (s, e) => Perform(EditAction.Delete);
                    cut.Click += (s, e) => Perform(EditAction.Cut);
                    copy.Click += (s, e) => Perform(EditAction.Copy);
                    paste.Click += (s, e) => Perform(EditAction.Paste);
                    selectAll.Click += (s, e) => Perform(EditAction.SelectAll);
                    menu.Opening += (s, e) =>
                    {
                        undo.Text = localize("clipboard_menu_undo");
                        delete.Text = localize("clipboard_menu_delete");
                        cut.Text = localize("clipboard_menu_cut");
                        copy.Text = localize("clipboard_menu_copy");
                        paste.Text = localize("clipboard_menu_paste");
                        selectAll.Text = localize("clipboard_menu_select_all");
                        undo.Enabled = !box.ReadOnly && box.CanUndo;
                        delete.Enabled = !box.ReadOnly && box.SelectionLength > 0;
                        copy.Enabled = SessionAllowsCopy && IsCopyAllowed(Masked, box.ReadOnly, false, box.SelectionLength);
                        cut.Enabled = SessionAllowsCopy && IsCopyAllowed(Masked, box.ReadOnly, true, box.SelectionLength);
                        paste.Enabled = !box.ReadOnly;
                        selectAll.Enabled = box.TextLength > 0;
                    };
                    box.ContextMenuStrip = menu;
                    box.HandleCreated += HandleCreated;
                    box.HandleDestroyed += HandleDestroyed;
                    Application.AddMessageFilter(this);
                    box.Disposed += (s, e) => { Application.RemoveMessageFilter(this); if (Handle != IntPtr.Zero) ReleaseHandle(); menu.Dispose(); };
                    if (box.IsHandleCreated) AssignHandle(box.Handle);
                }

                private bool SessionAllowsCopy => canCopy == null || canCopy();

                private bool Masked
                {
                    get
                    {
                        return box is TextBox text && (text.UseSystemPasswordChar || text.PasswordChar != '\0');
                    }
                }

                private void HandleCreated(object sender, EventArgs e)
                {
                    if (Handle != IntPtr.Zero) ReleaseHandle();
                    AssignHandle(box.Handle);
                }

                private void HandleDestroyed(object sender, EventArgs e)
                {
                    if (Handle != IntPtr.Zero) ReleaseHandle();
                }

                private void Perform(EditAction action)
                {
                    if (action == EditAction.Undo) { if (!box.ReadOnly && box.CanUndo) box.Undo(); return; }
                    if (action == EditAction.Delete) { if (!box.ReadOnly && box.SelectionLength > 0) box.SelectedText = string.Empty; return; }
                    if (action == EditAction.SelectAll) { box.SelectAll(); return; }
                    if (action == EditAction.Paste) { if (!box.ReadOnly) box.Paste(); return; }
                    bool isCut = action == EditAction.Cut;
                    if (!SessionAllowsCopy || !IsCopyAllowed(Masked, box.ReadOnly, isCut, box.SelectionLength)) return;
                    try
                    {
                        CopyTextCore(box.SelectedText, box.Handle);
                        if (isCut) box.SelectedText = string.Empty;
                    }
                    catch { onCopyFailed?.Invoke(); }
                }

                // The filter runs before WinForms shortcut preprocessing, which may
                // consume keys when ShortcutsEnabled is false.
                public bool PreFilterMessage(ref Message m)
                {
                    if (m.HWnd != Handle || Handle == IntPtr.Zero) return false;
                    if (m.Msg == 0x0100 || m.Msg == 0x0104)
                    {
                        Keys modifiers = Control.ModifierKeys;
                        EditAction action = ClassifyEditKey((Keys)m.WParam.ToInt32(),
                            (modifiers & Keys.Control) != 0, (modifiers & Keys.Shift) != 0, (modifiers & Keys.Alt) != 0);
                        if (action != EditAction.None) { Perform(action); return true; }
                    }
                    if (m.Msg == 0x0102)
                    {
                        int ch = m.WParam.ToInt32();
                        if (ch == 1 || ch == 3 || ch == 22 || ch == 24 || ch == 26) return true;
                    }
                    return false;
                }

                protected override void WndProc(ref Message m)
                {
                    const int WM_CUT = 0x0300, WM_COPY = 0x0301, WM_KEYDOWN = 0x0100, WM_CHAR = 0x0102, WM_CONTEXTMENU = 0x007B;
                    if (m.Msg == WM_COPY || m.Msg == WM_CUT)
                    {
                        Perform(m.Msg == WM_COPY ? EditAction.Copy : EditAction.Cut);
                        return;
                    }
                    if (m.Msg == WM_KEYDOWN)
                    {
                        Keys modifiers = Control.ModifierKeys;
                        EditAction action = ClassifyEditKey((Keys)m.WParam.ToInt32(), (modifiers & Keys.Control) != 0,
                            (modifiers & Keys.Shift) != 0, (modifiers & Keys.Alt) != 0);
                        if (action != EditAction.None) { Perform(action); return; }
                    }
                    if (m.Msg == WM_CHAR)
                    {
                        int ch = m.WParam.ToInt32();
                        // TranslateMessage can queue these after the handled keydown.
                        if (ch == 1 || ch == 3 || ch == 22 || ch == 24 || ch == 26) return;
                    }
                    if (m.Msg == WM_CONTEXTMENU)
                    {
                        long coordinates = m.LParam.ToInt64();
                        int x = unchecked((short)(coordinates & 0xffff));
                        int y = unchecked((short)((coordinates >> 16) & 0xffff));
                        var point = x == -1 && y == -1 ? new Point(0, box.Height) :
                            box.PointToClient(new Point(x, y));
                        menu.Show(box, point);
                        return;
                    }
                    base.WndProc(ref m);
                }
            }

            private sealed class NativeClipboardPort : IClipboardPort
            {
                public uint Register(string name) => RegisterClipboardFormat(name);
                public bool Open(IntPtr owner) => OpenClipboard(owner);
                public bool Close() => CloseClipboard();
                public bool Empty() => EmptyClipboard();
                public uint Sequence => GetClipboardSequenceNumber();
                public IntPtr Owner => GetClipboardOwner();

                public bool Set(uint format, byte[] bytes)
                {
                    IntPtr memory = GlobalAlloc(0x0042, new UIntPtr((uint)bytes.Length)); // GMEM_MOVEABLE | GMEM_ZEROINIT
                    if (memory == IntPtr.Zero) return false;
                    try
                    {
                        IntPtr pointer = GlobalLock(memory);
                        if (pointer == IntPtr.Zero) return false;
                        try { Marshal.Copy(bytes, 0, pointer, bytes.Length); }
                        finally { GlobalUnlock(memory); }
                        if (SetClipboardData(format, memory) == IntPtr.Zero) return false;
                        memory = IntPtr.Zero; // ownership passed to Windows
                        return true;
                    }
                    finally
                    {
                        if (memory != IntPtr.Zero)
                        {
                            IntPtr pointer = GlobalLock(memory);
                            if (pointer != IntPtr.Zero)
                            {
                                try
                                {
                                    for (int i = 0; i < bytes.Length; i++) Marshal.WriteByte(pointer, i, 0);
                                }
                                finally { GlobalUnlock(memory); }
                            }
                            GlobalFree(memory);
                        }
                    }
                }

                public byte[] ReadToken(uint format)
                {
                    IntPtr memory = GetClipboardData(format);
                    if (memory == IntPtr.Zero || GlobalSize(memory).ToUInt64() < 16) return null;
                    IntPtr pointer = GlobalLock(memory);
                    if (pointer == IntPtr.Zero) return null;
                    try
                    {
                        var result = new byte[16];
                        Marshal.Copy(pointer, result, 0, result.Length);
                        return result;
                    }
                    finally { GlobalUnlock(memory); }
                }
            }

            [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
            private static extern uint RegisterClipboardFormat(string format);
            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool OpenClipboard(IntPtr owner);
            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool CloseClipboard();
            [DllImport("user32.dll", SetLastError = true)]
            private static extern bool EmptyClipboard();
            [DllImport("user32.dll", SetLastError = true)]
            private static extern IntPtr SetClipboardData(uint format, IntPtr memory);
            [DllImport("user32.dll", SetLastError = true)]
            private static extern IntPtr GetClipboardData(uint format);
            [DllImport("user32.dll")]
            private static extern uint GetClipboardSequenceNumber();
            [DllImport("user32.dll")]
            private static extern IntPtr GetClipboardOwner();
            [DllImport("user32.dll")]
            private static extern IntPtr GetActiveWindow();
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr GlobalAlloc(uint flags, UIntPtr size);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr GlobalLock(IntPtr memory);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern bool GlobalUnlock(IntPtr memory);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern IntPtr GlobalFree(IntPtr memory);
            [DllImport("kernel32.dll", SetLastError = true)]
            private static extern UIntPtr GlobalSize(IntPtr memory);
        }


    }
}
