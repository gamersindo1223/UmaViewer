using System;
using System.IO;
using System.Linq;
using System.Text;
using Gallop;
using Gallop.Live;
using LibMMD.Reader;
using LibMMD.Unity3D;
using NUnit.Framework;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;
using Object = UnityEngine.Object;

public class GenshinModelTests
{
    string library, folder, file;

    [SetUp]
    public void SetUp()
    {
        library = Path.GetFullPath("Library/Pmx-" + Guid.NewGuid().ToString("N"));
        folder = Path.Combine(library, "Input");
        Directory.CreateDirectory(Path.Combine(folder, "tex"));
        file = Path.Combine(folder, "Fixture.PMX");
    }

    [TearDown]
    public void TearDown() => Directory.Delete(library, true);

    void Fixture(string fault = "")
    {
        using var w = new BinaryWriter(File.Create(file));
        void Text(string text)
        {
            var bytes = Encoding.UTF8.GetBytes(text);
            w.Write(bytes.Length); w.Write(bytes);
        }
        void Vec(float x = 0, float y = 0, float z = 0) { w.Write(x); w.Write(y); w.Write(z); }
        w.Write(Encoding.ASCII.GetBytes("PMX "));
        w.Write(fault == "version" ? float.NaN : 2f);
        w.Write(new byte[] { 8, 1, 0, 1, 2, 2, 2, 2, 2 });
        if (fault == "truncated") { w.Write(10); return; }
        Text("Fixture"); Text(""); Text(""); Text("");
        w.Write(fault == "budget" ? int.MaxValue : 129);
        for (int i = 0; i < 129; i++)
        {
            Vec(i == 0 ? -1 : i == 1 ? 1 : 0, i == 128 ? 3 : 0); Vec(0, 0, -1);
            w.Write(0f); w.Write(0f); w.Write((byte)0); w.Write((short)(fault == "skin" ? 99 : 0)); w.Write(1f);
        }
        w.Write(3); w.Write(new byte[] { 0, 1, (byte)(fault == "index" ? 129 : 128) });
        w.Write(1); Text(fault == "traversal" ? "../atlas.png" : "tex\\atlas.png");
        w.Write(1); Text("Surface"); Text(""); Vec(1, .5f, 1); w.Write(1f); Vec(); w.Write(0f); Vec();
        w.Write((byte)1); Vec(); w.Write(1f); w.Write(0f); w.Write((short)0); w.Write((short)-1);
        w.Write((byte)0); w.Write((byte)0); w.Write((short)-1); Text(""); w.Write(fault == "ranges" ? 6 : 3);
        var names = MMDModel.Unity_MMDBoneNameDictionary;
        void Bone(string name, int parent, int x, int y)
        {
            Text(names.TryGetValue(name, out var mapped) ? mapped : name); Text(""); Vec(x, y); w.Write((short)parent);
            w.Write(0); w.Write((short)0); Vec();
        }
        w.Write(19);
        Bone("Hips", fault == "cycle" ? 1 : -1, 0, 8); Bone("Spine", 0, 0, 9); Bone("UpperChest", 1, 0, 11);
        Bone("Neck", 2, 0, 13); Bone("Head", 3, 0, 14);
        foreach (var side in new[] { "Left", "Right" })
        {
            int n = side == "Left" ? 5 : 11, sign = n == 5 ? 1 : -1;
            Bone(side + "UpperArm", 2, sign * 2, 12); Bone(side + "LowerArm", n, sign * 3, 11);
            Bone(side + "Hand", n + 1, sign * 4, 10); Bone(side + "UpperLeg", 0, sign, 7);
            Bone(side + "LowerLeg", n + 3, sign, 4); Bone(side + "Foot", n + 4, sign, 1);
        }
        Bone("Strand", 4, 1, 14); Bone("Tip", 17, 1, 12);
        w.Write(2);
        foreach (var name in new[] { "\u3042", "\u307e\u3070\u305f\u304d" })
        {
            Text(name); Text(""); w.Write((byte)3); w.Write((byte)1); w.Write(1);
            w.Write((byte)(fault == "morph" ? 200 : 128)); Vec(.1f);
        }
        w.Write(0); w.Write(2);
        for (short i = 17; i <= 18; i++)
        {
            Text("Physics"); Text(""); w.Write(i); w.Write(new byte[4]); Vec(); Vec(); Vec();
            w.Write(new byte[20]); w.Write((byte)1);
        }
        w.Write(0);
    }

