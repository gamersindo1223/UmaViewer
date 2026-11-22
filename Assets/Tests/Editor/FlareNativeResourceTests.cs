using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using Gallop;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// Main runs these after compilation/import. No source test substitutes a native import or pixel
// reference. Explicit local environment paths avoid machine-specific production constants.
public sealed class FlareNativeResourceTests
{
    private sealed class ExactProvider : ILiveMovieExactAssetProvider
    {
        public readonly List<LiveResourceLocation> Requests = new List<LiveResourceLocation>();
        public readonly Texture2D Texture = new Texture2D(7, 11);
        public int Released;
        public LiveMovieAssetLease Acquire(string path, Type type) => throw new InvalidOperationException("PPtr fallback must use exact container identity.");
        public LiveMovieAssetLease Acquire(LiveResourceLocation location, Type type)
        {
            Assert.That(type, Is.EqualTo(typeof(Texture2D))); Requests.Add(location);
            return new LiveMovieAssetLease(Texture, () => Released++);
        }
    }
    private static LiveResourceLocation Location(string key, string assetPath)
    {
        // The runtime ctor intentionally remains internal to the source assembly. Test reflection
        // constructs an explicit container witness without changing shared public routing APIs.
        return (LiveResourceLocation)Activator.CreateInstance(typeof(LiveResourceLocation),
            BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { key, assetPath }, null);
    }
    [Test]
    public void NativeUnityTypeTreeHash128CommonStringIsKnownAndUnknownHighBitOffsetIsRejected()
    {
        var readerType = typeof(LiveNativeFlareDataResolver).Assembly.GetType("Gallop.Live.NativeFlareBundleReader");
        Assert.That(readerType, Is.Not.Null);
        var method = readerType.GetMethod("TreeString", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.That(method, Is.Not.Null);
        string Decode(uint offset)
        {
            try { return (string)method.Invoke(null, new object[] { Array.Empty<byte>(), offset }); }
            catch (TargetInvocationException error)
            { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw(); throw; }
        }
        // Installed UnityPlayer common table: file offset26741600, Hash128 at byte1161.
        Assert.That(Decode(0x80000489u), Is.EqualTo("Hash128"));
        Assert.That(Decode(0x80000480u), Is.EqualTo("FileSize"));
        var error = Assert.Throws<InvalidDataException>(() => Decode(0x8000048Au));
        Assert.That(error.Message, Does.Contain("Unknown Unity type-tree common string offset"));
        Assert.Throws<InvalidDataException>(() => Decode(1161u), "An unmarked offset belongs to the local string buffer.");
    }

    [TestCase("assets/_gallopresources/bundle/resources/3d/env/live/live10112/pfb_env_live10112_controller000.prefab", "3d/env/live/live10112/pfb_env_live10112_controller000")]
    [TestCase("assets/_gallopresources/resources/3d/env/example.asset", "3d/env/example")]
    [TestCase("assets/_gallopresources/sourceresources/3d/env/example.asset", "sourceresources/3d/env/example")]
    [TestCase("assets/unrelated/resources/3d/env/example.asset", null)]
    public void NativeContainerPathRetainsFullLogicalIdentityAcrossAuthoredRoots(string path, string expected)
    {
        var type = typeof(LiveNativeFlareDataResolver).Assembly.GetType("Gallop.Live.NativeFlareBundleReader");
        var method = type.GetMethod("CatalogPath", BindingFlags.Static | BindingFlags.NonPublic);
        Assert.That(method.Invoke(null, new object[] { path }), Is.EqualTo(expected));
    }

    const BindingFlags InstanceFields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static object Invoke(object target, string name, params object[] args)
    {
        var method = target.GetType().GetMethod(name, InstanceFields);
        Assert.That(method, Is.Not.Null, name);
        try { return method.Invoke(target, args); }
        catch (TargetInvocationException error)
        { System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw(); throw; }
    }
    static object Field(object target, string name) => target.GetType().GetField(name, InstanceFields).GetValue(target);
    static void Set(object target, string name, object value) => target.GetType().GetField(name, InstanceFields).SetValue(target, value);
    static Dictionary<string, object> Row(params object[] values)
    {
        var result = new Dictionary<string, object>(StringComparer.Ordinal);
        for (int i = 0; i < values.Length; i += 2) result.Add((string)values[i], values[i + 1]);
        return result;
    }
    static List<object> Rows(params object[] values) => new List<object>(values);
    static object PPtr(long id) => Row("m_FileID", 0, "m_PathID", id);

    // A decoded metadata fixture, not a replacement deserializer. Populate the reader's existing
    // object cache to exercise production Asset/Location and the imported structural mapper without
    // Unity bundle import, native files, or a public test-only factory.
    sealed class EmbeddedFixture : IDisposable
    {
        internal const string Key = "3d/env/live/fixture/controller";
        internal const string Cab = "CAB-stage-embedded-fixture";
        internal const string Path = "assets/_gallopresources/bundle/resources/3d/env/live/fixture/controller.prefab";
        readonly List<Object> owned = new List<Object>();
        readonly object reader, file, map;
        readonly IDictionary container;
        readonly Type pointerType;
        internal readonly GameObject Root, First, Second, Held, Selected, Unrelated;
        internal readonly Material MaterialA, MaterialB;
        internal readonly StageController Controller;
        internal readonly Dictionary<string, UmaDatabaseEntry> Catalog = new Dictionary<string, UmaDatabaseEntry>();
        internal int Loads;
        internal object Reader => reader;
        internal object Map => map;
        internal LiveResourceLocation Source => Location(Key, Path);
        T Own<T>(T value) where T : Object { owned.Add(value); return value; }
        internal EmbeddedFixture()
        {
            var assembly = typeof(LiveNativeFlareDataResolver).Assembly;
            var raw = assembly.GetType("Gallop.Live.NativeFlareBundleReader", true);
            var bundleType = raw.GetNestedType("Bundle", BindingFlags.Public | BindingFlags.NonPublic);
            var fileType = raw.GetNestedType("File", BindingFlags.Public | BindingFlags.NonPublic);
            pointerType = raw.GetNestedType("Pointer", BindingFlags.Public | BindingFlags.NonPublic);
            var infoType = raw.GetNestedType("ObjectInfo", BindingFlags.Public | BindingFlags.NonPublic);
            Catalog.Add(Key, new UmaDatabaseEntry { Name = Key });
            reader = Activator.CreateInstance(raw, InstanceFields, null, new object[] { Catalog, null }, null);
            var bundle = FormatterServices.GetUninitializedObject(bundleType);
            Set(bundle, "Owner", reader); Set(bundle, "Key", Key); Set(bundle, "Entry", Catalog[Key]);
            var files = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(string), fileType));
            Set(bundle, "Files", files);
            file = Activator.CreateInstance(fileType, InstanceFields, null, new object[] { bundle, Cab, 0L, 0L }, null);
            Set(file, "_loaded", true); files.Add(Cab, file);
            ((IDictionary)Field(reader, "_bundles")).Add(Key, bundle);
            container = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(string), pointerType));
            Set(file, "_container", container);
            var types = (IList)Field(file, "_types");
            var tupleType = types.GetType().GetGenericArguments()[0];
            int AddType(int kind) { int ordinal = types.Count; types.Add(Activator.CreateInstance(tupleType, new object[] { kind, null })); return ordinal; }
            void Add(long id, int kind, Dictionary<string, object> fields)
            {
                var info = Activator.CreateInstance(infoType, InstanceFields, null, new object[] { 0L, 0, AddType(kind) }, null);
                ((IDictionary)Field(file, "_objects")).Add(id, info);
                ((IDictionary)Field(file, "_read")).Add(id, fields);
            }
            void Go(long id, params long[] components) => Add(id, 1,
                Row("m_Name", id == 1 ? "root" : "same", "m_Component", Rows(components.Select(n => (object)Row("component", PPtr(n))).ToArray())));
            void Transform(long id, long owner, params long[] children) => Add(id, 4,
                Row("m_GameObject", PPtr(owner), "m_Children", Rows(children.Select(PPtr).ToArray())));
            void Script(long id, Type type) => Add(id, 115, Row("m_ClassName", type.Name,
                "m_Namespace", type.Namespace ?? string.Empty, "m_AssemblyName", type.Assembly.GetName().Name + ".dll"));
            Go(1, 2, 3); Transform(2, 1, 12, 22); Script(4, typeof(StageController));
            Add(3, 114, Row("m_Script", PPtr(4), "_stageObjects", Rows(PPtr(11), PPtr(0), PPtr(21)),
                "_stageObjectSelects", Rows(Row("_prefabName", "choice", "_condition", 1, "_selectIndex", 0, "_stageObjectArray", Rows(PPtr(41)))),
                "_animationObjects", Rows(PPtr(21)), "_washLightMaterials", Rows(PPtr(31), PPtr(32)),
                "_neonMaterialInfos", Rows(Row("_mainMaterial", PPtr(32), "_backMaterial", PPtr(31))),
                "_laserObjects", Rows(), "_stageObjectUnits", Rows(), "_laserMaterials", Rows(), "_footLightMaterials", Rows(),
                "_uvScrollLightMaterials", Rows(), "_appTimeMaterialArray", Rows(), "_movieMaterialInfos", Rows()));
            Go(11, 12, 13, 14); Transform(12, 11); Script(15, typeof(AssetHolder));
            Add(13, 23, Row("m_Materials", Rows(PPtr(31), PPtr(32))));
            Add(14, 114, Row("m_Script", PPtr(15), "_assetTable", Row("list", Rows(Row("Key", "held", "Value", PPtr(51))))));
            Go(21, 22); Transform(22, 21); Go(41, 42); Transform(42, 41); Go(51, 52); Transform(52, 51); Go(61, 62); Transform(62, 61);
            Add(31, 21, Row("m_Name", "same")); Add(32, 21, Row("m_Name", "same"));
            container.Add(Path, Pointer(1));
            Root = Own(new GameObject("root")); Root.SetActive(false); Controller = Root.AddComponent<StageController>();
            First = Own(new GameObject("same")); First.transform.SetParent(Root.transform, false);
            Second = Own(new GameObject("same")); Second.transform.SetParent(Root.transform, false);
            Held = Own(new GameObject("same")); Held.SetActive(false); Selected = Own(new GameObject("same")); Selected.SetActive(false);
            Unrelated = Own(new GameObject("same")); Unrelated.SetActive(false);
            var shader = Shader.Find("Hidden/UmaViewer/Tests/LiveStageRuntimeProperties"); Assert.That(shader, Is.Not.Null);
            MaterialA = Own(new Material(shader) { name = "same" }); MaterialB = Own(new Material(shader) { name = "same" });
            First.AddComponent<MeshRenderer>().sharedMaterials = new[] { MaterialA, MaterialB };
            First.AddComponent<AssetHolder>()._assetTable = new AssetTable { list = new List<StringObjectPair> { new StringObjectPair { Key = "held", Value = Held } } };
            Controller._stageObjects = new List<GameObject> { First, null, Second };
            Controller._stageObjectSelects = new[] { new StageController.StageObjectSelect { _prefabName = "choice", _condition = StageController.StageObjectSelect.Condition.Direct,
                _stageObjectArray = new[] { Selected } } };
            Set(Controller, "_animationObjects", new[] { Second }); Set(Controller, "_washLightMaterials", new[] { MaterialA, MaterialB });
            Set(Controller, "_neonMaterialInfos", new[] { new NeonMaterialController.NeonMaterialInfo { MainMaterial = MaterialB, BackMaterial = MaterialA } });
            map = Activator.CreateInstance(assembly.GetType("Gallop.Live.LiveEmbeddedAssetMap", true), InstanceFields, null, new[] { reader }, null);
        }
        internal object Pointer(long id) => Activator.CreateInstance(pointerType, InstanceFields, null, new object[] { file, id }, null);
        internal LiveResourceLocation At(long id) => (LiveResourceLocation)Invoke(reader, "Location", Pointer(id), Source);
        internal Object Resolve(LiveResourceLocation location, Type type)
        {
            Func<LiveResourceLocation, Type, Object> load = (source, expected) =>
            { Assert.That(source, Is.EqualTo(Source)); Assert.That(expected, Is.EqualTo(typeof(GameObject))); Loads++; return Root; };
            return (Object)Invoke(map, "Resolve", location, type, load);
        }
        internal void Alias(string path, long id) => container.Add(path, Pointer(id));
        internal void DisposeMap() => ((IDisposable)map).Dispose();
        public void Dispose()
        {
            DisposeMap(); ((IDisposable)reader).Dispose();
            for (int i = owned.Count - 1; i >= 0; i--) if (owned[i] != null) Object.DestroyImmediate(owned[i]);
        }
    }

    [Test]
    public void EmbeddedSourcesRoundtripAcrossReadersWithoutInventingContainerPaths()
    {
        using (var first = new EmbeddedFixture())
        using (var second = new EmbeddedFixture())
        {
            var source = first.At(21);
            Assert.That(source.CatalogKey, Is.EqualTo(EmbeddedFixture.Key)); Assert.That(source.AssetPath, Is.Null);
            Assert.That(source.SerializedFileName, Is.EqualTo(EmbeddedFixture.Cab)); Assert.That(source.SerializedPathId, Is.EqualTo(21));
            Assert.That(source.IsExact, Is.True); Assert.That(source, Is.EqualTo(second.At(21))); Assert.That(source, Is.Not.EqualTo(second.At(11)));
            Assert.That(Invoke(second.Reader, "Asset", source), Is.EqualTo(second.Pointer(21)));
            Assert.That(Invoke(second.Reader, "Asset", first.Source), Is.EqualTo(second.Pointer(1)));
            Assert.That(first.At(1).AssetPath, Is.EqualTo(EmbeddedFixture.Path));
            var foreign = (LiveResourceLocation)Activator.CreateInstance(typeof(LiveResourceLocation), InstanceFields, null,
                new object[] { EmbeddedFixture.Key, "CAB-unrelated", 21L, first.Source }, null);
            Assert.Throws<InvalidDataException>(() => Invoke(second.Reader, "Asset", foreign));
        }
    }
    [Test]
    public void EmbeddedStageFieldsChildrenMaterialsAndHeldPrefabsKeepExactDuplicateOccurrences()
    {
        using (var fixture = new EmbeddedFixture())
        {
            string firstBefore = UnityEditor.EditorJsonUtility.ToJson(fixture.First);
            string materialBefore = UnityEditor.EditorJsonUtility.ToJson(fixture.MaterialA);
            Assert.That(fixture.Resolve(fixture.At(21), typeof(GameObject)), Is.SameAs(fixture.Second));
            Assert.That(fixture.Resolve(fixture.At(11), typeof(GameObject)), Is.SameAs(fixture.First));
            Assert.That(fixture.Resolve(fixture.At(41), typeof(GameObject)), Is.SameAs(fixture.Selected));
            Assert.That(fixture.Resolve(fixture.At(51), typeof(GameObject)), Is.SameAs(fixture.Held));
            Assert.That(fixture.Resolve(fixture.At(31), typeof(Material)), Is.SameAs(fixture.MaterialA));
            Assert.That(fixture.Resolve(fixture.At(32), typeof(Material)), Is.SameAs(fixture.MaterialB));
            Assert.That(fixture.Loads, Is.EqualTo(1));
            Assert.That(UnityEditor.EditorJsonUtility.ToJson(fixture.First), Is.EqualTo(firstBefore));
            Assert.That(UnityEditor.EditorJsonUtility.ToJson(fixture.MaterialA), Is.EqualTo(materialBefore));
            Assert.Throws<InvalidDataException>(() => fixture.Resolve(fixture.At(61), typeof(GameObject)), "An unrelated same-name object is not a source.");
            Assert.That(((IDictionary)Field(fixture.Map, "objects")).Count, Is.Zero, "Failed binding clears partial cached identities.");
            Assert.That(fixture.Resolve(fixture.At(21), typeof(GameObject)), Is.SameAs(fixture.Second));
        }
    }
    [Test]
    public void MissingManagedStageFieldCanUseExactHierarchyButForeignFieldCannotReplaceIt()
    {
        using (var fixture = new EmbeddedFixture())
        {
            fixture.Controller._stageObjects = null;
            Set(fixture.Controller, "_washLightMaterials", null);
            Assert.That(fixture.Resolve(fixture.At(11), typeof(GameObject)), Is.SameAs(fixture.First));
            Assert.That(fixture.Resolve(fixture.At(32), typeof(Material)), Is.SameAs(fixture.MaterialB), "Renderer slot recovers the same exact raw material.");
        }
        using (var fixture = new EmbeddedFixture())
        {
            fixture.Controller._stageObjects[2] = fixture.Unrelated;
            Assert.Throws<InvalidDataException>(() => fixture.Resolve(fixture.At(21), typeof(GameObject)));
            Assert.That(((IDictionary)Field(fixture.Map, "objects")).Count, Is.Zero);
        }
    }
    [Test]
    public void ExactEmbeddedMappingRejectsChangedOrdinalsTypeMismatchAndContainerAliases()
    {
        using (var fixture = new EmbeddedFixture())
        {
            fixture.Controller._stageObjects.RemoveAt(1);
            Assert.Throws<InvalidDataException>(() => fixture.Resolve(fixture.At(21), typeof(GameObject)));
        }
        using (var fixture = new EmbeddedFixture())
        {
            fixture.Second.name = "changed";
            Assert.Throws<InvalidDataException>(() => fixture.Resolve(fixture.At(21), typeof(GameObject)));
        }
        using (var fixture = new EmbeddedFixture())
        {
            Assert.Throws<InvalidDataException>(() => fixture.Resolve(fixture.At(21), typeof(Material)));
            fixture.Alias("assets/_gallopresources/resources/alias.prefab", 1);
            Assert.Throws<InvalidDataException>(() => fixture.At(1));
            Assert.That(Invoke(fixture.Reader, "Asset", fixture.Source), Is.EqualTo(fixture.Pointer(1)), "An explicit unique path still resolves exactly.");
        }
    }
    [Test]
    public void EmbeddedMapperCleanupRetiresCachesWithoutDestroyingBorrowedSourceObjects()
    {
        using (var fixture = new EmbeddedFixture())
        {
            fixture.Resolve(fixture.At(51), typeof(GameObject)); fixture.DisposeMap(); fixture.DisposeMap();
            Assert.That(((IDictionary)Field(fixture.Map, "objects")).Count, Is.Zero);
            Assert.That(((IDictionary)Field(fixture.Map, "pointers")).Count, Is.Zero);
            Assert.That(fixture.Root != null && fixture.Held != null && fixture.MaterialA != null, Is.True);
            Assert.Throws<ObjectDisposedException>(() => fixture.Resolve(fixture.At(51), typeof(GameObject)));
            ((IDisposable)fixture.Reader).Dispose();
            Assert.Throws<ObjectDisposedException>(() => Invoke(fixture.Reader, "Asset", fixture.Source));
        }
    }

    [Test]
    [Category("NativeReference")]
    public void ActualLensFlareDataBundlePPtrResolvesTextureAndReleasesLastLease()
    {
        // Prepared by main from the native fields cited in the external handoff. Input files must
        // be unmodified, decoded bundles in an isolated directory, never imported into Assets.
        string dataPath = Environment.GetEnvironmentVariable("UMAVIEWER_FLARE_REFERENCE_DATA_BUNDLE");
        string texturePath = Environment.GetEnvironmentVariable("UMAVIEWER_FLARE_REFERENCE_TEXTURE_BUNDLE");
        if (string.IsNullOrEmpty(dataPath) || string.IsNullOrEmpty(texturePath))
            Assert.Ignore("Native flare data/texture bundle paths not supplied; PPtr reference test has not run.");
        Assert.That(File.Exists(dataPath), Is.True); Assert.That(File.Exists(texturePath), Is.True);
        const string dataKey = "sourceresources/3d/env/live/common/lensflare/flare009/flares/flare009_02";
        const string textureKey = "sourceresources/3d/env/live/common/lensflare/flare009/textures/tex_env_live_cmn_flare009";
        var catalog = new Dictionary<string, UmaDatabaseEntry>
        {
            [dataKey] = new UmaDatabaseEntry { Name = dataKey, Prerequisites = textureKey },
            [textureKey] = new UmaDatabaseEntry { Name = textureKey }
        };
        var provider = new ExactProvider();
        using (var resolver = new LiveNativeFlareDataResolver(catalog, provider,
            entry => new FileStream(entry.Name == dataKey ? dataPath : texturePath, FileMode.Open, FileAccess.Read, FileShare.Read)))
        {
            try
            {
                var source = Location(dataKey, "assets/_gallopresources/" + dataKey + ".asset");
                using (var first = resolver.Acquire(source))
                using (var second = resolver.Acquire(source))
                {
                    Assert.That(first.Data, Is.SameAs(second.Data)); Assert.That(first.Data.Texture, Is.SameAs(provider.Texture));
                    Assert.That(first.Data.TextureLayout, Is.EqualTo(LensFlareData.Layout.Large4Small));
                    Assert.That(first.Data.ElementArray.Length, Is.EqualTo(15)); Assert.That(first.Data.UseFog, Is.False);
                    Assert.That(first.Data.ElementArray[0].Position, Is.EqualTo(1.2f));
                    Assert.That(first.Data.ElementArray[0].Size, Is.EqualTo(8.5f));
                    Assert.That(first.Data.ElementArray[3].Size, Is.EqualTo(-2f), "Native negative size must not be clamped.");
                    Assert.That(first.Data.ElementArray[4].Rotate, Is.True); Assert.That(first.Data.ElementArray[4].Fade, Is.True);
                    Assert.That(provider.Requests.Count, Is.EqualTo(1));
                    Assert.That(provider.Requests[0].CatalogKey, Is.EqualTo(textureKey));
                    Assert.That(provider.Requests[0].AssetPath, Does.StartWith("assets/_gallopresources/sourceresources/"));
                    Assert.Throws<InvalidOperationException>(() => resolver.Dispose(), "Live data leases prevent premature provider teardown.");
                }
                Assert.That(provider.Released, Is.EqualTo(1)); Assert.That(resolver.ResolvedDataCount, Is.Zero);
            }
            finally { Object.DestroyImmediate(provider.Texture); }
        }
    }
}
