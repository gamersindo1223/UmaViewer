using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using UnityEngine;

namespace Gallop.Live
{
    // Viewer-owned source pointers, not copied game data or an authored palette. An explicit
    // registration survives editor restarts and is bound to the selected installation's binary.
    public static class LiveNativeCrowdSourceRegistration
    {
        const int Schema = 1;
        const int MaximumReceiptBytes = 16384;

        sealed class Receipt
        {
            public int Schema = 0;
            public string PersistentPath = null;
            public string InstalledBinarySha256 = null;
            public string BinaryPath = null;
            public string MetadataPath = null;
            public string BinarySha256 = null;
            public string MetadataSha256 = null;
        }

        internal static string DefaultDirectoryPath => Path.Combine(Application.persistentDataPath, "NativeSources");
        static string DirectoryPath => DefaultDirectoryPath;

        public static string RegistrationPath(string persistentPath)
            => ReceiptPath(DirectoryPath, Normalize(persistentPath));

        public static LiveNativeCrowdProfile Register(string persistentPath, string binaryPath, string metadataPath)
            => Register(DirectoryPath, persistentPath, binaryPath, metadataPath);

        internal static LiveNativeCrowdProfile Register(string directory, string persistentPath, string binaryPath, string metadataPath)
        {
            string installation = Normalize(persistentPath);
            string installedHash = HashFile(InstalledBinary(installation));
            var profile = LiveNativeCrowdProfile.ReadNativeFiles(binaryPath, metadataPath);
            if (HashFile(InstalledBinary(installation)) != installedHash)
                throw new IOException("The game installation changed while registering its native crowd sources.");
            var source = profile.Receipt;
            var receipt = new Receipt { Schema = Schema, PersistentPath = installation,
                InstalledBinarySha256 = installedHash, BinaryPath = source.BinaryPath, MetadataPath = source.MetadataPath,
                BinarySha256 = source.BinarySha256, MetadataSha256 = source.MetadataSha256 };
            string path = ReceiptPath(directory, installation);
            if (File.Exists(path)) ReadReceipt(path); // Inspect the prior bounded record before replacement.
            Directory.CreateDirectory(directory);
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var writer = new StreamWriter(new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.Read), new UTF8Encoding(false)))
                    writer.Write(JsonConvert.SerializeObject(receipt, Formatting.Indented));
                if (File.Exists(path)) File.Replace(temporary, path, null);
                else File.Move(temporary, path);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
            return profile;
        }

        public static LiveNativeCrowdProfile Read(string persistentPath)
            => Read(DirectoryPath, persistentPath);

        // Steam updates replace the packed GameAssembly.dll without shipping global-metadata.dat.
        // Keep validating the registered snapshot pair's own SHA-256s, not the packed launcher DLL.
        internal static LiveNativeCrowdProfile ReadRegisteredOverride(string persistentPath)
            => Read(DirectoryPath, persistentPath, true);

        internal static LiveNativeCrowdProfile ReadRegisteredOverride(string directory, string persistentPath)
            => Read(directory, persistentPath, true);

        internal static LiveNativeCrowdProfile Read(string directory, string persistentPath)
            => Read(directory, persistentPath, false);

        static LiveNativeCrowdProfile Read(string directory, string persistentPath, bool allowInstalledUpdate)
        {
            string installation = Normalize(persistentPath);
            string path = ReceiptPath(directory, installation);
            if (!File.Exists(path)) return null;
            var receipt = ReadReceipt(path);
            if (receipt.Schema != Schema || !string.Equals(receipt.PersistentPath, installation, PathComparison)
                || string.IsNullOrWhiteSpace(receipt.BinaryPath) || string.IsNullOrWhiteSpace(receipt.MetadataPath)
                || !IsHash(receipt.InstalledBinarySha256) || !IsHash(receipt.BinarySha256) || !IsHash(receipt.MetadataSha256))
                throw new InvalidDataException("Native crowd source registration is invalid: " + path);
            if (!allowInstalledUpdate && HashFile(InstalledBinary(installation)) != receipt.InstalledBinarySha256)
                throw new InvalidDataException("The registered game installation changed. Register its matching native crowd sources again.");
            LiveNativeCrowdProfile profile;
            try { profile = LiveNativeCrowdProfile.ReadNativeFiles(receipt.BinaryPath, receipt.MetadataPath); }
            catch (Exception error) when (allowInstalledUpdate && IsSourceUnavailable(error)) { return null; }
            if (profile.Receipt.BinarySha256 != receipt.BinarySha256 || profile.Receipt.MetadataSha256 != receipt.MetadataSha256)
                throw new InvalidDataException("Registered native crowd source bytes changed. Register the matching source pair again.");
            return profile;
        }

        static bool IsSourceUnavailable(Exception error)
            => error is FileNotFoundException || error is DirectoryNotFoundException || error is UnauthorizedAccessException;

        static Receipt ReadReceipt(string path)
        {
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (stream.Length <= 0 || stream.Length > MaximumReceiptBytes)
                    throw new InvalidDataException("Native crowd source registration exceeds its size bound: " + path);
                using (var text = new StreamReader(stream, new UTF8Encoding(false, true)))
                using (var json = new JsonTextReader(text) { MaxDepth = 4 })
                {
                    var serializer = JsonSerializer.Create(new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error });
                    var receipt = serializer.Deserialize<Receipt>(json);
                    if (receipt == null || json.Read()) throw new InvalidDataException("Invalid native crowd source registration: " + path);
                    return receipt;
                }
            }
        }

        static string Normalize(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentNullException(nameof(path));
            var directory = new DirectoryInfo(Path.GetFullPath(path));
            if (directory.Name != "Persistent" || directory.Parent?.Parent == null)
                throw new ArgumentException("Select the game's Persistent directory for native source registration.", nameof(path));
            return directory.FullName.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        static StringComparison PathComparison => Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        static string InstalledBinary(string persistentPath)
            => Path.Combine(Directory.GetParent(persistentPath).Parent.FullName, "GameAssembly.dll");
        static string ReceiptPath(string directory, string installation)
        {
            string identity = Path.DirectorySeparatorChar == '\\' ? installation.ToUpperInvariant() : installation;
            using (var hash = SHA256.Create())
                return Path.Combine(directory, "crowd-" + Hex(hash.ComputeHash(Encoding.UTF8.GetBytes(identity))) + ".json");
        }
        static string HashFile(string path)
        {
            var before = new FileInfo(path);
            long length = before.Length; DateTime written = before.LastWriteTimeUtc;
            string result;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var hash = SHA256.Create()) result = Hex(hash.ComputeHash(stream));
            before.Refresh();
            if (before.Length != length || before.LastWriteTimeUtc != written)
                throw new IOException("Native source changed while reading: " + path);
            return result;
        }
        static string Hex(byte[] bytes) => BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        static bool IsHash(string value)
        {
            if (value == null || value.Length != 64) return false;
            foreach (char ch in value) if (!(ch >= '0' && ch <= '9') && !(ch >= 'a' && ch <= 'f')) return false;
            return true;
        }
    }
}
