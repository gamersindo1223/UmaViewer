using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using AnimateToUnity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

public class GachaCommentOverlayTests
{
    sealed class Fixture : IDisposable
    {
        public readonly GameObject CameraObject = new GameObject("comment test camera", typeof(Camera));
        public readonly GameObject SourceObject = new GameObject("comment test source", typeof(AnRoot));
        public readonly AnRootParameter Parameter = ScriptableObject.CreateInstance<AnRootParameter>();
        public readonly AnMeshParameter Meshes = ScriptableObject.CreateInstance<AnMeshParameter>();
        public readonly Texture2D Atlas = new Texture2D(4, 4);
        public AnManualPlayer Player;
        public AnRoot Source => SourceObject.GetComponent<AnRoot>();
        public Fixture()
        {
            Parameter._layerName = "UI"; Parameter._sortLayerName = SortingLayer.IDToName(0);
            Parameter._screenCastType = 1; Parameter._fitScreen = true; Parameter._baseScreenSize = new Vector2(40, 80);
            Parameter._scaleValue = 1; Parameter._baseFrameRate = 10; Parameter._rootMotionID = "root";
            Source._parameter = Parameter;
            Source._meshParameterGroup = new AnMeshParameterGroup { _meshParameterList = new List<AnMeshParameter> { Meshes } };
            Meshes._meshParameterGroupList = new List<AnMeshInfoParameterGroup>
            {
                new AnMeshInfoParameterGroup { _textureCombinationType = 3, _textureSetColor = Atlas,
                    _meshInfoParameterList = new List<AnMeshInfoParameter>
                    {
                        new AnMeshInfoParameter { _textureName = "dummy", _size = new Vector2(8, 12), _uvSize = new Vector2(.5f, .25f) },
                        new AnMeshInfoParameter { _textureName = "other", _size = new Vector2(7, 9), _uvOffset = new Vector2(.2f, .3f), _uvSize = new Vector2(.3f, .4f) }
                    } }
            };
        }
        public void Build(params AnMotionParameter[] motions)
        {
            Parameter._motionParameterGroup = new AnMotionParameterGroup { _motionParameterList = motions.ToList() };
            Player = new AnManualPlayer(Source, CameraObject.GetComponent<Camera>(), null, null, null);
        }
        public void Dispose()
        {
            Player?.Dispose(); UnityEngine.Object.DestroyImmediate(SourceObject); UnityEngine.Object.DestroyImmediate(CameraObject);
            UnityEngine.Object.DestroyImmediate(Parameter); UnityEngine.Object.DestroyImmediate(Meshes); UnityEngine.Object.DestroyImmediate(Atlas);
        }
    }
    static AnLabelParameter Label(string name, float start, float end) => new AnLabelParameter
    { _name = name, _timeRange = new Vector2(start, end), _nextLabel = "" };
    static AnMotionParameter Motion(string id, params AnPlaneParameter[] planes) => new AnMotionParameter
    { _id = id, _labelParamList = new[] { Label("in", 0, 5), Label("out", 7, 9) }, _planeParamList = planes.ToList() };
    static AnPlaneParameter Plane(string name, int index = 0) => new AnPlaneParameter
    {
        _objectName = name, _objectIndex = index, _objectType = 2, _stencilCompareFunc = -1,
        _timeRange = new Vector2(0, 9), _scale = Vector3.one, _color = Color.white,
        _textureNameList = new List<string> { "dummy" }
    };

    [Test]
    public void AuthoredParentLayoutSurvivesSamplingWithoutPortraitFitScale()
    {
        using (var f = new Fixture())
        {
            var camera = f.CameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.orthographicSize = 5; camera.aspect = 2;
            f.Parameter._scaleValue = 1.25f;
            f.Build(Motion("root", Plane("content")));
            var layout = new AnNativeUiLayout.Result(new Vector2(30, -70), new Vector2(400, 200), 2, 100);
            f.Player.SetParentLayout(layout);
            f.Player.SetTime(0);
            var root = f.Player.Root.transform;
            Assert.That(root.localPosition.x, Is.EqualTo(1.5f).Within(.00001));
            Assert.That(root.localPosition.y, Is.EqualTo(-3.5f).Within(.00001));
            Assert.That(root.localScale.x, Is.EqualTo(.0625f).Within(.00001));
            Assert.That(root.localScale.y, Is.EqualTo(root.localScale.x));
            f.Player.SetTime(2);
            Assert.That(root.localPosition.y, Is.EqualTo(-3.5f).Within(.00001));
            Assert.That(root.localScale.x, Is.EqualTo(.0625f).Within(.00001));
            f.Player.SetTime(.25f);
            Assert.That(root.localPosition.x, Is.EqualTo(1.5f).Within(.00001));
            f.Player.Dispose();
            Assert.Throws<ObjectDisposedException>(() => f.Player.SetParentLayout(layout));
        }
    }

