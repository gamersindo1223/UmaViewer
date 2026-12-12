using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Gallop.StoryStill;
using NUnit.Framework;
using Spine.Unity;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    public class StoryStillRendererTests
    {
        readonly List<Object> owned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = owned.Count - 1; i >= 0; i--)
                if (owned[i]) Object.DestroyImmediate(owned[i]);
            owned.Clear();
        }

        [Test]
        public void RendersSpine37BinarySkeletonWithInitialSkinAndAnimationFrameZeroSlotOverrides()
        {
            var atlasTex = Track(new Texture2D(64, 64, TextureFormat.RGBA32, false) { name = "test_still_00" });
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    // Top-left 32x32 in PNG (Unity y = 32..63): solid blue background ("base").
                    // Bottom-left 16x16 in PNG (Unity y = 0..15, x = 0..15): solid red badge ("eyeOpen").
                    // Bottom-right 16x16 in PNG (Unity y = 0..15, x = 32..47): solid green ("eyeClose" - hidden by anim!).
                    // Transparent pixels intentionally carry white RGB bleed (1,1,1,0) like Gallop straight-alpha atlases.
                    Color c = new Color(1f, 1f, 1f, 0f);
                    if (x < 32 && y >= 32) c = new Color(0.1f, 0.2f, 0.9f, 1f);
                    else if (x < 16 && y < 16) c = new Color(0.95f, 0.1f, 0.1f, 1f);
                    else if (x >= 32 && x < 48 && y < 16) c = new Color(0.1f, 0.95f, 0.1f, 1f);
                    atlasTex.SetPixel(x, y, c);
                }
            }
            atlasTex.Apply(false, false);

            var mat = Track(new Material(Shader.Find("Sprites/Default")) { name = "test_still_00_Material" });
            mat.mainTexture = atlasTex;

            string atlasContent =
                "\ntest_still_00.png\n" +
                "size: 64,64\n" +
                "format: RGBA8888\n" +
                "filter: Linear,Linear\n" +
                "repeat: none\n" +
                "base\n" +
                "  rotate: false\n" +
                "  xy: 0, 0\n" +
                "  size: 32, 32\n" +
                "  orig: 32, 32\n" +
                "  offset: 0, 0\n" +
                "  index: -1\n" +
                "normal/eyeOpen\n" +
                "  rotate: false\n" +
                "  xy: 0, 48\n" +
                "  size: 16, 16\n" +
                "  orig: 16, 16\n" +
                "  offset: 0, 0\n" +
                "  index: -1\n" +
                "normal/eyeClose\n" +
                "  rotate: false\n" +
                "  xy: 32, 48\n" +
                "  size: 16, 16\n" +
                "  orig: 16, 16\n" +
                "  offset: 0, 0\n" +
                "  index: -1\n";

            var atlasTextAsset = Track(MakeTextAsset("test_still_00.atlas", Encoding.UTF8.GetBytes(atlasContent)));
            var atlasAsset = Track(ScriptableObject.CreateInstance<SpineAtlasAsset>());
            atlasAsset.atlasFile = atlasTextAsset;
            atlasAsset.materials = new[] { mat };

            byte[] baseSkel = BuildSyntheticSkel(32f, 32f,
                slots: new[] { ("base", "base") },
                skinName: "normal",
                regions: new[] { (0, "base", "base", 0f, 0f, 32f, 32f) },
                animName: "base",
                animSlotOverrides: new[] { (0, "base") });

            byte[] faceSkel = BuildSyntheticSkel(32f, 32f,
                slots: new[] { ("mask1", "mask1"), ("eyeClose", "eyeClose"), ("eyeOpen", "eyeOpen") },
                skinName: "normal",
                regions: new[]
                {
                    (0, "mask1", "normal/eyeClose", 0f, -8f, 16f, 16f),
                    (1, "eyeClose", "normal/eyeClose", 0f, 8f, 16f, 16f),
                    (2, "eyeOpen", "normal/eyeOpen", 0f, 8f, 16f, 16f)
                },
                animName: "eye_idle",
                animSlotOverrides: new[] { (1, (string)null), (2, "eyeOpen") });

            var root = Track(new GameObject("still_synthetic"));
            var player = root.AddComponent<StoryStillPlayer>();

            var baseData = Track(ScriptableObject.CreateInstance<SkeletonDataAsset>());
            baseData.name = "still_synthetic_base_SkeletonData";
            baseData.atlasAssets = new AtlasAssetBase[] { atlasAsset };
            baseData.scale = 0.01f;
            baseData.skeletonJSON = Track(MakeBinaryTextAsset("base.skel", baseSkel));

            var baseGo = Track(new GameObject("base"));
            baseGo.transform.SetParent(root.transform, false);
            var baseAnim = baseGo.AddComponent<SkeletonAnimation>();
            baseAnim.skeletonDataAsset = baseData;
            baseAnim.initialSkinName = "normal";
            baseAnim._animationName = "base";
            var baseCtrl = baseGo.AddComponent<StoryStillSpineControllerBase>();
            baseCtrl.Skeleton = baseAnim;
            player.BaseSpineList.Add(baseCtrl);
            player.SpineList.Add(baseCtrl);

            var faceData = Track(ScriptableObject.CreateInstance<SkeletonDataAsset>());
            faceData.name = "still_synthetic_face_SkeletonData";
            faceData.atlasAssets = new AtlasAssetBase[] { atlasAsset };
            faceData.scale = 0.01f;
            faceData.skeletonJSON = Track(MakeBinaryTextAsset("face.skel", faceSkel));

            var faceGo = Track(new GameObject("face"));
            faceGo.transform.SetParent(root.transform, false);
            var faceAnim = faceGo.AddComponent<SkeletonAnimation>();
            faceAnim.skeletonDataAsset = faceData;
            faceAnim.initialSkinName = "normal";
            faceAnim._animationName = "eye_idle";
            var faceCtrl = faceGo.AddComponent<StoryStillSpineControllerEye>();
            faceCtrl.Skeleton = faceAnim;
            player.EyeSpineList.Add(faceCtrl);
            player.SpineList.Add(faceCtrl);

            bool ok = StoryStillRenderer.TryRenderPrefab(root, 128, out var rendered, out string error);
            if (rendered) Track(rendered);

            Assert.That(ok, Is.True, error);
            Assert.That(rendered, Is.Not.Null);
            Assert.That(rendered.width, Is.EqualTo(128));
            Assert.That(rendered.height, Is.EqualTo(128));

            // Upper half (y = +8 in [-16..+16] -> pixel y = 96) must show red eyeOpen, proving Y+ is up!
            Color upper = rendered.GetPixel(64, 96);
            Assert.That(upper.r, Is.GreaterThan(0.8f));
            Assert.That(upper.g, Is.LessThan(0.3f));

            // Lower half (y = -8 -> pixel y = 32, where mask1 was placed!) must show blue base (mask1 stripped, not flipped!).
            Color lower = rendered.GetPixel(64, 32);
            Assert.That(lower.b, Is.GreaterThan(0.75f));
            Assert.That(lower.r, Is.LessThan(0.3f));
            Assert.That(lower.g, Is.LessThan(0.35f));

            // Corner pixel must show blue base without white straight-alpha bleed!
            Color corner = rendered.GetPixel(8, 8);
            Assert.That(corner.b, Is.GreaterThan(0.75f));
            Assert.That(corner.r, Is.LessThan(0.3f));
        }

        static TextAsset MakeTextAsset(string name, byte[] bytes)
        {
            var ta = new TextAsset(Encoding.UTF8.GetString(bytes)) { name = name };
            return ta;
        }

        static TextAsset MakeBinaryTextAsset(string name, byte[] bytes)
        {
            // Latin-1 / ISO-8859-1 round-trips arbitrary bytes cleanly only when ASCII; for tests
            // where floats/varints may contain >=0x80, write a temp asset or check TextAsset ctor.
            // Better: write only 7-bit-safe test floats (0f, 1f, 16f, 32f)!
            // Wait: 1.0f = 0x3F800000 (0x80 is invalid UTF-8!). In Unity Editor tests, AssetDatabase
            // can import a temp .bytes file OR we can check how TextAsset stores bytes!
            string tempDir = "Assets/Tests/Editor/_TempStillTest";
            Directory.CreateDirectory(tempDir);
            string path = tempDir + "/" + name + ".bytes";
            File.WriteAllBytes(path, bytes);
            UnityEditor.AssetDatabase.ImportAsset(path, UnityEditor.ImportAssetOptions.ForceSynchronousImport);
            var loaded = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);
            var clone = Object.Instantiate(loaded);
            clone.name = name;
            UnityEditor.AssetDatabase.DeleteAsset(path);
            if (Directory.Exists(tempDir) && Directory.GetFiles(tempDir).Length == 0)
            {
                UnityEditor.AssetDatabase.DeleteAsset(tempDir);
            }
            return clone;
        }

        static byte[] BuildSyntheticSkel(
            float width,
            float height,
            (string name, string att)[] slots,
            string skinName,
            (int slot, string entry, string path, float x, float y, float w, float h)[] regions,
            string animName,
            (int slot, string att)[] animSlotOverrides)
        {
            using var ms = new MemoryStream();
            WriteStr(ms, "hash123");
            WriteStr(ms, "3.7.87");
            WriteF32(ms, width);
            WriteF32(ms, height);
            ms.WriteByte(1); // nonessential
            WriteF32(ms, 30f); // fps
            WriteStr(ms, "./images/");
            WriteStr(ms, ""); // audioPath

            // 1 root bone
            WriteVarint(ms, 1);
            WriteStr(ms, "root");
            WriteF32(ms, 0f); WriteF32(ms, 0f); WriteF32(ms, 0f);
            WriteF32(ms, 1f); WriteF32(ms, 1f);
            WriteF32(ms, 0f); WriteF32(ms, 0f);
            WriteF32(ms, 0f);
            WriteVarint(ms, 0);
            WriteU32(ms, 0x9B9B9BFFu);

            // slots
            WriteVarint(ms, slots.Length);
            foreach (var sl in slots)
            {
                WriteStr(ms, sl.name);
                WriteVarint(ms, 0); // bone 0
                WriteU32(ms, 0xFFFFFFFFu);
                WriteU32(ms, 0xFFFFFFFFu); // dark -1
                WriteStr(ms, sl.att);
                WriteVarint(ms, 0); // blend normal
            }

            WriteVarint(ms, 0); // ik
            WriteVarint(ms, 0); // transform
            WriteVarint(ms, 0); // path
            WriteVarint(ms, 0); // default skin empty

            // 1 named skin
            WriteVarint(ms, 1);
            WriteStr(ms, skinName);
            WriteVarint(ms, regions.Length);
            foreach (var r in regions)
            {
                WriteVarint(ms, r.slot);
                WriteVarint(ms, 1);
                WriteStr(ms, r.entry);
                WriteStr(ms, null); // use entry name
                ms.WriteByte(0); // RegionAttachment
                WriteStr(ms, r.path);
                WriteF32(ms, 0f); // rot
                WriteF32(ms, r.x);
                WriteF32(ms, r.y);
                WriteF32(ms, 1f);
                WriteF32(ms, 1f);
                WriteF32(ms, r.w);
                WriteF32(ms, r.h);
                WriteU32(ms, 0xFFFFFFFFu);
            }

            WriteVarint(ms, 0); // events

            // 1 animation
            WriteVarint(ms, 1);
            WriteStr(ms, animName);
            WriteVarint(ms, animSlotOverrides.Length);
            foreach (var ov in animSlotOverrides)
            {
                WriteVarint(ms, ov.slot);
                WriteVarint(ms, 1); // 1 timeline
                ms.WriteByte(0); // SLOT_ATTACHMENT
                WriteVarint(ms, 1); // 1 frame
                WriteF32(ms, 0f);
                WriteStr(ms, ov.att);
            }
            WriteVarint(ms, 0); // bones
            WriteVarint(ms, 0); // ik
            WriteVarint(ms, 0); // transform
            WriteVarint(ms, 0); // path
            WriteVarint(ms, 0); // deform
            WriteVarint(ms, 0); // drawOrder
            WriteVarint(ms, 0); // events
            return ms.ToArray();
        }

        static void WriteVarint(Stream s, int value)
        {
            uint v = (uint)value;
            while (v > 0x7F)
            {
                s.WriteByte((byte)((v & 0x7F) | 0x80));
                v >>= 7;
            }
            s.WriteByte((byte)v);
        }

        static void WriteStr(Stream s, string value)
        {
            if (value == null) { WriteVarint(s, 0); return; }
            if (value.Length == 0) { WriteVarint(s, 1); return; }
            byte[] b = Encoding.UTF8.GetBytes(value);
            WriteVarint(s, b.Length + 1);
            s.Write(b, 0, b.Length);
        }

        static void WriteF32(Stream s, float value)
        {
            uint bits = unchecked((uint)BitConverter.SingleToInt32Bits(value));
            WriteU32(s, bits);
        }

        static void WriteU32(Stream s, uint v)
        {
            s.WriteByte((byte)(v >> 24));
            s.WriteByte((byte)(v >> 16));
            s.WriteByte((byte)(v >> 8));
            s.WriteByte((byte)v);
        }

        T Track<T>(T obj) where T : Object { owned.Add(obj); return obj; }
    }
}
