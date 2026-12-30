#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Threading;
using UnityEngine;

namespace ViewerVrm
{
    public static class VrmCheck
    {
        // -executeMethod ViewerVrm.VrmCheck.Run --vrm-test <folder>
        public static void Run()
        {
            var args = Environment.GetCommandLineArgs();
            var entries = VrmOutfits.Scan(args[Array.IndexOf(args, "--vrm-test") + 1]);
            var entry = VrmOutfits.Resolve(entries);
            foreach (var e in entries.Where(e => e.Slot.HasValue))
                if (VrmOutfits.Resolve(entries, e.Slot) != e) throw new Exception("Wrong outfit: " + e.Name);
            int rejected = 0;
            void Reject(Action test)
            {
                try { test(); } catch (InvalidDataException) { rejected++; return; }
                throw new Exception("Invalid VRM input accepted");
            }
            Reject(() => VrmOutfits.Resolve(new[] { entry, entry }));
            Reject(() => VrmOutfits.Resolve(entries, -1));
            Reject(() => VrmBounds.Validate(new byte[28]));
            foreach (var e in entries) VrmBounds.Validate(File.ReadAllBytes(e.Path));
            var bytes = File.ReadAllBytes(entry.Path);
            // Corrupt a UINT triangle index in memory, never the original file.
            using var stream = new MemoryStream(bytes, false);
            var doc = VrmOutfits.ReadJson(stream);
            var first = doc.Element("meshes").Elements().SelectMany(m => m.Element("primitives").Elements())
                .Select(p => p.Element("indices")).FirstOrDefault(x => x != null);
            if (first != null)
            {
                var a = doc.Element("accessors").Elements().ElementAt((int)first);
                var view = doc.Element("bufferViews").Elements().ElementAt((int)a.Element("bufferView"));
                int offset = (int)stream.Position + ((int?)view.Element("byteOffset") ?? 0) + ((int?)a.Element("byteOffset") ?? 0);
                int width = (int)a.Element("componentType") switch { 5121 => 1, 5123 => 2, _ => 4 };
                Array.Fill(bytes, (byte)255, offset, width);
                Reject(() => VrmBounds.Validate(bytes));
            }
            bytes = File.ReadAllBytes(entry.Path);
            bytes[4] = 1;
            Reject(() => VrmBounds.Validate(bytes));
            bytes[4] = 2;
            bytes[12] = 255;
            Reject(() => VrmBounds.Validate(bytes));
            Debug.Log($"[VRM] catalog={entries.Length} default={entry.Slot} exact={entries.Count(e => e.Slot.HasValue)} rejected={rejected} bounds={entries.Length}");
            var canceled = VrmAvatar.LoadAsync(entry.Path, new CancellationToken(true));
            if (!canceled.IsCanceled) throw new Exception("VRM cancellation ignored");
            for (int i = 0; i < 3; i++) CheckLoad(entry.Path);
            Debug.Log("[VRM] hidden load, cancel, vowels, neutral and dispose passed");
        }

        static void CheckLoad(string path)
        {
            using var avatar = VrmAvatar.LoadAsync(path).GetAwaiter().GetResult(); // Editor uses ImmediateCaller.
            if (avatar.Root.GetComponentsInChildren<Renderer>(true).Any(r => r.enabled)) throw new Exception("Visible before bind");
            var root = avatar.Root;
            for (int v = 0; v <= 5; ++v)
            {
                avatar.Face(v == 0 ? 1 : 0, v == 1 ? 1 : 0, v == 2 ? 1 : 0, v == 3 ? 1 : 0, v == 4 ? 1 : 0);
                avatar.Process();
                avatar.CheckVowel(v == 5 ? -1 : v);
            }
            var owned = root.GetComponent<UniGLTF.RuntimeGltfInstance>().RuntimeResources.Select(x => x.Item2).ToArray();
            avatar.Dispose();
            int live = owned.Count(o => o);
            Debug.Log($"[VRM] after dispose rootAlive={(bool)root} owned={owned.Length} live={live}");
            if (root || owned.Length == 0 || live > 0) throw new Exception("VRM root or resource disposal failed");
        }
    }
}
#endif