    [TestCase("version"), TestCase("budget"), TestCase("truncated"), TestCase("index"), TestCase("ranges")]
    public void RejectsMalformedSections(string fault)
    {
        Fixture(fault);
        Assert.Throws<MMDFileParseException>(() => ExternalGmdl.Load(file, "genshin"));
    }

    [TestCase("cycle"), TestCase("skin"), TestCase("morph"), TestCase("traversal")]
    public void RejectsUnsafeRig(string fault)
    {
        Fixture(fault);
        Assert.Throws<InvalidDataException>(() => ExternalGmdl.Load(file, "genshin"));
    }

    [Test]
    public void GmdlUsesOnlyMatchingGameAndPreservesTint()
    {
        File.WriteAllText(Path.Combine(folder, "model.json"), @"{""game"":""genshin"",""category"":""character"",""formatVersion"":1,
            ""name"":""Fixture"",""skeletonFile"":""skeleton.json"",""materialsFile"":""materials.json"",""meshes"":[{""name"":""Body"",
            ""binFile"":""meshes/0.bin"",""vertexCount"":3,""uvChannels"":1,""hasSkin"":true,""rootBoneIndex"":0,""blendShapes"":[],
            ""submeshes"":[{""materialIndex"":0,""indexOffset"":0,""indexCount"":3}]}]}");
        File.WriteAllText(Path.Combine(folder, "skeleton.json"), @"{""bones"":[{""name"":""Root"",""index"":0,""parentIndex"":-1,
            ""localPosition"":[0,0,0],""localRotation"":[0,0,0,1],""localScale"":[1,1,1],""bindPose"":[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1]}]}");
        File.WriteAllText(Path.Combine(folder, "materials.json"), @"[{""name"":""Tint"",""vectors"":{""_Color"":[0.25,1,1,1]},""textures"":{}}]");
        Directory.CreateDirectory(Path.Combine(folder, "meshes"));
        using (var w = new BinaryWriter(File.Create(Path.Combine(folder, "meshes/0.bin"))))
        {
            foreach (int n in new[] { 0x4c444d47, 1, 3, 3, 1, 8, 0, 0 }) w.Write(n);
            foreach (float f in new float[] { 0,0,0, 1,0,0, 0,1,0, 0,0, 1,0, 0,1 }) w.Write(f);
            w.Write(new byte[24]);
            for (int i = 0; i < 3; i++) { w.Write(1f); w.Write(new byte[12]); }
            w.Write(0); w.Write(1); w.Write(2);
        }
        Assert.Throws<InvalidDataException>(() => ExternalGmdl.Load(folder, "zzz"));
        var root = ExternalGmdl.Load(folder, "genshin");
        try
        {
            root.SetActive(true);
            OfflineLiveVisual.ValidatePrefab(root);
            Assert.That(root.GetComponentInChildren<Renderer>().sharedMaterial.GetColor("_Color").r, Is.EqualTo(.25f));
            Assert.That(root.GetComponentInChildren<Renderer>().sharedMaterial.shader.name, Is.EqualTo("UmaViewer/Offline/Genshin"));
        }
        finally { ExternalGmdl.Release(root); }
    }

    [TestCase("honkai", "StarRail", "portraits-v2")]
    [TestCase("silver-palace", "SilverPalace", "portraits-v2")]
    [TestCase("wuwa", "WuWa", "portraits-v2")]
    [TestCase("genshin", "Genshin", "portraits-v2")]
    [TestCase("zzz", "ZZZ", "portraits")]
    public void PortraitsUseSharedGameFolder(string key, string game, string folder)
    {
        var local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        Assert.That(CharacterImport.PortraitDir(key), Is.EqualTo(Path.Combine(local, "gamersindo1223", "LiveCache", "models", game, folder)));
    }

    [Test]
    public void GenshinCatalogResolverMatchesInstallationAndRejectsMismatchedBin()
    {
        string fakeGame = Path.Combine(library, "GenshinGame");
        string blocks = Path.Combine(fakeGame, "GenshinImpact_Data", "StreamingAssets", "AssetBundles", "blocks");
        Directory.CreateDirectory(blocks);
        Assert.That(CharacterImport.ResolveGenshinBlocks(fakeGame), Is.EqualTo(Path.GetFullPath(blocks)));

        string fakeTools = Path.Combine(library, "Tools");
        string fakeCache = Path.Combine(library, "Cache");
        string catDir = Path.Combine(fakeCache, "catalog");
        Directory.CreateDirectory(catDir);
        string jsonPath = Path.Combine(catDir, "genshin.json");
        string binPath = Path.Combine(catDir, "genshin.bin");
        File.WriteAllText(jsonPath, @"{""game"":""genshin"",""formatVersion"":1,""models"":[]}");
        using (var bw = new BinaryWriter(File.Create(binPath))) { bw.Write(Path.Combine(library, "OtherBlocks")); bw.Write(0); }
        Assert.That(CharacterImport.GenshinCatalogFor(fakeGame, fakeTools, fakeCache), Is.Null);

        using (var bw = new BinaryWriter(File.Create(binPath))) { bw.Write(blocks); bw.Write(0); }
        Assert.That(CharacterImport.GenshinCatalogFor(fakeGame, fakeTools, fakeCache), Is.EqualTo(jsonPath));
    }

    [Test]
    public void DirectImportCatalogListsUncachedGenshinCharacters()
    {
        var bin = Path.Combine(CharacterImport.Tools, "Genshin", "genshin.bin");
        string gameDir = "";
        if (File.Exists(bin))
        {
            using var br = new BinaryReader(File.OpenRead(bin));
            string blocks = br.ReadString();
            var dir = Directory.GetParent(blocks)?.Parent?.Parent?.Parent;
            if (dir != null && dir.Exists) gameDir = dir.FullName;
        }
        var index = string.IsNullOrEmpty(gameDir) ? null : CharacterImport.GenshinCatalogFor(gameDir);
        if (string.IsNullOrEmpty(index)) Assert.Ignore("Local Genshin catalog index not staged.");
        var uncached = new System.Collections.Generic.List<(string id, string name, string catalog, string displayId)>();
        var ready = ExternalModelLibrary.Packages(gameDir, "", "genshin", uncached).ToList();
        Assert.That(ready.Count + uncached.Count, Is.GreaterThan(0), "Expected staged Genshin catalog entries.");
        if (uncached.Count > 0)
            Assert.That(uncached.All(u => u.catalog == index), Is.True);
    }

    [Test]
    public void DirectImportExtractsAndBindsRealGenshinCharacter()
    {
        var bin = Path.Combine(CharacterImport.Tools, "Genshin", "genshin.bin");
        string gameDir = "";
        if (File.Exists(bin))
        {
            using var br = new BinaryReader(File.OpenRead(bin));
            string blocks = br.ReadString();
            var dir = Directory.GetParent(blocks)?.Parent?.Parent?.Parent;
            if (dir != null && dir.Exists) gameDir = dir.FullName;
        }
        var index = string.IsNullOrEmpty(gameDir) ? null : CharacterImport.GenshinCatalogFor(gameDir);
        if (string.IsNullOrEmpty(index) || string.IsNullOrEmpty(gameDir) || !Directory.Exists(gameDir))
            Assert.Ignore("Local Genshin catalog or installation not staged.");
        string cache = Path.Combine(library, "Cache");
        string pkg = CharacterImport.Prepare(CharacterImport.Tools, cache, "genshin", gameDir, index,
            "Avatar_Girl_Sword_Furina", System.Threading.CancellationToken.None);
        var root = ExternalGmdl.Load(pkg, "genshin");
        GameObject clone = null;
        try
        {
            root.SetActive(true);
            OfflineLiveVisual.ValidatePrefab(root);
            var row = new OfflineSlot { slot = 1, model = "local_genshin_furina", alignLimbs = true };
            ExternalModelLibrary.Map(row, root.transform, "genshin");
            Assert.That(OfflineAvatarPose.ValidateTarget(root.transform, row), Is.GreaterThanOrEqualTo(16));

            // Render a real D3D11 portrait via CustomModelPortraits.DrawPreview and verify non-empty opaque face pixels.
            var rt = RenderTexture.GetTemporary(128, 128, 24, RenderTextureFormat.ARGB32);
            var prev = RenderTexture.active;
            var shot = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            try
            {
                CustomModelsPanel.DrawPreview(root, row.rotation, rt);
                RenderTexture.active = rt;
                shot.ReadPixels(new Rect(0, 0, 128, 128), 0, 0);
                var px = shot.GetRawTextureData();
                int opaque = 0;
                for (int i = 3; i < px.Length; i += 4) if (px[i] > 200) opaque++;
                Assert.That(opaque, Is.GreaterThan(2000), "Expected opaque Furina portrait pixels.");
            }
            finally
            {
                Object.DestroyImmediate(shot);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);
            }

            clone = Object.Instantiate(root);
            var renderers = clone.GetComponentsInChildren<Renderer>(true);
            Assert.That(renderers.Any(r => r.sharedMaterial && r.sharedMaterial.shader.name == "UmaViewer/Offline/Genshin"), Is.True);
            var face = OfflineLiveFace.Bind(renderers);
            Assert.That(face, Is.Not.Null, "Expected GenshinFace blendshape binding.");

            var host = new GameObject("GenshinActor");
            host.SetActive(false);
            var target = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
            try
            {
                var actor = host.AddComponent<UmaContainerCharacter>();
                actor.FaceDrivenKeyTarget = target;
                target.MouthMorphs.Add(new FacialMorph { index = (int)FacialMouthId.TalkA_A_S, presentedWeight = 0.75f });
                target.EyeMorphs.Add(new FacialMorph { index = (int)FacialEyeId.CloseA, direction = true, presentedWeight = 1f });
                target.EyeBrowMorphs.Add(new FacialMorph { index = (int)FacialEyebrowId.IkariA, presentedWeight = 0.6f });
                face.Apply(actor);
                var mouthSkin = renderers.OfType<SkinnedMeshRenderer>().First(r => r.name == "Face");
                var eyeSkin = renderers.OfType<SkinnedMeshRenderer>().First(r => r.name == "Face_Eye");
                var browSkin = renderers.OfType<SkinnedMeshRenderer>().First(r => r.name == "Brow");
                Assert.That(mouthSkin.GetBlendShapeWeight(mouthSkin.sharedMesh.GetBlendShapeIndex("Mouth_A01")), Is.GreaterThan(50f));
                Assert.That(eyeSkin.GetBlendShapeWeight(eyeSkin.sharedMesh.GetBlendShapeIndex("Eye_WinkB_L")), Is.GreaterThan(80f));
                Assert.That(browSkin.GetBlendShapeWeight(browSkin.sharedMesh.GetBlendShapeIndex("Brow_Angry_L")), Is.GreaterThan(40f));
            }
            finally { Object.DestroyImmediate(host); Object.DestroyImmediate(target); }

            var springs = new OfflineLiveSprings(clone.transform);
            springs.Step(0, 0, false, true);
            springs.Step(1, 1f / 60f, false, false);
            Assert.That(clone.GetComponentsInChildren<DynamicBone>().Length, Is.GreaterThan(0), "Expected Genshin secondary springs.");

            string exported = ExternalGmdl.Export(root, Path.Combine(library, "ExportReal"));
            foreach (var ext in new[] { "*.glb", "*.fbx" })
                Assert.That(new FileInfo(Directory.GetFiles(exported, ext).Single()).Length, Is.GreaterThan(10000));
        }
        finally
        {
            Object.DestroyImmediate(clone);
            ExternalGmdl.Release(root);
        }
    }

    [Test]
    public void PassiveRigMapsAnimatesAndExportsWithUnsignedVerticesAndSignedParents()
    {
        Fixture();
        File.WriteAllBytes(Path.Combine(folder, "tex/atlas.png"), Texture2D.whiteTexture.EncodeToPNG());
        Assert.That(GenshinModel.List(library).Single(), Is.EqualTo(file));
        var root = ExternalGmdl.Load(file, "genshin");
        var host = new GameObject("Actor");
        host.SetActive(false);
        var face = ScriptableObject.CreateInstance<FaceDrivenKeyTarget>();
        GameObject clone = null;
        try
        {
            root.SetActive(true);
            OfflineLiveVisual.ValidatePrefab(root);
            var row = new OfflineSlot { slot = 1, model = "local_genshin_fixture", alignLimbs = true };
            ExternalModelLibrary.Map(row, root.transform, "genshin");
            Assert.That(OfflineAvatarPose.ValidateTarget(root.transform, row), Is.GreaterThanOrEqualTo(16));
            clone = Object.Instantiate(root);
            var skin = clone.GetComponentInChildren<SkinnedMeshRenderer>();
            Assert.That(skin.sharedMesh.triangles[2], Is.EqualTo(128));
            Assert.That(skin.sharedMaterial.GetColor("_Color").g, Is.EqualTo(.5f));
            Assert.That(skin.sharedMaterial.GetTexture("_BaseMap"), Is.Not.Null);
            var springs = new OfflineLiveSprings(clone.transform);
            springs.Step(0, 0, false, true); springs.Step(1, 1f / 60, false, false);
            Assert.That(clone.GetComponentsInChildren<DynamicBone>().Single().ExternalClock, Is.True);
            Assert.That(root.GetComponentsInChildren<MonoBehaviour>(), Is.Empty);
            var actor = host.AddComponent<UmaContainerCharacter>();
            actor.FaceDrivenKeyTarget = face;
            face.MouthMorphs.Add(new FacialMorph { index = (int)FacialMouthId.TalkA_A_S, presentedWeight = .5f });
            foreach (bool left in new[] { true, false })
                face.EyeMorphs.Add(new FacialMorph { index = (int)FacialEyeId.CloseA, direction = left, presentedWeight = 1 });
            var binding = OfflineLiveFace.Bind(new Renderer[] { skin });
            binding.Apply(actor);
            Assert.That(skin.GetBlendShapeWeight(0), Is.EqualTo(50));
            Assert.That(skin.GetBlendShapeWeight(1), Is.EqualTo(100));
            face.MouthMorphs.Clear(); binding.Apply(actor);
            Assert.That(skin.GetBlendShapeWeight(0), Is.Zero);
            string output = ExternalGmdl.Export(root, Path.Combine(library, "Export"));
            foreach (var ext in new[] { "*.glb", "*.fbx" })
                Assert.That(new FileInfo(Directory.GetFiles(output, ext).Single()).Length, Is.GreaterThan(100));
        }
        finally
        {
            Object.DestroyImmediate(clone); Object.DestroyImmediate(host); Object.DestroyImmediate(face);
            ExternalGmdl.Release(root);
        }
    }
}
