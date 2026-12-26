using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using ModelViewer.Core;
using UnityEngine;

#if UNITY_EDITOR
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("UmaViewer.Fidelity.Editor.Tests")]
#endif

// Adapted once from G:/R/{StarRail,SilverPalace,WutheringWaves}/viewer/<project>Viewer/Assets/Scripts/Core/.
// Identical SHA-256 across the three original, user-supplied sources before adaptation:
// GmdlLoader.cs        761a895fd6ad13828023538330018b539f1e6aec9f209fe46ae3a66c099ab0de
// SimpleJson.cs        ca0b55daa4ebb9f97c92d36c72fd39b09de883473e9900f765a5f2c861ee4268
// GameModelExporter.cs a3ff59eb9caa8eb704143baf6147b6ae44207b2e4b04e39527c1e29630a9bf01
internal static class ExternalGmdl
{
    // Never put ownership on the hierarchy: Instantiate remaps bone references but shares assets.
    static readonly Dictionary<GameObject, LoadedModel> Models = new Dictionary<GameObject, LoadedModel>();

    internal static string GameId(string game) => game switch
    {
        "zzz" or "genshin" => game,
        "honkai" => "starrail",
        "silver-palace" => "silverpalace",
        "wuwa" => "wutheringwaves",
        _ => throw new ArgumentException("Unsupported local model game.", nameof(game))
    };

    internal static GameObject Load(string packageDir, string game)
    {
        string id = GameId(game);
        bool pmx = id == "genshin" && packageDir.EndsWith(".pmx", StringComparison.OrdinalIgnoreCase) && File.Exists(packageDir);
        using var input = new GmdlFolder(pmx ? Path.GetDirectoryName(packageDir) : packageDir);
        var model = new LoadedModel();
        try
        {
            if (pmx) GenshinModel.Load(input, Path.GetFileName(packageDir), model);
            else GmdlLoader.Load(input, id, model);
            Models.Add(model.Root, model);
            return model.Root;
        }
        catch
        {
            model.Dispose();
            throw;
        }
    }

    internal static void Release(GameObject root)
    {
        if (ReferenceEquals(root, null) || !Models.TryGetValue(root, out var model)) return;
        Models.Remove(root);
        model.Dispose();
    }

    internal static string Export(GameObject root, string newOutputFolder)
    {
        if (!root || !Models.TryGetValue(root, out var model))
            throw new ArgumentException("Expected the original loaded model root.", nameof(root));
        using var output = new GmdlFolder(newOutputFolder, model.PackageDir);
        GameModelExporter.ExportAll(model, output);
        return output.Root;
    }
}

namespace ModelViewer.Core
{
    // Windows local I/O only. Pin every ancestor against rename/reparse until the last I/O.
    // Checking attributes then reopening a string path alone leaves a link-swap window.
    internal sealed class GmdlFolder : IDisposable
    {
        const uint OpenExisting = 3, OpenReparsePoint = 0x00200000, BackupSemantics = 0x02000000;
        const uint ReadAttributes = 0x80, GenericRead = 0x80000000;
        [StructLayout(LayoutKind.Explicit, Size = 52)]
        struct FileInfoByHandle
        {
            [FieldOffset(0)] internal FileAttributes Attributes;
            [FieldOffset(40)] internal uint Links;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern SafeFileHandle CreateFileW(string path, uint access, FileShare share,
            IntPtr security, uint mode, uint flags, IntPtr template);
        [DllImport("kernel32.dll", ExactSpelling = true)]
        static extern bool GetFileInformationByHandle(SafeFileHandle file, out FileInfoByHandle info);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
        static extern bool CreateDirectoryW(string path, IntPtr security);

        readonly List<SafeFileHandle> pins = new List<SafeFileHandle>();
        readonly HashSet<string> children = new HashSet<string>(StringComparer.Ordinal);
        readonly bool writing;
        internal readonly string Root;
        int remaining = 160 << 20;

        internal static void Require(bool valid, string reason)
        {
            if (!valid) throw new InvalidDataException(reason);
        }

        static SafeFileHandle Pin(string path, bool directory)
        {
            var h = CreateFileW(path, directory ? ReadAttributes : GenericRead, FileShare.Read,
                IntPtr.Zero, OpenExisting, OpenReparsePoint | BackupSemantics, IntPtr.Zero);
            if (!h.IsInvalid && GetFileInformationByHandle(h, out var info) &&
                (info.Attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint | FileAttributes.Device)) ==
                    (directory ? FileAttributes.Directory : 0) && (directory || info.Links == 1)) return h;
            h.Dispose();
            throw new IOException("Missing, linked or inaccessible local model path: " + path);
        }

