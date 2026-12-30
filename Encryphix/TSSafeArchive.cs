using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Encryphix
{
    // Extract only to a newly created, private staging directory. The caller owns
    // cleanup and publication of that staging directory after successful extraction.
    internal static class TSSafeArchive
    {
        internal const int MaxEntries = 100000;
        private const int MaxPathCharacters = 32767;
        private const int MaxComponentCharacters = 255;
        private const int MaxPathDepth = 1024;
        private const int MaxPathNodes = 1000000;
        private const long MaxPathMetadataBytes = 256L * 1024 * 1024;
        internal const long MaxExtractedBytes = 1024L * 1024 * 1024 * 1024;
        private const string ErrorKey = "EncryphixSafeArchiveError";
        private static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(false, true);
        private static readonly char[] InvalidNameCharacters = Path.GetInvalidFileNameChars();
        private static readonly HashSet<string> ReservedDevices = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL", "CLOCK$", "CONIN$", "CONOUT$",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
            "COM¹", "COM²", "COM³", "LPT¹", "LPT²", "LPT³"
        };

        private sealed class Node
        {
            internal string Name;
            internal bool Directory;
            internal bool Explicit;
        }
        private sealed class PlannedEntry
        {
            internal ZipArchiveEntry Entry;
            internal string[] Components;
            internal bool Directory;
            internal long Length;
        }

        private static InvalidDataException ArchiveError(string key, Exception inner = null)
        {
            var error = new InvalidDataException(TSProtection.GetErrorMessage(key), inner);
            error.Data[ErrorKey] = key;
            return error;
        }
        private static IOException PathError(Exception inner = null)
        {
            var error = new IOException(TSProtection.GetErrorMessage("UnsafePath"), inner);
            error.Data[ErrorKey] = "UnsafePath";
            return error;
        }

        internal static long ValidateExtractedBudget(long accumulated, long additional)
        {
            if (accumulated < 0 || additional < 0 || accumulated > MaxExtractedBytes ||
                additional > MaxExtractedBytes - accumulated)
                throw ArchiveError("ArchiveLimit");
            return accumulated + additional;
        }

        private static void ValidateComponent(string component)
        {
            if (string.IsNullOrEmpty(component) || component == "." || component == ".." ||
                component.Length > MaxComponentCharacters || component.EndsWith(".", StringComparison.Ordinal) ||
                component.EndsWith(" ", StringComparison.Ordinal) ||
                component.IndexOfAny(InvalidNameCharacters) >= 0 ||
                component.IndexOfAny(new[] { ':', '<', '>', '"', '|', '?', '*', '\0' }) >= 0 ||
                component.Any(char.IsControl))
                throw ArchiveError("UnsafeArchive");

            // Windows reserves device names even with an extension and accepts some
            // legacy superscript forms. Reject the stem conservatively.
            int dot = component.IndexOf('.');
            string stem = (dot >= 0 ? component.Substring(0, dot) : component).TrimEnd(' ', '.');
            if (ReservedDevices.Contains(stem)) throw ArchiveError("UnsafeArchive");
            try { StrictUtf8.GetByteCount(component); }
            catch (EncoderFallbackException ex) { throw ArchiveError("UnsafeArchive", ex); }
        }

        private static string[] ValidateEntryName(ZipArchiveEntry entry, out bool directory)
        {
            string name = entry.FullName;
            if (string.IsNullOrEmpty(name) || name.Length > MaxPathCharacters ||
                name[0] == '/' || name[0] == '\\')
                throw ArchiveError("UnsafeArchive");

            uint attributes = unchecked((uint)entry.ExternalAttributes);
            uint unixType = (attributes >> 16) & 0xF000;
            bool directoryMarker = name.EndsWith("/", StringComparison.Ordinal) || name.EndsWith("\\", StringComparison.Ordinal);
            bool directoryAttribute = (attributes & 0x10) != 0 || unixType == 0x4000;

            // Only ordinary files and directories. Never create links, reparse points,
            // sockets, devices, FIFO entries, or Windows volume-label objects.
            if ((attributes & (0x400u | 0x40u | 0x8u)) != 0 ||
                (unixType != 0 && unixType != 0x8000 && unixType != 0x4000) ||
                (unixType == 0x8000 && (directoryMarker || directoryAttribute)))
                throw ArchiveError("UnsafeArchive");

            directory = directoryMarker || directoryAttribute;
            return ValidateNameComponents(name, directoryMarker);
        }

        private static string[] ValidateNameComponents(string name, bool directoryMarker)
        {
            if (string.IsNullOrEmpty(name) || name.Length > MaxPathCharacters ||
                name[0] == '/' || name[0] == '\\')
                throw ArchiveError("UnsafeArchive");
            string normalized = name.Replace('\\', '/');
            if (directoryMarker) normalized = normalized.Substring(0, normalized.Length - 1);
            string[] components = normalized.Split('/');
            if (components.Length == 0 || components.Length > MaxPathDepth)
                throw ArchiveError("ArchiveLimit");
            foreach (string component in components) ValidateComponent(component);
            return components;
        }

        private static void AddPathNodes(Dictionary<string, Node> nodes, string[] components, bool directory, ref long metadataBytes)
        {
            string current = "";
            for (int i = 0; i < components.Length; i++)
            {
                current = current.Length == 0 ? components[i] : current + "\\" + components[i];
                bool leaf = i == components.Length - 1;
                bool nodeDirectory = !leaf || directory;
                if (nodes.TryGetValue(current, out Node node))
                {
                    // Detect case aliases at every depth, even implicit parents.
                    if (!StringComparer.Ordinal.Equals(node.Name, current) || node.Directory != nodeDirectory ||
                        (leaf && node.Explicit))
                        throw ArchiveError("UnsafeArchive");
                    if (leaf) node.Explicit = true;
                }
                else
                {
                    metadataBytes += (long)current.Length * sizeof(char);
                    if (nodes.Count >= MaxPathNodes || metadataBytes > MaxPathMetadataBytes) throw ArchiveError("ArchiveLimit");
                    nodes.Add(current, new Node { Name = current, Directory = nodeDirectory, Explicit = leaf });
                }
            }
        }

        // Validate exactly the names and advertised lengths that the creator will
        // write, before it creates a ZIP or accepts any destructive operation.
        internal static void ValidateCreationPlan(IEnumerable<(string Name, bool Directory, long Length)> entries,
            CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            if (entries == null) throw new ArgumentNullException(nameof(entries));
            var nodes = new Dictionary<string, Node>(StringComparer.OrdinalIgnoreCase);
            int count = 0;
            long totalBytes = 0, metadataBytes = 0;
            foreach (var entry in entries)
            {
                cancellation.ThrowIfCancellationRequested();
                if (++count > MaxEntries) throw ArchiveError("ArchiveLimit");
                string name = entry.Name;
                if (string.IsNullOrEmpty(name) || name.IndexOf('\\') >= 0 ||
                    entry.Directory != name.EndsWith("/", StringComparison.Ordinal) ||
                    (entry.Directory && entry.Length != 0))
                    throw ArchiveError("UnsafeArchive");
                string[] components = ValidateNameComponents(name, entry.Directory);
                metadataBytes += (long)name.Length * sizeof(char);
                if (metadataBytes > MaxPathMetadataBytes) throw ArchiveError("ArchiveLimit");
                AddPathNodes(nodes, components, entry.Directory, ref metadataBytes);
                totalBytes = ValidateExtractedBudget(totalBytes, entry.Length);
            }
            cancellation.ThrowIfCancellationRequested();
        }

        private static string FullChildPath(string root, string[] components)
        {
            string relative = string.Join(Path.DirectorySeparatorChar.ToString(), components);
            try
            {
                string result = Path.GetFullPath(Path.Combine(root, relative));
                if (result.Length > MaxPathCharacters ||
                    !result.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                    throw ArchiveError("UnsafeArchive");
                return result;
            }
            catch (ArgumentException ex) { throw ArchiveError("UnsafeArchive", ex); }
            catch (NotSupportedException ex) { throw ArchiveError("UnsafeArchive", ex); }
            catch (PathTooLongException ex) { throw ArchiveError("UnsafeArchive", ex); }
        }

        private static List<PlannedEntry> BuildPlan(ZipArchive archive, string root, CancellationToken cancellation, out long totalBytes)
        {
            cancellation.ThrowIfCancellationRequested();
            if (archive.Entries.Count > MaxEntries) throw ArchiveError("ArchiveLimit");
            var plan = new List<PlannedEntry>(archive.Entries.Count);
            var nodes = new Dictionary<string, Node>(StringComparer.OrdinalIgnoreCase);
            totalBytes = 0;
            long metadataBytes = 0;
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                cancellation.ThrowIfCancellationRequested();
                string[] components = ValidateEntryName(entry, out bool directory);
                metadataBytes += (long)entry.FullName.Length * sizeof(char);
                if (metadataBytes > MaxPathMetadataBytes) throw ArchiveError("ArchiveLimit");
                // Validate every final path before creating any file, then build an
                // independent case-insensitive node tree to catch parent conflicts.
                FullChildPath(root, components);
                AddPathNodes(nodes, components, directory, ref metadataBytes);
                long length = entry.Length;
                if (directory && length != 0) throw ArchiveError("UnsafeArchive");
                if (length > 0 && entry.CompressedLength == 0) throw ArchiveError("UnsafeArchive");
                totalBytes = ValidateExtractedBudget(totalBytes, length);
                plan.Add(new PlannedEntry { Entry = entry, Components = components, Directory = directory, Length = length });
            }
            return plan;
        }

        private static bool TryAttributes(string path, out FileAttributes attributes)
        {
            try { attributes = File.GetAttributes(path); return true; }
            catch (FileNotFoundException) { attributes = 0; return false; }
            catch (DirectoryNotFoundException) { attributes = 0; return false; }
        }
        private static void RequireNormalDirectory(string directory)
        {
            if (!TryAttributes(directory, out FileAttributes attributes) ||
                (attributes & FileAttributes.Directory) == 0 || (attributes & FileAttributes.ReparsePoint) != 0)
                throw PathError();
        }
        private static void RequireEmptyStaging(string directory)
        {
            RequireNormalDirectory(directory);
            if (Directory.EnumerateFileSystemEntries(directory).Any()) throw PathError();
        }
        private static string EnsureParents(string root, string[] components, int count, CancellationToken cancellation)
        {
            string current = root;
            RequireNormalDirectory(current);
            for (int i = 0; i < count; i++)
            {
                cancellation.ThrowIfCancellationRequested();
                current = Path.Combine(current, components[i]);
                if (!TryAttributes(current, out FileAttributes existing))
                {
                    Directory.CreateDirectory(current);
                    RequireNormalDirectory(current);
                }
                else if ((existing & FileAttributes.Directory) == 0 || (existing & FileAttributes.ReparsePoint) != 0)
                    throw PathError();
            }
            return current;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetDiskFreeSpaceEx(string directory, out ulong available, out ulong total, out ulong free);
        private static void RequireDiskSpace(string directory, long bytes)
        {
            if (!GetDiskFreeSpaceEx(directory, out ulong available, out _, out _) || (ulong)bytes > available)
                throw ArchiveError("ArchiveLimit");
        }

        internal static void Extract(string zipPath, string emptyPrivateDirectory, CancellationToken cancellation, Action<int> progress = null)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                string root = Path.GetFullPath(emptyPrivateDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (string.IsNullOrEmpty(root) || StringComparer.OrdinalIgnoreCase.Equals(root,
                    Path.GetPathRoot(Path.GetFullPath(emptyPrivateDirectory)).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)))
                    throw PathError();
                RequireEmptyStaging(root);
                using (var archiveFile = new FileStream(zipPath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.SequentialScan))
                using (var archive = new ZipArchive(archiveFile, ZipArchiveMode.Read, false, StrictUtf8))
                {
                    List<PlannedEntry> plan = BuildPlan(archive, root, cancellation, out long advertisedTotal);
                    RequireDiskSpace(root, advertisedTotal);
                    RequireEmptyStaging(root);
                    cancellation.ThrowIfCancellationRequested();

                    int lastProgress = -1, completed = 0;
                    long extractedTotal = 0;
                    void Report(int percentage)
                    {
                        if (percentage != lastProgress)
                        {
                            lastProgress = percentage;
                            progress?.Invoke(percentage);
                        }
                        cancellation.ThrowIfCancellationRequested();
                    }
                    int CalculateProgress()
                    {
                        if (advertisedTotal > 0) return (int)(extractedTotal * 100L / advertisedTotal);
                        return plan.Count == 0 ? 100 : completed * 100 / plan.Count;
                    }

                    Report(0);
                    var buffer = new byte[128 * 1024];
                    try
                    {
                        foreach (PlannedEntry entry in plan)
                        {
                            cancellation.ThrowIfCancellationRequested();
                            if (entry.Directory)
                            {
                                EnsureParents(root, entry.Components, entry.Components.Length, cancellation);
                            }
                            else
                            {
                                string parent = EnsureParents(root, entry.Components, entry.Components.Length - 1, cancellation);
                                RequireNormalDirectory(parent);
                                string destination = FullChildPath(root, entry.Components);
                                if (TryAttributes(destination, out _)) throw PathError();
                                cancellation.ThrowIfCancellationRequested();
                                long entryBytes = 0;
                                using (Stream input = entry.Entry.Open())
                                using (var output = new FileStream(destination, FileMode.CreateNew, FileAccess.Write,
                                    FileShare.None, buffer.Length, FileOptions.SequentialScan))
                                {
                                    while (true)
                                    {
                                        cancellation.ThrowIfCancellationRequested();
                                        int read = input.Read(buffer, 0, buffer.Length);
                                        if (read == 0) break;
                                        // Validate actual decompressed bytes before they reach disk.
                                        if (read > entry.Length - entryBytes || read > advertisedTotal - extractedTotal)
                                            throw ArchiveError("UnsafeArchive");
                                        long updatedTotal = ValidateExtractedBudget(extractedTotal, read);
                                        output.Write(buffer, 0, read);
                                        entryBytes += read;
                                        extractedTotal = updatedTotal;
                                        Report(Math.Min(99, CalculateProgress()));
                                    }
                                    if (entryBytes != entry.Length) throw ArchiveError("UnsafeArchive");
                                }
                                if (!TryAttributes(destination, out FileAttributes written) ||
                                    (written & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0)
                                    throw PathError();
                            }
                            completed++;
                            Report(Math.Min(99, CalculateProgress()));
                        }
                    }
                    finally { Array.Clear(buffer, 0, buffer.Length); }
                    if (extractedTotal != advertisedTotal) throw ArchiveError("UnsafeArchive");
                    cancellation.ThrowIfCancellationRequested();
                    Report(100);
                }
            }
            catch (InvalidDataException ex) when (!ex.Data.Contains(ErrorKey))
            {
                throw ArchiveError("UnsafeArchive", ex);
            }
            catch (DecoderFallbackException ex)
            {
                throw ArchiveError("UnsafeArchive", ex);
            }
            catch (ArgumentException ex)
            {
                // ZipArchive may reject malformed Windows entry names while parsing
                // the central directory, before the entry is exposed to preflight.
                throw ArchiveError("UnsafeArchive", ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw PathError(ex);
            }
            catch (IOException ex) when (!ex.Data.Contains(ErrorKey))
            {
                throw PathError(ex);
            }
        }
    }
}