    [Test]
    public void ParentLayoutRejectsUnimplementedFlashReferenceOverride()
    {
        using (var f = new Fixture())
        {
            f.Parameter._screenReferenceSize = new Vector2(50, 90);
            f.Build(Motion("root", Plane("content")));
            var layout = new AnNativeUiLayout.Result(Vector2.zero, new Vector2(400, 200), 2, 100);
            Assert.Throws<NotSupportedException>(() => f.Player.SetParentLayout(layout));
            Assert.DoesNotThrow(() => f.Player.SetTime(0), "The existing unparented Flash path remains separate.");
        }
    }

    [Test]
    public void GenericPlaceholderBindingIsPerTextureSlotAndKeepsNativeGeometry()
    {
        using (var f = new Fixture())
        {
            var plane = Plane("plane"); plane._textureNameList.Add("other");
            plane._textureKeyParam = new AnKeyParameter { _keyList = new List<Vector2> { new Vector2(0, 0), new Vector2(1, 1) } };
            f.Build(Motion("root", plane));
            var replacement = new Texture2D(128, 32);
            try
            {
                Assert.That(f.Player.BindTexture("dummy", replacement), Is.EqualTo(1));
                Assert.That(f.Player.BindTexture("not-authored", replacement), Is.Zero);
                f.Player.SetTime(0);
                var renderer = f.Player.Root.GetComponentInChildren<MeshRenderer>(); var block = new MaterialPropertyBlock();
                renderer.GetPropertyBlock(block); Assert.That(block.GetTexture("_MainTex"), Is.SameAs(replacement));
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                Assert.That(mesh.bounds.size.x, Is.EqualTo(8)); Assert.That(mesh.bounds.size.y, Is.EqualTo(12));
                Assert.That(mesh.uv[0], Is.EqualTo(Vector2.zero)); Assert.That(mesh.uv[1], Is.EqualTo(Vector2.one));
                f.Player.SetTime(1); renderer.GetPropertyBlock(block);
                Assert.That(block.GetTexture("_MainTex"), Is.SameAs(f.Atlas), "Replacement must not leak to another authored texture slot.");
                Assert.That(mesh.uv[0], Is.EqualTo(new Vector2(.2f, .3f)));
                f.Player.BindTexture("dummy", null); f.Player.SetTime(0); renderer.GetPropertyBlock(block);
                Assert.That(block.GetTexture("_MainTex"), Is.SameAs(f.Atlas));
            }
            finally { UnityEngine.Object.DestroyImmediate(replacement); }
        }
    }
    [Test]
    public void StencilAlphaWriterAndNestedReaderUseNativeReferenceAndOrder()
    {
        using (var f = new Fixture())
        {
            var mask = Plane("mask", 2); mask._objectType = 7; mask._stencilRef = 1;
            var content = Plane("comment");
            var root = Motion("root", mask); root._objectParamList = new List<AnObjectParameter>
            { new AnObjectParameter { _objectName = "group", _objectIndex = 1, _objectType = 1, _stencilRef = 1,
                _stencilCompareFunc = -1, _sortOffset = 17, _scale = Vector3.one, _color = Color.white,
                _timeRange = new Vector2(0, 9), _childMotionID = "child" } };
            f.Build(root, Motion("child", content)); f.Player.SetTime(.5f);
            var renderers = f.Player.Root.GetComponentsInChildren<MeshRenderer>();
            var writer = renderers.Single(r => r.name == "mask"); var reader = renderers.Single(r => r.name == "comment");
            Assert.That(writer.sharedMaterial.GetFloat("_StencilAlphaMask"), Is.EqualTo(1));
            Assert.That(writer.sharedMaterial.GetFloat("_ColorMask"), Is.Zero);
            Assert.That(writer.sharedMaterial.GetFloat("_StencilOp"), Is.EqualTo((int)StencilOp.Replace));
            Assert.That(reader.sharedMaterial.GetFloat("_Stencil"), Is.EqualTo(1));
            Assert.That(reader.sharedMaterial.GetFloat("_StencilComp"), Is.EqualTo((int)CompareFunction.Equal));
            Assert.That(writer.sortingOrder, Is.LessThan(reader.sortingOrder));
        }
    }
    [Test]
    public void ExplicitLabelSwitchKeepsNestedScalarAnimationRunning()
    {
        using (var f = new Fixture())
        {
            var plane = Plane("moving"); plane._timeRange = new Vector2(0, 40);
            plane._positionKeyParamList = new List<AnKeyParameter>
            { new AnKeyParameter { _keyList = new List<Vector2> { new Vector2(0, 0), new Vector2(40, 40) } } };
            var root = Motion("root"); root._objectParamList = new List<AnObjectParameter>
            { new AnObjectParameter { _objectName = "child", _objectType = 1, _stencilCompareFunc = -1,
                _scale = Vector3.one, _color = Color.white, _timeRange = new Vector2(0, 10), _childMotionID = "moving" } };
            var child = Motion("moving", plane); child._labelParamList = new[] { Label("loop", 0, 40) };
            f.Build(root, child); f.Player.SetTime(20); f.Player.PlayLabel("out", 20); f.Player.SetTime(21);
            var mesh = f.Player.Root.GetComponentInChildren<MeshFilter>().sharedMesh;
            Assert.That(mesh.bounds.center.x, Is.EqualTo(21).Within(.0001));
            f.Player.SetTime(2); Assert.That(mesh.bounds.center.x, Is.EqualTo(2).Within(.0001));
            f.Player.Reset(); f.Player.SetTime(0); Assert.That(mesh.bounds.center.x, Is.Zero.Within(.0001));
        }
    }
    [Test]
    public void NativeImageCommonRetainsOriginalIdentityAndImageBase()
    {
        Assert.That(typeof(Gallop.ImageCommon).Assembly.GetName().Name, Is.EqualTo("umamusume"));
        Assert.That(typeof(UnityEngine.UI.Image).IsAssignableFrom(typeof(Gallop.ImageCommon)), Is.True);
    }
    [Test]
    public void MissingPreparedCommentDoesNotShowAndDisposeIsIdempotent()
    {
        var camera = new GameObject("overlay lifecycle fixture", typeof(Camera));
        try
        {
            var overlay = new GachaCommentOverlay(camera.GetComponent<Camera>(), new Dictionary<string, UmaDatabaseEntry>(), null);
            Assert.That(overlay.Prepare(Array.Empty<GachaReplayEntry>()), Is.True);
            Assert.That(overlay.PlayIn(null, 0), Is.False); overlay.PlayOut(0); overlay.SetTime(0);
            Assert.That(overlay.IsVisible, Is.False); Assert.That(overlay.IsExitComplete, Is.False);
            overlay.Dispose(); overlay.Dispose();
            Assert.Throws<ObjectDisposedException>(() => overlay.SetTime(0));
        }
        finally { UnityEngine.Object.DestroyImmediate(camera); }
    }
    [Test]
    public void RoundedFrameCanArmCommentBeforeItsExactPresentationTimestamp()
    {
        var camera = new GameObject("armed comment fixture", typeof(Camera));
        GachaCommentOverlay overlay = null;
        try
        {
            overlay = new GachaCommentOverlay(camera.GetComponent<Camera>(), new Dictionary<string, UmaDatabaseEntry>(), null);
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            var entry = (GachaReplayEntry)Activator.CreateInstance(typeof(GachaReplayEntry), flags, null,
                new object[] { 123456, 1234, 3, 30, null, null, "Synthetic", null, null, null,
                    Array.Empty<UmaDatabaseEntry>(), Array.Empty<string>(), null }, null);
            typeof(GachaCommentOverlay).GetField("current", flags).SetValue(overlay, entry);
            typeof(GachaCommentOverlay).GetField("startedAt", flags).SetValue(overlay, 25f / 30f);
            Assert.That(GachaTimelineMath.Frame(0.82f), Is.EqualTo(25));
            overlay.SetTime(0.82f);
            Assert.That(overlay.HasPendingStart, Is.True);
            Assert.That(typeof(GachaCommentOverlay).GetField("current", flags).GetValue(overlay), Is.SameAs(entry));
            Assert.That(overlay.IsVisible, Is.False);
        }
        finally { overlay?.Dispose(); UnityEngine.Object.DestroyImmediate(camera); }
    }