        static void Segment(string name)
        {
            Require(name.Length > 0 && name.Length <= 160 && name[name.Length - 1] != '.' &&
                name == name.Trim() && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
                name.IndexOfAny(new[] { '/', '\\', ':', '~' }) < 0, "Invalid model path segment.");
            string stem = name.Split('.')[0].TrimEnd().ToUpperInvariant();
            Require(stem != "CON" && stem != "PRN" && stem != "NUL" && stem != "AUX" &&
                stem != "CONIN$" && stem != "CONOUT$" && !(stem.Length == 4 &&
                (stem.StartsWith("COM", StringComparison.Ordinal) || stem.StartsWith("LPT", StringComparison.Ordinal)) &&
                "0123456789\u00b9\u00b2\u00b3".IndexOf(stem[3]) >= 0), "Device path not allowed.");
        }

        internal GmdlFolder(string path, string source = null)
        {
            if (Environment.OSVersion.Platform != PlatformID.Win32NT)
                throw new PlatformNotSupportedException("GMDL requires Windows local file handles.");
            Require(path != null && path.Length >= 4 && path.Length <= 240, "Expected absolute local folder.");
            Root = path.Replace('/', '\\').TrimEnd('\\');
            Require(Root.Length >= 4 && ((Root[0] >= 'A' && Root[0] <= 'Z') || (Root[0] >= 'a' && Root[0] <= 'z')) &&
                Root[1] == ':' && Root[2] == '\\', "Only absolute local drive paths are allowed.");
            writing = source != null;
            if (writing) Require(!Root.StartsWith(source + "\\", StringComparison.OrdinalIgnoreCase), "Output inside package.");
            string current = Root.Substring(0, 3);
            var type = new DriveInfo(current).DriveType;
            Require(type == DriveType.Fixed || type == DriveType.Removable, "Local drives only.");
            try
            {
                pins.Add(Pin(current, true));
                foreach (string part in Root.Substring(3).Split('\\'))
                {
                    Segment(part);
                    current = Path.Combine(current, part);
                    if (writing && current == Root) Claim(current);
                    pins.Add(Pin(current, true));
                }
            }
            catch { Dispose(); throw; }
        }

        static void Claim(string path)
        {
            if (!CreateDirectoryW(path, IntPtr.Zero)) throw new IOException("Output must be a new directory: " + path);
        }

        string Resolve(string relative, bool pmxTexture = false)
        {
            var parts = relative.Split('/');
            Require(parts.Length == 1 || (parts.Length == 2 && (pmxTexture || parts[0] == "textures" || parts[0] == "meshes")),
                "Bad package layout.");
            string file = parts[parts.Length - 1];
            Segment(file);
            string dir = Root;
            if (parts.Length == 2)
            {
                Segment(parts[0]);
                dir = Path.Combine(dir, parts[0]);
                if (!children.Contains(dir))
                {
                    if (writing) Claim(dir);
                    pins.Add(Pin(dir, true));
                    children.Add(dir);
                }
            }
            return Path.Combine(dir, file);
        }

        internal byte[] Read(string relative, int limit, bool pmxTexture = false)
        {
            Require(!writing, "Not an input package.");
            using var handle = Pin(Resolve(relative, pmxTexture), false);
            using var stream = new FileStream(handle, FileAccess.Read);
            long size = stream.Length;
            Require(size > 0 && size <= limit && size <= remaining, "GMDL file or package exceeds budget.");
            remaining -= (int)size;
            var bytes = new byte[(int)size];
            for (int i = 0; i < bytes.Length;)
            {
                int n = stream.Read(bytes, i, bytes.Length - i);
                if (n == 0) throw new EndOfStreamException();
                i += n;
            }
            return bytes;
        }

        internal FileStream Create(string relative)
        {
            Require(writing, "Input is read only.");
            return new FileStream(Resolve(relative), FileMode.CreateNew, FileAccess.Write, FileShare.None);
        }

#if GMDL_SELF_TEST
        // Offline read-only check; pass a supplied GMDL package directory.
        internal static void SelfTest(string packageDir)
        {
            void Reject(Action action)
            {
                try { action(); }
                catch (InvalidDataException) { return; }
                throw new Exception("Expected invalid input rejection.");
            }
            using var input = new GmdlFolder(packageDir);
            var model = JsonVal.Parse(JsonVal.Utf8.GetString(input.Read("model.json", 2 << 20)));
            Require(model["formatVersion"].AsInt() == 1, "Missing fixture.");
            Reject(() => input.Read("model.json", 1));
            foreach (var path in new[] { "../model.json", "textures/../a.png", "textures/..\\a.png", "NUL.png", "a:stream", "C:/x" })
                Reject(() => input.Read(path, 10));
            foreach (var text in new[] { "[1,]", "1e999", "{\"a\":1,\"a\":2}", new string('[', 100), "{}{}" })
                Reject(() => JsonVal.Parse(text));
        }
#endif

        public void Dispose()
        {
            for (int i = pins.Count - 1; i >= 0; --i) pins[i].Dispose();
            pins.Clear();
        }
    }
}
