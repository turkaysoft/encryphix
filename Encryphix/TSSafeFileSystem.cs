using Microsoft.Win32.SafeHandles;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace Encryphix
{
    // Windows filesystem operations that never follow reparse points or delete
    // a pathname selected earlier without rechecking its opened file identity.
    internal static class TSSafeFileSystem
    {
        private const uint InvalidAttributes = uint.MaxValue;
        private const uint DirectoryAttribute = 0x10;
        private const uint ReparseAttribute = 0x400;
        private const uint OpenExisting = 3;
        private const uint OpenReparsePoint = 0x00200000;
        private const uint SequentialScan = 0x08000000;
        private const uint BackupSemantics = 0x02000000;
        private const uint GenericRead = 0x80000000;
        private const uint GenericWrite = 0x40000000;
        private const uint DeleteAccess = 0x00010000;
        private const int BufferSize = 65536;

        private static IOException Error(string key, Exception inner = null)
        {
            var error = new IOException(TSProtection.GetErrorMessage(key), inner);
            error.Data["EncryphixSecurityKey"] = key;
            return error;
        }

        private static IOException NativeError(string key)
        {
            return Error(key, new Win32Exception(Marshal.GetLastWin32Error()));
        }

        private static bool ReservedName(string component)
        {
            string stem = component.Split('.')[0].ToUpperInvariant();
            if (stem == "CON" || stem == "PRN" || stem == "AUX" || stem == "NUL" ||
                stem == "CONIN$" || stem == "CONOUT$") return true;
            return stem.Length == 4 && (stem.StartsWith("COM", StringComparison.Ordinal) ||
                stem.StartsWith("LPT", StringComparison.Ordinal)) &&
                ("123456789¹²³".IndexOf(stem[3]) >= 0);
        }

        internal static string Normalize(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw Error("UnsafePath");
            string value = path.Replace('/', '\\');
            if (value.StartsWith(@"\\?\", StringComparison.Ordinal) || value.StartsWith(@"\\.\", StringComparison.Ordinal) ||
                value.StartsWith(@"\??\", StringComparison.Ordinal))
                throw Error("UnsafePath");
            // Require an absolute drive or UNC path, never drive-relative or
            // current-directory-relative paths; reject ambiguous DOS names.
            bool drive = value.Length >= 3 && ((value[0] >= 'A' && value[0] <= 'Z') || (value[0] >= 'a' && value[0] <= 'z')) && value[1] == ':' && value[2] == '\\';
            bool unc = value.StartsWith(@"\\", StringComparison.Ordinal);
            if (!drive && !unc) throw Error("UnsafePath");
            if (value.IndexOf(':', drive ? 2 : 0) >= 0) throw Error("UnsafePath");
            string components = drive ? value.Substring(3) : value.Substring(2);
            foreach (string part in components.Split('\\'))
            {
                if (part.Length == 0) continue;
                if (part == "." || part == ".." || part.EndsWith(".", StringComparison.Ordinal) ||
                    part.EndsWith(" ", StringComparison.Ordinal) || ReservedName(part) ||
                    part.Any(ch => ch < 32 || "<>:\"|?*".IndexOf(ch) >= 0))
                    throw Error("UnsafePath");
            }
            try
            {
                string full = Path.GetFullPath(value);
                string root = Path.GetPathRoot(full);
                if (string.IsNullOrEmpty(root)) throw Error("UnsafePath");
                while (full.Length > root.Length && full.EndsWith("\\", StringComparison.Ordinal))
                    full = full.Substring(0, full.Length - 1);
                return full;
            }
            catch (ArgumentException ex) { throw Error("UnsafePath", ex); }
            catch (NotSupportedException ex) { throw Error("UnsafePath", ex); }
            catch (PathTooLongException ex) { throw Error("UnsafePath", ex); }
        }

        internal static void EnsureExistingPath(string path, bool directory)
        {
            string full = Normalize(path);
            string root = Path.GetPathRoot(full);
            string current = root;
            uint attributes = GetFileAttributes(current);
            if (attributes == InvalidAttributes) throw NativeError("UnsafePath");
            if ((attributes & ReparseAttribute) != 0 || (attributes & DirectoryAttribute) == 0)
                throw Error("UnsafePath");
            string[] parts = full.Substring(root.Length).Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                current = Path.Combine(current, parts[i]);
                attributes = GetFileAttributes(current);
                if (attributes == InvalidAttributes) throw NativeError("UnsafePath");
                if ((attributes & ReparseAttribute) != 0)
                    throw Error("UnsafePath");
                bool requiredDirectory = i + 1 < parts.Length || directory;
                if (((attributes & DirectoryAttribute) != 0) != requiredDirectory)
                    throw Error("UnsafePath");
            }
            if (parts.Length == 0 && !directory) throw Error("UnsafePath");
        }

        private static SafeFileHandle OpenVerifiedHandle(string path, uint access, uint share, bool directory)
        {
            string full = Normalize(path);
            EnsureExistingPath(full, directory);
            var handle = CreateFile(full, access, share, IntPtr.Zero, OpenExisting,
                OpenReparsePoint | (directory ? BackupSemantics : SequentialScan), IntPtr.Zero);
            if (handle.IsInvalid)
            {
                int error = Marshal.GetLastWin32Error();
                handle.Dispose();
                throw Error("UnsafePath", new Win32Exception(error));
            }
            try
            {
                VerifyOpenedPath(handle, full, directory);
                return handle;
            }
            catch { handle.Dispose(); throw; }
        }

        private static void VerifyOpenedPath(SafeFileHandle handle, string full, bool directory)
        {
            EnsureExistingPath(full, directory);
            if (!GetFileInformationByHandle(handle, out FileInformation info)) throw NativeError("UnsafePath");
            if ((info.FileAttributes & ReparseAttribute) != 0 ||
                (((info.FileAttributes & DirectoryAttribute) != 0) != directory))
                throw Error("UnsafePath");
            var result = new StringBuilder(32768);
            uint length = GetFinalPathNameByHandle(handle, result, (uint)result.Capacity, 0);
            if (length == 0 || length >= result.Capacity) throw NativeError("UnsafePath");
            string actual = result.ToString();
            if (actual.StartsWith(@"\\?\UNC\", StringComparison.OrdinalIgnoreCase))
                actual = @"\\" + actual.Substring(8);
            else if (actual.StartsWith(@"\\?\", StringComparison.Ordinal))
                actual = actual.Substring(4);
            // Reject a different opened target, including short-name/reparse aliases.
            if (!string.Equals(Normalize(actual), full, StringComparison.OrdinalIgnoreCase))
                throw Error("UnsafePath");
        }

        internal static FileStream OpenRead(string path)
        {
            SafeFileHandle handle = OpenVerifiedHandle(path, GenericRead, 1, false); // FILE_SHARE_READ
            try { return new FileStream(handle, FileAccess.Read, BufferSize, false); }
            catch { handle.Dispose(); throw; }
        }

        internal sealed class SourceSnapshot
        {
            internal string Path { get; }
            internal long Length { get; }
            private readonly FileInformation info;
            private readonly FileIdentity identity;

            private SourceSnapshot(string path, FileInformation file, FileIdentity id)
            {
                Path = path;
                info = file;
                identity = id;
                Length = checked((long)(((ulong)file.FileSizeHigh << 32) | file.FileSizeLow));
            }

            internal uint Links => info.NumberOfLinks;
            internal bool Matches(SourceSnapshot other)
            {
                return other != null && string.Equals(Path, other.Path, StringComparison.OrdinalIgnoreCase) &&
                    identity.VolumeSerialNumber == other.identity.VolumeSerialNumber &&
                    identity.FileIdLow == other.identity.FileIdLow &&
                    identity.FileIdHigh == other.identity.FileIdHigh &&
                    info.VolumeSerialNumber == other.info.VolumeSerialNumber &&
                    info.FileIndexHigh == other.info.FileIndexHigh && info.FileIndexLow == other.info.FileIndexLow &&
                    info.LastWriteTimeLow == other.info.LastWriteTimeLow &&
                    info.LastWriteTimeHigh == other.info.LastWriteTimeHigh &&
                    info.CreationTimeLow == other.info.CreationTimeLow &&
                    info.CreationTimeHigh == other.info.CreationTimeHigh &&
                    Length == other.Length && Links == other.Links;
            }

            internal static SourceSnapshot FromHandle(SafeFileHandle handle, string full)
            {
                VerifyOpenedPath(handle, full, false);
                if (!GetFileInformationByHandle(handle, out FileInformation info) ||
                    !GetFileInformationByHandleEx(handle, 18, out FileIdentity id, (uint)Marshal.SizeOf(typeof(FileIdentity))))
                    throw NativeError("UnsafePath");
                if (info.NumberOfLinks == 0 || (id.FileIdLow == 0 && id.FileIdHigh == 0))
                    throw Error("UnsafePath");
                return new SourceSnapshot(full, info, id);
            }
        }

        internal static SourceSnapshot Capture(FileStream stream, string path)
        {
            if (stream == null || !stream.CanRead) throw Error("UnsafePath");
            return SourceSnapshot.FromHandle(stream.SafeFileHandle, Normalize(path));
        }

        internal static void RequireSingleLink(SourceSnapshot snapshot)
        {
            if (snapshot == null || snapshot.Links != 1) throw Error("UnsafeLink");
        }

        private static bool SameDigest(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int difference = 0;
            for (int i = 0; i < a.Length; i++) difference |= a[i] ^ b[i];
            return difference == 0;
        }

        internal static void DeleteVerified(SourceSnapshot snapshot, byte[] sha256, bool overwrite, CancellationToken cancellation)
        {
            if (snapshot == null || sha256 == null || sha256.Length != 32) throw Error("SourceChanged");
            RequireSingleLink(snapshot);
            cancellation.ThrowIfCancellationRequested();
            SafeFileHandle handle;
            try { handle = OpenVerifiedHandle(snapshot.Path, GenericRead | GenericWrite | DeleteAccess, 0, false); }
            catch (IOException ex) { throw Error("SourceChanged", ex); }
            using (handle)
            using (var stream = new FileStream(handle, FileAccess.ReadWrite, BufferSize, false))
            {
                SourceSnapshot actual = Capture(stream, snapshot.Path);
                RequireSingleLink(actual);
                if (!snapshot.Matches(actual)) throw Error("SourceChanged");
                byte[] buffer = new byte[BufferSize];
                try
                {
                    using (SHA256 hash = SHA256.Create())
                    {
                        long total = 0;
                        int read;
                        while ((read = stream.Read(buffer, 0, buffer.Length)) != 0)
                        {
                            cancellation.ThrowIfCancellationRequested();
                            hash.TransformBlock(buffer, 0, read, buffer, 0);
                            total += read;
                        }
                        hash.TransformFinalBlock(new byte[0], 0, 0);
                        byte[] digest = hash.Hash;
                        try
                        {
                            if (total != snapshot.Length || !SameDigest(sha256, digest))
                                throw Error("SourceChanged");
                        }
                        finally { if (digest != null) Array.Clear(digest, 0, digest.Length); }
                    }
                    actual = Capture(stream, snapshot.Path);
                    RequireSingleLink(actual);
                    if (!snapshot.Matches(actual)) throw Error("SourceChanged");
                    using (RandomNumberGenerator rng = overwrite ? RandomNumberGenerator.Create() : null)
                    {
                        cancellation.ThrowIfCancellationRequested();
                        // Mark this exact exclusive handle for deletion before any
                        // overwrite. If the OS denies DELETE, no content is changed.
                        byte disposition = 1;
                        if (!SetFileInformationByHandle(handle, 4, ref disposition, 1))
                            throw NativeError("CleanupFailed");
                        if (overwrite)
                        {
                            // No cancellation after the irreversible step. Existing
                            // handle stays valid until close; no pathname deletion.
                            try
                            {
                                stream.Position = 0;
                                long remaining = snapshot.Length;
                                while (remaining > 0)
                                {
                                    rng.GetBytes(buffer);
                                    int count = (int)Math.Min(remaining, buffer.Length);
                                    stream.Write(buffer, 0, count);
                                    remaining -= count;
                                }
                                stream.Flush(true);
                            }
                            catch (Exception ex) { throw Error("CleanupFailed", ex); }
                        }
                    }
                }
                finally { Array.Clear(buffer, 0, buffer.Length); }
            }
        }

        internal static string CreatePrivateDirectory(string parent)
        {
            string full = Normalize(parent);
            EnsureExistingPath(full, true);
            string path = Path.Combine(full, ".encryphix-" + Guid.NewGuid().ToString("N"));
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var user = identity.User ?? throw Error("UnsafePath");
                var security = new DirectorySecurity();
                security.SetOwner(user);
                security.SetAccessRuleProtection(true, false);
                security.AddAccessRule(new FileSystemAccessRule(user, FileSystemRights.FullControl,
                    InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
                    PropagationFlags.None, AccessControlType.Allow));
                byte[] bytes = security.GetSecurityDescriptorBinaryForm();
                GCHandle pinned = GCHandle.Alloc(bytes, GCHandleType.Pinned);
                try
                {
                    var attributes = new SecurityAttributes
                    {
                        Length = Marshal.SizeOf(typeof(SecurityAttributes)),
                        SecurityDescriptor = pinned.AddrOfPinnedObject()
                    };
                    if (!CreateDirectory(path, ref attributes)) throw NativeError("UnsafePath");
                }
                finally { pinned.Free(); }

                // Verify before any caller puts plaintext in the new directory.
                using (var handle = OpenVerifiedHandle(path, 0, 1 | 2, true))
                {
                    var actual = Directory.GetAccessControl(path);
                    if (!actual.AreAccessRulesProtected || !user.Equals(actual.GetOwner(typeof(SecurityIdentifier))))
                        throw Error("UnsafePath");
                    bool fullControl = false;
                    foreach (FileSystemAccessRule rule in actual.GetAccessRules(true, true, typeof(SecurityIdentifier)))
                    {
                        if (rule.AccessControlType != AccessControlType.Allow) continue;
                        if (!user.Equals(rule.IdentityReference)) throw Error("UnsafePath");
                        if ((rule.FileSystemRights & FileSystemRights.FullControl) == FileSystemRights.FullControl &&
                            (rule.InheritanceFlags & (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit)) ==
                            (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit))
                            fullControl = true;
                    }
                    if (!fullControl) throw Error("UnsafePath");
                    VerifyOpenedPath(handle, path, true);
                }
                return path;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct FileInformation
        {
            internal uint FileAttributes;
            internal uint CreationTimeLow, CreationTimeHigh;
            internal uint LastAccessTimeLow, LastAccessTimeHigh;
            internal uint LastWriteTimeLow, LastWriteTimeHigh;
            internal uint VolumeSerialNumber, FileSizeHigh, FileSizeLow, NumberOfLinks, FileIndexHigh, FileIndexLow;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct FileIdentity
        {
            internal ulong VolumeSerialNumber, FileIdLow, FileIdHigh;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SecurityAttributes
        {
            internal int Length;
            internal IntPtr SecurityDescriptor;
            [MarshalAs(UnmanagedType.Bool)] internal bool InheritHandle;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetFileAttributes(string path);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern SafeFileHandle CreateFile(string path, uint access, uint share, IntPtr attributes,
            uint disposition, uint flags, IntPtr template);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetFinalPathNameByHandle(SafeFileHandle handle, StringBuilder path, uint capacity, uint flags);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetFileInformationByHandle(SafeFileHandle file, out FileInformation information);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetFileInformationByHandleEx(SafeFileHandle file, int kind, out FileIdentity information, uint size);
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetFileInformationByHandle(SafeFileHandle file, int kind, ref byte information, uint size);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateDirectory(string path, ref SecurityAttributes attributes);
    }
}