    [Test]
    public void InstalledCommentDeserializesAndUsesItsOwnLabelAndLocatorTimes()
    {
        // The isolated EditMode runner deliberately has no UmaViewerMain. Native data must
        // be provisioned independently, not skipped or initialized by entering the real viewer.
        using var installed = new InstalledCommentAssets();
        var assets = installed.Assets;
        var camera = new GameObject("native comment asset fixture", typeof(Camera));
        AnManualPlayer player = null;
        using (var local = new AnLocalAssets(assets))
        {
            try
            {
                var source = local.Single<GameObject>(local.Resolve(GachaCommentOverlay.FlashPath)).GetComponentInChildren<AnRoot>(true);
                Assert.That(source, Is.Not.Null);
                var root = source._parameter._motionParameterGroup._motionParameterList.Single(m => m._id == source._parameter._rootMotionID);
                var inLabel = root._labelParamList.Single(l => l._name == "in");
                var outLabel = root._labelParamList.Single(l => l._name == "out");
                var locator = root._objectParamList.Single(n => n._objectName == "loc_unity_effect");
                player = new AnManualPlayer(source, camera.GetComponent<Camera>(), null, null, null);
                Assert.That(player.TryFirstRootVisibleTime(locator._objectName, inLabel._name, out double activation), Is.True);
                Assert.That(activation, Is.EqualTo(locator._timeRange.x - inLabel._timeRange.x).Within(.00001));
                Assert.That(player.BindTexture("dum_comment00", Texture2D.whiteTexture), Is.GreaterThan(0));
                player.PlayLabel("out", 10); Assert.That(player.RootSample.Time, Is.EqualTo(outLabel._timeRange.x));
                var mask = player.Root.GetComponentsInChildren<MeshRenderer>(true).Single(r => r.sharedMaterial.GetFloat("_StencilAlphaMask") == 1);
                Assert.That(mask.name, Is.EqualTo(root._planeParamList.Single(n => n._objectType == 7)._objectName));
            }
            finally { player?.Dispose(); UnityEngine.Object.DestroyImmediate(camera); }
        }
    }

