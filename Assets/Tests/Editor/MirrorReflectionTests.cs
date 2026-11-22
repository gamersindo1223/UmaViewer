using System;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.CutIn.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Authored offline. Main session runs these after import; no test execution claimed here.
    public class MirrorReflectionTests
    {
        private GameObject _owner, _cameraObject;
        private Material _a, _b;
        private MirrorReflection _mirror;
        private MeshRenderer _renderer;
        private Camera _camera;

        [SetUp]
        public void Setup()
        {
            _owner = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _owner.name = "Mirror fixture";
            _renderer = _owner.GetComponent<MeshRenderer>();
            _a = new Material(Shader.Find("Hidden/UmaViewer/Tests/MirrorReceiver"));
            _b = new Material(_a);
            _renderer.sharedMaterials = new[] { _a, _b };
            _mirror = _owner.AddComponent<MirrorReflection>();
            _cameraObject = new GameObject("Explicit mirror source");
            _camera = _cameraObject.AddComponent<Camera>();
            _camera.enabled = false;
        }
        [TearDown]
        public void Cleanup()
        {
            Object.DestroyImmediate(_owner);
            Object.DestroyImmediate(_cameraObject);
            Object.DestroyImmediate(_a);
            Object.DestroyImmediate(_b);
        }
        [Test]
        public void SerializedSchemaAndOctoberDefaultsArePreserved()
        {
            var fields = typeof(MirrorReflection).GetFields(BindingFlags.Instance | BindingFlags.NonPublic)
                .Where(f => f.IsDefined(typeof(SerializeField), false)).Select(f => f.Name).ToArray();
            Assert.That(fields, Is.EquivalentTo(new[] { "_renderLayers", "_mirrorTextureSize", "_mirrorCliipPlaneOffset", "_baseCamera",
                "_mirrorReflectionRate", "_mirrorDistortionTileOffset", "_mirrorDistortionPower", "_direction", "_mirrorReflectionColor",
                "_backgroundColor", "_useBackgroundColor", "_useMirrorTextureScale", "_mirrorTextureScaleForBaseCamera" }));
            Assert.That(MirrorReflection.DEFAULT_DIST_POWER_VALUE, Is.EqualTo(new Vector4(1, 1, 0, 0)));
            Assert.That(MirrorReflection.DEFAULT_DIST_MAP_TILE_OFFSET_VALUE, Is.EqualTo(new Vector4(1, 1, 0, 0)));
            Assert.That(_mirror.MirrorClipPlaneOffset, Is.EqualTo(0.07f));
            Assert.That(_mirror.MirrorReflectionRate, Is.EqualTo(1));
            Assert.That(_mirror.MirrorReflectionColor, Is.EqualTo(Color.white));
            Assert.That(_mirror.IsSimpleMirror && _mirror.IsEnableBlur, Is.True);
            Assert.That(_mirror.IsEnableMsaa, Is.False);
            Assert.That(_mirror.BlurDownSample, Is.Zero);
        }
        [Test]
        public void InitializeRequiresExplicitCameraAndDoesNotMutateSource()
        {
            Assert.Throws<ArgumentNullException>(() => _mirror.Initialize(null));
            _camera.fieldOfView = 51;
            _camera.aspect = 1.7f;
            var view = _camera.worldToCameraMatrix;
            var projection = _camera.projectionMatrix;
            _mirror.Initialize(_camera);
            Assert.That(_mirror.BaseCamera, Is.SameAs(_camera));
            Assert.That(_mirror.MirrorCamera.enabled, Is.False);
            Assert.That(_mirror.MirrorCamera.depth, Is.EqualTo(-100));
            Assert.That(_mirror.MirrorCamera.allowHDR || _mirror.MirrorCamera.allowMSAA, Is.False);
            Assert.That(_mirror.MirrorCamera.transform.parent, Is.SameAs(_owner.transform));
            Assert.That(_owner.activeSelf, Is.False);
            _mirror.SetActive(true);
            Assert.That(_mirror.CanRender(_camera), Is.True);
            Assert.That(_mirror.CanRender(_mirror.MirrorCamera), Is.False);
            Assert.That(_camera.fieldOfView, Is.EqualTo(51));
            Assert.That(_camera.aspect, Is.EqualTo(1.7f));
            Assert.That(_camera.worldToCameraMatrix, Is.EqualTo(view));
            Assert.That(_camera.projectionMatrix, Is.EqualTo(projection));
            _mirror.Initialize(_camera); // Idempotent, no material recapture or extra camera.
            Assert.That(_owner.GetComponentsInChildren<Camera>(true).Length, Is.EqualTo(1));
        }
        [Test]
        public void ReceiverMaterialsAreClonedLastDefaultsWinAndCleanupRestoresOriginals()
        {
            _a.SetVector("_DistPower", new Vector4(2, 3, 4, 5));
            var power = new Vector4(6, 7, 8, 9);
            var tile = new Vector4(10, 11, 12, 13);
            _b.SetVector("_DistPower", power);
            _b.SetVector("_DistMap_ST", tile);
            _mirror.Initialize(_camera);
            var clones = _renderer.sharedMaterials;
            Assert.That(clones[0], Is.Not.SameAs(_a));
            Assert.That(clones[1], Is.Not.SameAs(_b));
            Assert.That(_mirror.GetDefaultMirrorDistortionPower(), Is.EqualTo(power));
            Assert.That(_mirror.GetDefaultMirrorDistortionMapTileOffset(), Is.EqualTo(tile));
            Assert.That(_mirror.MirrorDistortionPower, Is.EqualTo(power));
            Assert.That(_mirror.MirrorDistortionTileOffset, Is.EqualTo(tile));
            Assert.That(_a.GetVector("_DistPower"), Is.EqualTo(new Vector4(2, 3, 4, 5)));
            var ownedCamera = _mirror.MirrorCamera;
            _mirror.ReleaseResources();
            Assert.That(_renderer.sharedMaterials, Is.EqualTo(new[] { _a, _b }));
            Assert.That(clones[0] == null && clones[1] == null && ownedCamera == null, Is.True);
            Assert.That(_mirror.IsInitialized, Is.False);
            _mirror.ReleaseResources();
        }
        [Test]
        public void CleanupDoesNotOverwriteMaterialSlotReplacedByAnotherOwner()
        {
            _mirror.Initialize(_camera);
            var current = _renderer.sharedMaterials;
            current[0] = _b;
            _renderer.sharedMaterials = current;
            _mirror.ReleaseResources();
            Assert.That(_renderer.sharedMaterials, Is.EqualTo(new[] { _b, _b }));
        }
        [Test]
        public void MasksAreAuthoredNotIntersectedWithSourceOrMagicLayerExclusions()
        {
            JsonUtility.FromJsonOverwrite("{\"_renderLayers\":{\"m_Bits\":16}}", _mirror);
            _camera.cullingMask = 1;
            _mirror.Initialize(_camera);
            Assert.That(_mirror.CullingMask, Is.EqualTo(16));
            _mirror.AddCullingMask(2);
            Assert.That(_mirror.CullingMask, Is.EqualTo(18));
            _mirror.RemoveCullingMask(16);
            Assert.That(_mirror.CullingMask, Is.EqualTo(2));
            _mirror.ResetCullingMask();
            Assert.That(_mirror.CullingMask, Is.EqualTo(16));
        }
        [TestCase(1280, 720, 256, false, 256, 145)]
        [TestCase(720, 1280, 256, false, 81, 145)]
        [TestCase(1920, 1080, 500, true, 960, 541)]
        [TestCase(1919, 1079, 333, true, 639, 360)]
        public void NativeTextureSizeIsAspectAwareAndAddsOneHeightPixel(int width, int height, int size, bool scale, int wantW, int wantH)
        {
            var actual = MirrorReflection.CalculateTextureSize(new Vector2Int(width, height), size, scale, false, Vector2Int.zero, 1);
            Assert.That(actual, Is.EqualTo(new Vector2Int(wantW, wantH)));
        }
        [Test]
        public void BaseTargetScaleBelowMinimumResetsToOneRatherThanClampingToMinimum()
        {
            Assert.That(MirrorReflection.CalculateTextureSize(new Vector2Int(1280, 720), 256, false, true, new Vector2Int(800, 600), 0.001f),
                Is.EqualTo(new Vector2Int(800, 601)));
            Assert.That(MirrorReflection.CalculateTextureSize(new Vector2Int(1280, 720), 256, false, true, new Vector2Int(800, 600), 0.25f),
                Is.EqualTo(new Vector2Int(200, 151)));
            Assert.That(MirrorReflection.CalculateTextureSize(new Vector2Int(1280, 720), 256, false, false, Vector2Int.zero, 1, true),
                Is.EqualTo(new Vector2Int(1280, 721)));
        }
        [Test]
        public void DirectionUsesWorldTransformAxesAndPlaneTestIsStrict()
        {
            _owner.transform.rotation = Quaternion.Euler(23, 34, 45);
            Assert.That(MirrorReflection.GetPlaneNormal(_owner.transform, MirrorReflection.Direction.Up), Is.EqualTo(_owner.transform.up));
            Assert.That(MirrorReflection.GetPlaneNormal(_owner.transform, MirrorReflection.Direction.Forward), Is.EqualTo(_owner.transform.forward));
            Assert.That(MirrorReflection.GetPlaneNormal(_owner.transform, MirrorReflection.Direction.Right), Is.EqualTo(_owner.transform.right));
            Assert.That(MirrorReflection.IsPointAbovePlane(Vector3.up, Vector3.zero, Vector3.up), Is.True);
            Assert.That(MirrorReflection.IsPointAbovePlane(Vector3.zero, Vector3.zero, Vector3.up), Is.False);
            Assert.That(MirrorReflection.IsPointAbovePlane(Vector3.down, Vector3.zero, Vector3.up), Is.False);
        }
        [Test]
        public void ReflectionAndClipPlaneUseTheSameAuthoredOffset()
        {
            var matrix = MirrorReflection.CalculateReflectionMatrix(Vector3.up, new Vector3(0, 2, 0), 0.25f);
            Assert.That(matrix.MultiplyPoint(new Vector3(3, 4, 5)), Is.EqualTo(new Vector3(3, 0.5f, 5)));
            Assert.That(matrix.determinant, Is.EqualTo(-1).Within(0.00001));
            Assert.That(MirrorReflection.CameraSpacePlane(Matrix4x4.identity, new Vector3(0, 2, 0), Vector3.up, 0.25f),
                Is.EqualTo(new Vector4(0, 1, 0, -2.25f)));
        }
        [Test]
        public void ObliqueProjectionReplacesOnlyThirdRowWithZeroSignPreserved()
        {
            var source = Matrix4x4.Perspective(53, 1.3f, 0.1f, 200);
            var plane = new Vector4(0, 1, 1, -2);
            var q = source.inverse * new Vector4(0, 1, 1, 1);
            var expected = plane * (2 / Vector4.Dot(plane, q)) - source.GetRow(3);
            var result = MirrorReflection.CalculateObliqueMatrix(source, plane);
            Assert.That(result.GetRow(2), Is.EqualTo(expected));
            Assert.That(result.GetRow(0), Is.EqualTo(source.GetRow(0)));
            Assert.That(result.GetRow(1), Is.EqualTo(source.GetRow(1)));
            Assert.That(result.GetRow(3), Is.EqualTo(source.GetRow(3)));
            Assert.Throws<InvalidOperationException>(() => MirrorReflection.CalculateObliqueMatrix(Matrix4x4.identity, Vector4.zero));
        }
        [Test]
        public void BlurDownsampleIsAnExponentAndInvalidSizesFail()
        {
            Assert.That(MirrorReflectionRenderFeature.CalculateBlurSize(new Vector2Int(257, 145), 2), Is.EqualTo(new Vector2Int(64, 36)));
            Assert.Throws<ArgumentOutOfRangeException>(() => MirrorReflectionRenderFeature.CalculateBlurSize(Vector2Int.one, -1));
            Assert.Throws<InvalidOperationException>(() => MirrorReflectionRenderFeature.CalculateBlurSize(Vector2Int.one, 1));
        }
        [Test]
        public void LightModeValidationUsesTagsNotPassNamesOrForwardFallback()
        {
            Assert.That(MirrorReflectionRenderFeature.HasLightMode(_a, "UniversalForward"), Is.True);
            Assert.That(MirrorReflectionRenderFeature.HasLightMode(_a, "SimpleMirrorCaster"), Is.False);
            Assert.That(MirrorReflectionRenderFeature.HasLightMode(null, "SimpleMirrorCaster"), Is.False);
        }
        [Test]
        public void SupportedMaterialsWithoutRequestedTagAreValidEmptyNativeOutput()
        {
            _mirror.Initialize(_camera);
            var caster = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var feature = ScriptableObject.CreateInstance<MirrorReflectionRenderFeature>();
            try
            {
                caster.GetComponent<Renderer>().sharedMaterial = _a;
                var planes = GeometryUtility.CalculateFrustumPlanes(Matrix4x4.Ortho(-10, 10, -10, 10, -10, 10));
                feature.SetCasterRenderers(new[] { caster.GetComponent<Renderer>() });
                var method = typeof(MirrorReflectionRenderFeature).GetMethod("ValidateCasters", BindingFlags.Instance | BindingFlags.NonPublic);
                Assert.That(method.Invoke(feature, new object[] { _mirror, planes }), Is.False);
                _mirror.SetLightMirrorShader(false);
                Assert.That(method.Invoke(feature, new object[] { _mirror, planes }), Is.True);
                caster.GetComponent<Renderer>().sharedMaterial = null;
                var missing = Assert.Throws<TargetInvocationException>(() => method.Invoke(feature, new object[] { _mirror, planes }));
                Assert.That(missing.InnerException, Is.TypeOf<NotSupportedException>());
            }
            finally { feature.Dispose(); Object.DestroyImmediate(feature); Object.DestroyImmediate(caster); }
        }
        // Synthetic timeline values, evaluated against the actual material-backed component.
        // October proof: 0x5008260, 0x4F9D930, 0x4FB1C50, 0x4FB1DE0.
        static readonly int[] MirrorChannels = { 6, 7, 9, 10 };
        static Vector4 MirrorVector(float value) => new Vector4(value, 2 * value, -value, 3 * value);
        static TimelineKeyBackGroundData MirrorKey(int frame) => new TimelineKeyBackGroundData
        {
            _frame = frame,
            _params = Enumerable.Range(0, 17).Select(_ => new InterpolateParameter()).ToList(),
            MirrorClipPlaneOffset = new KeyFloat { _value = 1000 },
            MirrorReflectionRate = new KeyFloat { _value = 1000 },
            MirrorDistortionTileOffset = new KeyVector4 { _value = MirrorVector(1000) },
            MirrorDistortionPower = new KeyVector4 { _value = MirrorVector(1000) }
        };
        static void SetChannel(TimelineKeyBackGroundData key, int channel, float value,
            bool valid = true, int interpolation = 0)
        {
            switch (channel)
            {
                case 6: key.MirrorClipPlaneOffset = new KeyFloat { _isValid = valid, _value = value }; break;
                case 7: key.MirrorReflectionRate = new KeyFloat { _isValid = valid, _value = value }; break;
                case 9: key.MirrorDistortionTileOffset = new KeyVector4 { _isValid = valid, _value = MirrorVector(value) }; break;
                case 10: key.MirrorDistortionPower = new KeyVector4 { _isValid = valid, _value = MirrorVector(value) }; break;
                default: throw new ArgumentOutOfRangeException(nameof(channel));
            }
            key._params[channel]._interpolateType = interpolation;
        }
        static void SetMirrorChannel(MirrorReflection mirror, int channel, float value)
        {
            switch (channel)
            {
                case 6: mirror.MirrorClipPlaneOffset = value; break;
                case 7: mirror.MirrorReflectionRate = value; break;
                case 9: mirror.MirrorDistortionTileOffset = MirrorVector(value); break;
                case 10: mirror.MirrorDistortionPower = MirrorVector(value); break;
                default: throw new ArgumentOutOfRangeException(nameof(channel));
            }
        }
        static void AssertChannel(MirrorReflection mirror, int channel, float value)
        {
            switch (channel)
            {
                case 6: Assert.That(mirror.MirrorClipPlaneOffset, Is.EqualTo(value).Within(0.00001f)); break;
                case 7: Assert.That(mirror.MirrorReflectionRate, Is.EqualTo(value).Within(0.00001f)); break;
                case 9: Assert.That(Vector4.Distance(mirror.MirrorDistortionTileOffset, MirrorVector(value)), Is.LessThan(0.0001f)); break;
                case 10: Assert.That(Vector4.Distance(mirror.MirrorDistortionPower, MirrorVector(value)), Is.LessThan(0.0001f)); break;
                default: throw new ArgumentOutOfRangeException(nameof(channel));
            }
        }

        [TestCase(6)] [TestCase(7)] [TestCase(9)] [TestCase(10)]
        public void MirrorTrackFindsSparseValidEndpointsInsteadOfAdjacentGlobalKeys(int channel)
        {
            var begin = MirrorKey(0); SetChannel(begin, channel, 2);
            var invalidCurrent = MirrorKey(10); SetChannel(invalidCurrent, channel, 1000, false, 1);
            var invalidFollowing = MirrorKey(20); SetChannel(invalidFollowing, channel, -1000, false, 0);
            var end = MirrorKey(30); SetChannel(end, channel, 14, true, 1);
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { begin, invalidCurrent, invalidFollowing, end }, 0.5f);
            AssertChannel(_mirror, channel, 8);
            Assert.That(invalidCurrent._params[channel]._interpolateType, Is.EqualTo(1));
            Assert.That(invalidFollowing._params[channel]._interpolateType, Is.Zero);
        }

        [TestCase(6, 0)] [TestCase(7, 0)] [TestCase(9, 0)] [TestCase(10, 0)]
        [TestCase(6, 1)] [TestCase(7, 1)] [TestCase(9, 1)] [TestCase(10, 1)]
        [TestCase(6, 2)] [TestCase(7, 2)] [TestCase(9, 2)] [TestCase(10, 2)]
        [TestCase(6, 3)] [TestCase(7, 3)] [TestCase(9, 3)] [TestCase(10, 3)]
        public void MirrorTrackFirstValidDestinationIsANoneOrMissingParameterBarrier(int channel, int missing)
        {
            _b.SetVector("_DistMap_ST", MirrorVector(5));
            _b.SetVector("_DistPower", MirrorVector(5));
            var track = new GachaMirrorTrack(_owner, _camera);
            var begin = MirrorKey(0); SetChannel(begin, channel, 2);
            var current = MirrorKey(10);
            var barrier = MirrorKey(20); SetChannel(barrier, channel, 8);
            var later = MirrorKey(30); SetChannel(later, channel, 14, true, 1);
            if (missing == 1) barrier._params = null;
            if (missing == 2) barrier._params = barrier._params.Take(channel).ToList();
            if (missing == 3) barrier._params[channel] = null;
            SetMirrorChannel(_mirror, channel, 77);
            var keys = new[] { begin, current, barrier, later };
            track.Evaluate(keys, 0.5f);
            AssertChannel(_mirror, channel, channel < 9 ? 77 : 5);
            // A current valid zero remains a command even when there is no pair.
            SetChannel(current, channel, 0);
            track.Evaluate(keys, 0.5f);
            AssertChannel(_mirror, channel, 0);
        }

        [TestCase(6, false)] [TestCase(7, false)] [TestCase(9, false)] [TestCase(10, false)]
        [TestCase(6, true)] [TestCase(7, true)] [TestCase(9, true)] [TestCase(10, true)]
        public void MirrorTrackRequiresAValidBeginRatherThanAnInvalidPayloadOrDefault(int channel, bool missingField)
        {
            _b.SetVector("_DistMap_ST", MirrorVector(5));
            _b.SetVector("_DistPower", MirrorVector(5));
            var track = new GachaMirrorTrack(_owner, _camera);
            var current = MirrorKey(0);
            if (missingField)
            {
                current.MirrorClipPlaneOffset = null;
                current.MirrorReflectionRate = null;
                current.MirrorDistortionTileOffset = null;
                current.MirrorDistortionPower = null;
            }
            var end = MirrorKey(30); SetChannel(end, channel, 14, true, 1);
            SetMirrorChannel(_mirror, channel, 77);
            track.Evaluate(new[] { current, end }, 0.5f);
            AssertChannel(_mirror, channel, channel < 9 ? 77 : 5);
        }

        [TestCase(6)] [TestCase(7)] [TestCase(9)] [TestCase(10)]
        public void MirrorTrackBackwardSearchIncludesCurrentAndIgnoresItsParameters(int channel)
        {
            var older = MirrorKey(0); SetChannel(older, channel, 100);
            var current = MirrorKey(10); SetChannel(current, channel, 2);
            current._params = null;
            var end = MirrorKey(30); SetChannel(end, channel, 14, true, 1);
            var later = MirrorKey(60); SetChannel(later, channel, 1000, true, 1);
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { older, current, end, later }, 20f / 30f);
            AssertChannel(_mirror, channel, 8);
        }

        [TestCase(6)] [TestCase(7)] [TestCase(9)] [TestCase(10)]
        public void MirrorTrackEarlierDuplicateCanSupplySparseBeginButFlagsUseLastGlobalKey(int channel)
        {
            var older = MirrorKey(0); SetChannel(older, channel, 100);
            var duplicate = MirrorKey(10); SetChannel(duplicate, channel, 2);
            var current = MirrorKey(10);
            current.IsEnableMirrorBlur = false;
            current.MirrorBlurDownSample = 3;
            current.IsToonMirror = false;
            current.IsEnableMirrorMsaa = true;
            var end = MirrorKey(30); SetChannel(end, channel, 14, true, 1);
            var track = new GachaMirrorTrack(_owner, _camera);
            var keys = new[] { older, duplicate, current, end };
            track.Evaluate(keys, 20f / 30f);
            AssertChannel(_mirror, channel, 8);
            Assert.That(_mirror.IsEnableBlur || _mirror.IsSimpleMirror, Is.False);
            Assert.That(_mirror.BlurDownSample, Is.EqualTo(3));
            Assert.That(_mirror.IsEnableMsaa, Is.True);
            track.Evaluate(keys, 1);
            AssertChannel(_mirror, channel, 14);
            Assert.That(_mirror.IsEnableBlur && _mirror.IsSimpleMirror, Is.True);
            Assert.That(_mirror.BlurDownSample, Is.Zero);
            Assert.That(_mirror.IsEnableMsaa, Is.False);
        }

        [Test]
        public void MirrorTrackEachChannelChoosesItsOwnSparseSpan()
        {
            var keys = new[] { MirrorKey(0), MirrorKey(10), MirrorKey(20), MirrorKey(30), MirrorKey(60) };
            SetChannel(keys[0], 6, 0); SetChannel(keys[3], 6, 12, true, 1);
            SetChannel(keys[1], 7, 2); SetChannel(keys[3], 7, 14, true, 1);
            SetChannel(keys[0], 9, 0); SetChannel(keys[4], 9, 48, true, 1);
            SetChannel(keys[1], 10, 8); SetChannel(keys[2], 10, 18, true, 1);
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(keys, 0.5f);
            AssertChannel(_mirror, 6, 6);
            AssertChannel(_mirror, 7, 5);
            AssertChannel(_mirror, 9, 12);
            AssertChannel(_mirror, 10, 13);
        }

        [TestCase(1, false, false, 9)] [TestCase(1, true, false, 6)]
        [TestCase(1, false, true, 9)] [TestCase(1, true, true, 6)]
        [TestCase(2, false, false, 9)] [TestCase(2, true, false, 9)]
        [TestCase(2, false, true, 6)] [TestCase(2, true, true, 6)]
        public void MirrorTrackNativeClocksUseDestinationParamZeroForLinearAndChannelForCurve(
            int interpolation, bool zeroUsesTime, bool channelUsesTime, float expected)
        {
            // Native curTime is zero: -30..30 => .5, not the requested frame15's .75.
            var begin = MirrorKey(-30);
            var end = MirrorKey(30);
            foreach (int channel in MirrorChannels)
            {
                SetChannel(begin, channel, 0, true, 3);
                SetChannel(end, channel, 12, true, interpolation);
                begin._params[channel]._isUseTimeUpdate = !channelUsesTime;
                end._params[channel]._isUseTimeUpdate = channelUsesTime;
                end._params[channel]._curve = AnimationCurve.Linear(0, 0, 1, 1);
            }
            begin._params[0]._isUseTimeUpdate = !zeroUsesTime;
            end._params[0]._isUseTimeUpdate = zeroUsesTime;
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { begin, end }, 0.5f);
            foreach (int channel in MirrorChannels) AssertChannel(_mirror, channel, expected);
        }

        [TestCase(1)] [TestCase(2)]
        public void MirrorTrackNativeTimeInputStaysZeroAndClampsBeforePositiveBegin(int interpolation)
        {
            var begin = MirrorKey(10); SetChannel(begin, 7, 2);
            var end = MirrorKey(30); SetChannel(end, 7, 10, true, interpolation);
            end._params[0]._isUseTimeUpdate = end._params[7]._isUseTimeUpdate = true;
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { begin, end }, 20f / 30f);
            AssertChannel(_mirror, 7, 2);
        }

        [TestCase(1)] [TestCase(2)]
        public void MirrorTrackFrameModeUsesRoundedFrameNotElapsedSeconds(int interpolation)
        {
            var begin = MirrorKey(0); SetChannel(begin, 7, 0);
            var end = MirrorKey(30); SetChannel(end, 7, 30, true, interpolation);
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { begin, end }, 10.4f / 30f);
            AssertChannel(_mirror, 7, 10);
        }

        [TestCase(6, false)] [TestCase(7, false)] [TestCase(9, false)] [TestCase(10, false)]
        [TestCase(6, true)] [TestCase(7, true)] [TestCase(9, true)] [TestCase(10, true)]
        public void MirrorTrackDestinationCurveMayOvershootAndNullCurveKeepsFactor(int channel, bool nullCurve)
        {
            var begin = MirrorKey(0); SetChannel(begin, channel, 2, true, 2);
            begin._params[channel]._curve = AnimationCurve.Constant(0, 1, -10);
            var end = MirrorKey(30); SetChannel(end, channel, 10, true, 2);
            end._params[channel]._curve = nullCurve ? null : AnimationCurve.Linear(0, 0, 1, 3);
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { begin, end }, 0.5f);
            AssertChannel(_mirror, channel, nullCurve ? 6 : 14);
        }

        [TestCase(6)] [TestCase(7)] [TestCase(9)] [TestCase(10)]
        public void MirrorTrackEasingFailsExplicitlyButIsNotReadPastAValidNoneBarrier(int channel)
        {
            var begin = MirrorKey(0); SetChannel(begin, channel, 2);
            var end = MirrorKey(30); SetChannel(end, channel, 10, true, 3);
            end._params[channel]._easingType = 42;
            var track = new GachaMirrorTrack(_owner, _camera);
            var error = Assert.Throws<NotSupportedException>(() => track.Evaluate(new[] { begin, end }, 0.5f));
            StringAssert.Contains("42", error.Message);
            var barrier = MirrorKey(20); SetChannel(barrier, channel, 8);
            Assert.DoesNotThrow(() => track.Evaluate(new[] { begin, barrier, end }, 0.5f));
            AssertChannel(_mirror, channel, 2);
        }

        [TestCase(-1)] [TestCase(4)]
        public void MirrorTrackUnknownInterpolationUsesNativeZeroFactor(int interpolation)
        {
            var begin = MirrorKey(0); SetChannel(begin, 7, 2);
            var end = MirrorKey(30); SetChannel(end, 7, 10, true, interpolation);
            var track = new GachaMirrorTrack(_owner, _camera);
            track.Evaluate(new[] { begin, end }, 0.5f);
            AssertChannel(_mirror, 7, 2);
        }

        [Test]
        public void MirrorTrackMissingLinearClockParameterIsAnExplicitMalformedDataError()
        {
            var begin = MirrorKey(0); SetChannel(begin, 7, 2);
            var end = MirrorKey(30); SetChannel(end, 7, 10, true, 1);
            end._params[0] = null;
            var track = new GachaMirrorTrack(_owner, _camera);
            var error = Assert.Throws<InvalidOperationException>(() => track.Evaluate(new[] { begin, end }, 0.5f));
            StringAssert.Contains("parameter 0", error.Message);
        }

        [Test]
        public void MirrorTrackBeforeFirstNullAndEmptyKeysDoNotUploadOrChangeOptions()
        {
            var track = new GachaMirrorTrack(_owner, _camera);
            foreach (int channel in MirrorChannels) SetMirrorChannel(_mirror, channel, channel);
            _mirror.SetEnableBlur(false); _mirror.SetLightMirrorShader(false);
            _mirror.SetEnableMsaa(true); _mirror.SetBlurDownSample(4);
            var future = MirrorKey(30);
            foreach (int channel in MirrorChannels) SetChannel(future, channel, 100, true, 1);
            track.Evaluate(new[] { future }, 0);
            track.Evaluate(null, 0);
            track.Evaluate(Array.Empty<TimelineKeyBackGroundData>(), 0);
            foreach (int channel in MirrorChannels) AssertChannel(_mirror, channel, channel);
            Assert.That(_mirror.IsEnableBlur || _mirror.IsSimpleMirror, Is.False);
            Assert.That(_mirror.IsEnableMsaa, Is.True);
            Assert.That(_mirror.BlurDownSample, Is.EqualTo(4));
        }

        [TestCase(6)] [TestCase(7)]
        public void MirrorTrackInvalidScalarHoldsActualUploadAndDoesNotFabricateSeekHistory(int channel)
        {
            SetMirrorChannel(_mirror, channel, 3);
            var track = new GachaMirrorTrack(_owner, _camera);
            var begin = MirrorKey(0); SetChannel(begin, channel, 0);
            var end = MirrorKey(30); SetChannel(end, channel, 12, true, 1);
            var gap = MirrorKey(40);
            var keys = new[] { begin, end, gap };
            track.Evaluate(keys, 0.5f);
            AssertChannel(_mirror, channel, 6);
            track.Evaluate(keys, 1.5f); // Never sampled frame30; no synthetic frame29/30 upload.
            AssertChannel(_mirror, channel, 6);
            track.Reset(); track.Reset();
            track.Evaluate(keys, 1.5f); // Destination-only seek has no preceding actual upload.
            AssertChannel(_mirror, channel, 3);
            track.Evaluate(keys, 1);
            track.Evaluate(keys, 1.5f);
            AssertChannel(_mirror, channel, 12);
            track.Evaluate(keys, 0.5f); // A backward seek within a pair is directly evaluable.
            AssertChannel(_mirror, channel, 6);
        }

        [Test]
        public void MirrorTrackFirstDefaultsAreSharedButResetRestoresEachCapturedBaselineWithoutRecapture()
        {
            _a.SetVector("_DistMap_ST", MirrorVector(41));
            _a.SetVector("_DistPower", MirrorVector(43));
            _b.SetVector("_DistMap_ST", MirrorVector(21));
            _b.SetVector("_DistPower", MirrorVector(23));
            _mirror.MirrorClipPlaneOffset = 0.4f; _mirror.MirrorReflectionRate = 0.3f;
            _mirror.SetEnableBlur(false); _mirror.SetLightMirrorShader(false);
            _mirror.SetEnableMsaa(true); _mirror.SetBlurDownSample(2);
            var child = GameObject.CreatePrimitive(PrimitiveType.Quad);
            child.transform.SetParent(_owner.transform, false);
            child.GetComponent<MeshRenderer>().sharedMaterial = _a;
            var second = child.AddComponent<MirrorReflection>();
            second.MirrorClipPlaneOffset = 0.8f; second.MirrorReflectionRate = 0.7f;
            var track = new GachaMirrorTrack(_owner, _camera);
            var firstCamera = _mirror.MirrorCamera;
            var secondCamera = second.MirrorCamera;
            var firstMaterials = _renderer.sharedMaterials;
            var secondMaterials = child.GetComponent<Renderer>().sharedMaterials;
            var valid = MirrorKey(30);
            foreach (int channel in MirrorChannels) SetChannel(valid, channel, 8);
            var invalid = MirrorKey(60);
            var keys = new[] { valid, invalid };
            track.Evaluate(keys, 1);
            // Mutated owned material values must not become either captured default or reset baseline.
            firstMaterials[1].SetVector("_DistMap_ST", MirrorVector(99));
            firstMaterials[1].SetVector("_DistPower", MirrorVector(99));
            track.Evaluate(keys, 2);
            foreach (var mirror in new[] { _mirror, second })
            {
                AssertChannel(mirror, 6, 8); AssertChannel(mirror, 7, 8);
                AssertChannel(mirror, 9, 21); AssertChannel(mirror, 10, 23);
            }
            track.Reset(); track.Reset();
            track.Evaluate(keys, 0); // Before first key must leave the restored per-mirror baseline.
            AssertChannel(_mirror, 6, 0.4f); AssertChannel(_mirror, 7, 0.3f);
            AssertChannel(_mirror, 9, 21); AssertChannel(_mirror, 10, 23);
            AssertChannel(second, 6, 0.8f); AssertChannel(second, 7, 0.7f);
            AssertChannel(second, 9, 41); AssertChannel(second, 10, 43);
            Assert.That(_mirror.IsEnableBlur || _mirror.IsSimpleMirror, Is.False);
            Assert.That(_mirror.IsEnableMsaa, Is.True); Assert.That(_mirror.BlurDownSample, Is.EqualTo(2));
            Assert.That(second.IsEnableBlur && second.IsSimpleMirror, Is.True);
            Assert.That(second.IsEnableMsaa, Is.False); Assert.That(second.BlurDownSample, Is.Zero);
            Assert.That(_mirror.MirrorCamera, Is.SameAs(firstCamera));
            Assert.That(second.MirrorCamera, Is.SameAs(secondCamera));
            Assert.That(_renderer.sharedMaterials, Is.EqualTo(firstMaterials));
            Assert.That(child.GetComponent<Renderer>().sharedMaterials, Is.EqualTo(secondMaterials));
            Assert.That(_b.GetVector("_DistMap_ST"), Is.EqualTo(MirrorVector(21)));
            Assert.That(_a.GetVector("_DistPower"), Is.EqualTo(MirrorVector(43)));
        }

        [Test]
        public void MirrorTrackWithNoMirrorsIsAnInertOwner()
        {
            var track = new GachaMirrorTrack(_cameraObject, _camera);
            Assert.DoesNotThrow(() => track.Evaluate(null, 0));
            Assert.DoesNotThrow(track.Reset);
        }

        [Test]
        public void MissingCasterInventoryIsDifferentFromExplicitEmptyNativeScene()
        {
            _mirror.Initialize(_camera);
            var feature = ScriptableObject.CreateInstance<MirrorReflectionRenderFeature>();
            try
            {
                var method = typeof(MirrorReflectionRenderFeature).GetMethod("ValidateCasters", BindingFlags.Instance | BindingFlags.NonPublic);
                var missing = Assert.Throws<TargetInvocationException>(() => method.Invoke(feature, new object[] { _mirror, new Plane[6] }));
                Assert.That(missing.InnerException, Is.TypeOf<InvalidOperationException>());
                feature.SetCasterRenderers(Array.Empty<Renderer>());
                Assert.That(method.Invoke(feature, new object[] { _mirror, new Plane[6] }), Is.False);
                Assert.Throws<ArgumentException>(() => feature.SetBlurShader(_a.shader));
            }
            finally { feature.Dispose(); Object.DestroyImmediate(feature); }
        }
    }
}