    sealed class InstalledCommentAssets : IDisposable
    {
        readonly Config previous = Config.Instance;
        readonly string previousPath = Config.configPath;
        readonly Dictionary<string, string> fingerprints = new Dictionary<string, string>(StringComparer.Ordinal);
        public readonly Dictionary<string, UmaDatabaseEntry> Assets = new Dictionary<string, UmaDatabaseEntry>(StringComparer.Ordinal);
        FileStream configReadGuard;
        bool disposed;

        public InstalledCommentAssets()
        {
            try
            {
                string persistent = Environment.GetEnvironmentVariable("UMA_NATIVE_PERSISTENT");
                Assert.That(persistent, Is.Not.Null.And.Not.Empty,
                    "UMA_NATIVE_PERSISTENT must identify the installed JP data for this required native test.");
                string input = Environment.GetEnvironmentVariable("UMAVIEWER_TEST_CONFIG") ?? previousPath;
                Assert.That(File.Exists(input), Is.True, "Read existing Config only; never construct/write it in a test.");
                configReadGuard = new FileStream(input, FileMode.Open, FileAccess.Read, FileShare.Read);
                fingerprints.Add(input, Fingerprint(input));
                // Config's constructor always writes, including on load. Use its existing JSON
                // and keys without invoking it or changing the original path/object/arrays.
                var config = (Config)FormatterServices.GetUninitializedObject(typeof(Config));
                JsonUtility.FromJsonOverwrite(File.ReadAllText(input), config);
                Assert.That(config.Region, Is.EqualTo(Region.Jp));
                Assert.That(config.WorkMode, Is.EqualTo(WorkMode.Default));
                Assert.That(Path.GetFullPath(persistent).TrimEnd('/', '\\'),
                    Is.EqualTo(Path.GetFullPath(config.MainPath).TrimEnd('/', '\\')).IgnoreCase,
                    "Native test input and existing Config must identify the same installed cache.");
                config.MainPath = persistent;
                config.DownloadMissingResources = false;
                config.ABKey = DecodeKey(config.ABKeyText);
                Config.Instance = config;
                string meta = Path.Combine(persistent, "meta");
                foreach (string suffix in new[] { "", "-wal", "-shm", "-journal" })
                    fingerprints.Add(meta + suffix, Fingerprint(meta + suffix));
                Assert.That(File.Exists(meta), Is.True, "Native metadata is missing; no download/fallback is allowed.");

                IntPtr database = Sqlite3MC.Open(meta, Sqlite3MC.SQLITE_OPEN_READONLY);
                try
                {
                    if (!Sqlite3MC.ValidateReadable(database, out _))
                    {
                        // Same installed JP cipher/key contract as UmaDatabaseController. Derive
                        // into a new array: GenFinalKey mutates its argument, so never borrow it.
                        byte[] key = DecodeKey(config.DBKeyText), basis = DecodeKey(config.DBBaseKeyText);
                        Assert.That(basis.Length, Is.GreaterThanOrEqualTo(13));
                        for (int i = 0; i < key.Length; i++) key[i] ^= basis[i % 13];
                        Assert.That(Sqlite3MC.MC_Config(database, "cipher", 3), Is.GreaterThanOrEqualTo(0));
                        Assert.That(Sqlite3MC.Key_SetBytes(database, key), Is.EqualTo(Sqlite3MC.SQLITE_OK));
                        Assert.That(Sqlite3MC.ValidateReadable(database, out string error), Is.True, error);
                    }
                    var pending = new Queue<string>(); pending.Enqueue(GachaCommentOverlay.FlashPath);
                    while (pending.Count > 0)
                    {
                        string name = pending.Dequeue();
                        if (Assets.ContainsKey(name)) continue;
                        UmaDatabaseEntry entry = null;
                        // Names come only from the fixed resource identity and DB dependencies.
                        // Escape SQL literals; neither resource paths nor content hashes are invented.
                        Sqlite3MC.ForEachRow("SELECT m,n,h,d,e,l FROM a WHERE n='" + name.Replace("'", "''") + "'", database, row =>
                        {
                            Assert.That(entry, Is.Null, "Ambiguous native resource: " + name);
                            Assert.That(Enum.TryParse(Sqlite3MC.ColumnText(row, 0), out UmaFileType type), Is.True);
                            entry = new UmaDatabaseEntry { Type = type, Name = Sqlite3MC.ColumnText(row, 1),
                                Url = Sqlite3MC.ColumnText(row, 2), Prerequisites = Sqlite3MC.ColumnText(row, 3),
                                Key = Sqlite3MC.ColumnInt64(row, 4), Size = Sqlite3MC.ColumnInt64(row, 5) };
                        });
                        Assert.That(entry, Is.Not.Null, "Required native comment resource is not indexed: " + name);
                        Assert.That(File.Exists(entry.Path), Is.True, "Native dependency is not local: " + name);
                        Assert.That(new FileInfo(entry.Path).Length, Is.EqualTo(entry.Size), "Native resource size differs: " + name);
                        if (!fingerprints.ContainsKey(entry.Path)) fingerprints.Add(entry.Path, Fingerprint(entry.Path));
                        Assets.Add(name, entry);
                        foreach (string dependency in (entry.Prerequisites ?? "").Split(';'))
                            if (!string.IsNullOrWhiteSpace(dependency)) pending.Enqueue(dependency);
                    }
                }
                finally { Assert.That(Sqlite3MC.Close(database), Is.EqualTo(Sqlite3MC.SQLITE_OK), "Native read handle leaked."); }
            }
            catch { Dispose(); throw; }
        }

        static byte[] DecodeKey(string hex)
        {
            Assert.That(hex, Is.Not.Null.And.Not.Empty, "Use the existing configured native key; no guessed defaults.");
            Assert.That(hex.Length % 2, Is.Zero);
            return Enumerable.Range(0, hex.Length / 2).Select(i => Convert.ToByte(hex.Substring(i * 2, 2), 16)).ToArray();
        }

        static string Fingerprint(string path)
        {
            if (!File.Exists(path)) return "absent";
            var info = new FileInfo(path);
            long length = info.Length, write = info.LastWriteTimeUtc.Ticks;
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var sha = SHA256.Create();
            string hash = BitConverter.ToString(sha.ComputeHash(file));
            info.Refresh();
            Assert.That(info.Length, Is.EqualTo(length), "Source changed during read: " + path);
            Assert.That(info.LastWriteTimeUtc.Ticks, Is.EqualTo(write), "Source changed during read: " + path);
            return length + ":" + write + ":" + hash;
        }

        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            try
            {
                Config.Instance = previous;
                Config.configPath = previousPath;
                foreach (var pair in fingerprints)
                    Assert.That(Fingerprint(pair.Key), Is.EqualTo(pair.Value), "Required read-only source changed: " + pair.Key);
            }
            finally { configReadGuard?.Dispose(); }
        }
    }

}
