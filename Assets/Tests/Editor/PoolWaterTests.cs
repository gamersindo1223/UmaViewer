using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace UmaViewer.Fidelity.Tests
{
    // Native contract regressions + synthetic GPU action. None is an official-frame
    // fidelity claim. Main owns execution and the native-prefab capture comparison.
    public sealed class PoolWaterTests
    {
        readonly List<Object> objects = new List<Object>();
        readonly List<PoolWaterRenderFeature> features = new List<PoolWaterRenderFeature>();
        GameObject root, receiverObject, cameraObject;
        MeshRenderer receiver;
        Material original;
        PoolWater water;
        Camera camera;

        T Keep<T>(T value) where T : Object { objects.Add(value); return value; }
        GameObject New(string name, Transform parent = null)
        {
            var go = Keep(new GameObject(name));
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }
        Material Material(string name)
        {
            var shader = Shader.Find("Hidden/UmaViewer/Tests/PoolWater");
            Assert.That(shader, Is.Not.Null, "The test-only shader must have imported.");
            return Keep(new Material(shader) { name = name });
        }
        [SetUp]
        public void Setup()
        {
            root = New("PoolWater fixture");
            receiverObject = Keep(GameObject.CreatePrimitive(PrimitiveType.Plane));
            receiverObject.transform.SetParent(root.transform, false);
            receiverObject.name = "Water receiver";
            receiverObject.layer = LayerMask.NameToLayer("Water");
            receiver = receiverObject.GetComponent<MeshRenderer>();
            original = Material("Authored receiver");
            receiver.sharedMaterial = original;
            water = receiverObject.AddComponent<PoolWater>();
            cameraObject = New("Explicit pool camera");
            camera = cameraObject.AddComponent<Camera>();
            camera.enabled = false;
            camera.transform.position = new Vector3(0, 2, -4);
            camera.transform.LookAt(Vector3.zero);
            camera.cullingMask = -1;
            camera.clearFlags = CameraClearFlags.SolidColor;
        }
        [TearDown]
        public void Cleanup()
        {
            foreach (var feature in features) if (feature != null) feature.Uninstall();
            features.Clear();
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i] is RenderTexture texture && texture != null) texture.Release();
                if (objects[i] != null) Object.DestroyImmediate(objects[i]);
            }
            objects.Clear();
        }
        [Test]
        public void AllNativeSerializedFieldsAndConstructorDefaultsAreRetained()
        {
            var fields = typeof(PoolWater).GetFields(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Select(f => f.Name).ToArray();
            Assert.That(fields, Is.EquivalentTo(new[] { "disablePixelLights", "textureSize", "renderTextureFilterMode",
                "renderTextureantiAliasing", "renderTextureAnisoLevel", "clipPlaneOffset", "reflectLayers", "refractLayers",
                "waterPlaneOffsetY", "outsideWaterRefractBias", "insideWaterRefractBias", "outsideBumpSpecular", "insideBumpSpecular",
                "_ClearColor", "_outsideFarColor", "_insideFarColor", "waveSpeed", "waveScale", "distanceFadeByNear",
                "distanceFadeByFar", "distanceFadeByAlpha" }));
            Assert.That(water.disablePixelLights, Is.True);
            Assert.That(water.textureSize, Is.EqualTo(256));
            Assert.That(water.renderTextureFilterMode, Is.EqualTo(FilterMode.Bilinear));
            Assert.That(water.renderTextureantiAliasing, Is.EqualTo(8));
            Assert.That(water.renderTextureAnisoLevel, Is.EqualTo(16));
            Assert.That(water.clipPlaneOffset, Is.EqualTo(0.07f));
            Assert.That(water.waterPlaneOffsetY, Is.EqualTo(-0.3f));
            Assert.That(water.waveScale, Is.EqualTo(0.02f));
            Assert.That(water.waveSpeed, Is.EqualTo(new Vector4(-7.46f, 4.06f, 3.24f, 3.72f)));
            Assert.That(water.reflectLayers.value, Is.EqualTo(-1));
            Assert.That(water.refractLayers.value, Is.EqualTo(-1));
            Assert.That(water.outsideBumpSpecular, Is.EqualTo(1));
            Assert.That(water.insideBumpSpecular, Is.EqualTo(1));
            Assert.That(water.outsideWaterRefractBias, Is.Zero);
            Assert.That(water.insideWaterRefractBias, Is.Zero);
            Assert.That(water._ClearColor, Is.EqualTo(Color.clear));
            Assert.That(water._outsideFarColor, Is.EqualTo(Color.clear));
            Assert.That(water._insideFarColor, Is.EqualTo(Color.clear));
            Assert.That(water.distanceFadeByNear, Is.EqualTo(1));
            Assert.That(water.distanceFadeByFar, Is.EqualTo(40));
            Assert.That(water.distanceFadeByAlpha, Is.EqualTo(1));
            Assert.That(water.EnableRefractionCharLayer, Is.True);
            Assert.That(typeof(PoolWater).Assembly.GetName().Name, Is.EqualTo("umamusume"));
        }
        [Test]
        public void AuthoredSerializationOverridesDefaultsRatherThanBeingResetByInitialization()
        {
            JsonUtility.FromJsonOverwrite("{\"textureSize\":93,\"clipPlaneOffset\":0.13,\"waterPlaneOffsetY\":1.4,\"waveScale\":0.17,\"distanceFadeByNear\":2.7,\"distanceFadeByFar\":19,\"distanceFadeByAlpha\":0.6,\"renderTextureantiAliasing\":2,\"disablePixelLights\":false}", water);
            water.Initialize(camera);
            Assert.That(water.textureSize, Is.EqualTo(93));
            Assert.That(water.clipPlaneOffset, Is.EqualTo(.13f));
            Assert.That(water.waterPlaneOffsetY, Is.EqualTo(1.4f));
            Assert.That(water.waveScale, Is.EqualTo(.17f));
            Assert.That(water.distanceFadeByNear, Is.EqualTo(2.7f));
            Assert.That(water.distanceFadeByFar, Is.EqualTo(19));
            Assert.That(water.distanceFadeByAlpha, Is.EqualTo(.6f));
            Assert.That(water.GetAntiAlias(), Is.EqualTo(2));
            Assert.That(water.disablePixelLights, Is.False);
        }
        [Test]
        public void InitializationClonesOnlyFirstSlotPreservesSourceCameraAndIsIdempotent()
        {
            var second = Material("Unowned slot");
            receiver.sharedMaterials = new[] { original, second };
            Assert.Throws<ArgumentNullException>(() => water.Initialize(null));
            var view = camera.worldToCameraMatrix; var projection = camera.projectionMatrix;
            var position = camera.transform.position; var rotation = camera.transform.rotation;
            water.Initialize(camera);
            var clone = water.ReceiverMaterial;
            Assert.That(clone, Is.Not.SameAs(original));
            Assert.That(clone.name, Is.EqualTo(original.name));
            Assert.That(receiver.sharedMaterials[1], Is.SameAs(second));
            water.Initialize(camera);
            Assert.That(water.ReceiverMaterial, Is.SameAs(clone));
            Assert.That(root.GetComponentsInChildren<Camera>(true), Is.Empty);
            Assert.That(camera.worldToCameraMatrix, Is.EqualTo(view));
            Assert.That(camera.projectionMatrix, Is.EqualTo(projection));
            Assert.That(camera.transform.position, Is.EqualTo(position));
            Assert.That(camera.transform.rotation, Is.EqualTo(rotation));
            var other = New("Unrelated").AddComponent<Camera>(); other.enabled = false;
            Assert.Throws<InvalidOperationException>(() => water.Initialize(other));
            Assert.Throws<InvalidOperationException>(() => water.UpdateMaterial(other));
            water.ReleaseResources(); water.ReleaseResources();
            Assert.That(receiver.sharedMaterials, Is.EqualTo(new[] { original, second }));
            Assert.That(clone == null, Is.True);
        }
        [Test]
        public void MaterialSideAndFadeValuesUseNativeUniformsWithoutChangingBorrowedAsset()
        {
            water.outsideWaterRefractBias = .21f; water.insideWaterRefractBias = .73f;
            water.outsideBumpSpecular = .8f; water.insideBumpSpecular = 1.9f;
            water._outsideFarColor = Color.yellow; water._insideFarColor = Color.cyan;
            water.distanceFadeByNear = 3; water.distanceFadeByFar = 17; water.distanceFadeByAlpha = .4f;
            water.Initialize(camera);
            var material = water.ReceiverMaterial;
            Assert.That(water.IsUnderWater, Is.False);
            Assert.That(material.IsKeywordEnabled(PoolWater.InsideKeyword), Is.False);
            Assert.That(material.GetFloat("_ReflectionBias"), Is.EqualTo(.21f));
            Assert.That(material.GetFloat("_BumpSpecular"), Is.EqualTo(.8f));
            Assert.That(material.GetColor("_WaterFarColor"), Is.EqualTo(Color.yellow));
            camera.transform.position = new Vector3(0, -2, -4);
            water.UpdateMaterial(camera);
            Assert.That(water.IsUnderWater, Is.True);
            Assert.That(material.IsKeywordEnabled(PoolWater.InsideKeyword), Is.True);
            Assert.That(material.GetFloat("_ReflectionBias"), Is.EqualTo(.73f));
            Assert.That(material.GetFloat("_BumpSpecular"), Is.EqualTo(1.9f));
            Assert.That(material.GetColor("_WaterFarColor"), Is.EqualTo(Color.cyan));
            Assert.That(material.GetFloat("_DistanceAlphaFadeNear"), Is.EqualTo(3));
            Assert.That(material.GetFloat("_DistanceAlphaFadeFar"), Is.EqualTo(17));
            Assert.That(material.GetFloat("_DistanceAlphaFadeAlpha"), Is.EqualTo(.4f));
            Assert.That(original.GetFloat("_ReflectionBias"), Is.Zero);
            Assert.That(original.IsKeywordEnabled(PoolWater.InsideKeyword), Is.False);
        }
        [Test]
        public void WaveVectorsAreSpeedTimesScaleNotTimeIntegratedAndClockIsMaterialLocal()
        {
            water.waveScale = .25f; water.waveSpeed = new Vector4(2, -3, 5, -7);
            water.Initialize(camera);
            var wantedScale = new Vector4(.25f, .25f, .1f, .25f * .45f);
            var wantedOffset = new Vector4(.5f, -.75f, .5f, wantedScale.w * -7);
            var global = Shader.GetGlobalFloat("_AppTime");
            water.SetCurrentTime(17);
            Assert.That(water.ReceiverMaterial.GetFloat("_AppTime"), Is.EqualTo(17));
            Assert.That(water.ReceiverMaterial.GetVector("_WaveScale4"), Is.EqualTo(wantedScale));
            Assert.That(water.ReceiverMaterial.GetVector("_WaveOffset"), Is.EqualTo(wantedOffset));
            water.SetCurrentTime(.4f); water.UpdateMaterial(camera);
            Assert.That(water.ReceiverMaterial.GetFloat("_AppTime"), Is.EqualTo(.4f));
            Assert.That(water.ReceiverMaterial.GetVector("_WaveOffset"), Is.EqualTo(wantedOffset));
            Assert.That(original.GetFloat("_AppTime"), Is.Zero);
            Assert.That(Shader.GetGlobalFloat("_AppTime"), Is.EqualTo(global));
            Assert.Throws<ArgumentOutOfRangeException>(() => water.SetCurrentTime(float.NaN));
        }
        [Test]
        public void WaterPointOffsetIsWorldYAndUnderwaterComparisonIsStrictOnTiltedPlane()
        {
            var up = new Vector3(.6f, .8f, 0);
            PoolWater.CalculateWaterPlane(new Vector3(3, 4, 5), up, 2, new Vector3(3, 6, 5), out var point, out var normal, out var inside);
            Assert.That(point, Is.EqualTo(new Vector3(3, 6, 5)));
            Assert.That(inside, Is.False); Assert.That(normal, Is.EqualTo(up));
            PoolWater.CalculateWaterPlane(new Vector3(3, 4, 5), up, 2, point - up, out _, out normal, out inside);
            Assert.That(inside, Is.True); Assert.That(normal, Is.EqualTo(-up));
        }
        [Test]
        public void ReflectionIsUnderwaterOnlyAndBothPathsRequireTheNativeWaterCameraLayer()
        {
            water.Initialize(camera);
            var data = new RenderingData { cameraData = new UnityEngine.Rendering.Universal.CameraData { camera = camera } };
            Assert.That(water.IsEnableRenderReflection(ref data), Is.False);
            Assert.That(water.IsEnableRenderRefraction(ref data), Is.True);
            camera.transform.position = new Vector3(0, -2, -4); water.UpdateMaterial(camera);
            Assert.That(water.IsEnableRenderReflection(ref data), Is.True);
            camera.cullingMask &= ~PoolWater.ResolveWaterMask();
            Assert.That(water.IsEnableRenderReflection(ref data), Is.False);
            Assert.That(water.IsEnableRenderRefraction(ref data), Is.False);
            water.ReleaseResources();
            original.SetOverrideTag(PoolWater.WaterModeTag, "Reflective");
            water.Initialize(camera);
            Assert.That(water.EffectiveWaterMode, Is.EqualTo(PoolWater.WaterMode.Simple), "Native hardware support only recognizes Refractive.");
        }
        [Test]
        public void LayerMasksIntersectSourceAndAuthoredMasksWithoutGuessingMissingCharacterLayer()
        {
            Assert.That(PoolWater.CalculateCullingMask(0x7f, 0x3f, 0x10, true), Is.EqualTo(0x2f));
            Assert.That(PoolWater.CalculateCullingMask(0x7f, 0x3f, 0x10, false, 0x0c), Is.EqualTo(0x23));
            Assert.That(PoolWater.CalculateCullingMask(0x7f, 0x3f, 0x10, false, 0), Is.EqualTo(0x2f));
            Assert.Throws<InvalidOperationException>(() => PoolWater.CalculateCullingMask(-1, -1, 16, false));
        }
        [TestCase(1280, 720, 256, 144)]
        [TestCase(720, 1280, 256, 455)]
        [TestCase(1920, 1080, 333, 187)]
        public void TextureAspectTruncatesHeightWithoutMirrorsExtraPixel(int width, int height, int size, int expectedHeight)
            => Assert.That(PoolWater.CalculateTextureSize(new Vector2Int(width, height), size), Is.EqualTo(new Vector2Int(size, expectedHeight)));
        [Test]
        public void TextureLifetimeUsesPersistentDepthZeroAndNativeRebuildFields()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) Assert.Ignore("Needs render textures.");
            water.Initialize(camera); water.EnsureRenderTextures(new Vector2Int(1280, 720));
            var reflection = water.ReflectionTexture; var refraction = water.RefractionTexture;
            Assert.That(reflection.width, Is.EqualTo(256)); Assert.That(reflection.height, Is.EqualTo(144));
            Assert.That(reflection.depth, Is.Zero); Assert.That(reflection.antiAliasing, Is.EqualTo(1));
            Assert.That(reflection.useMipMap || reflection.autoGenerateMips, Is.False);
            water.renderTextureantiAliasing = 2;
            water.EnsureRenderTextures(new Vector2Int(720, 1280));
            Assert.That(water.ReflectionTexture, Is.SameAs(reflection), "Native rebuild does not compare screen aspect or AA.");
            water.textureSize = 128; water.EnsureRenderTextures(new Vector2Int(1280, 720));
            Assert.That(reflection == null && refraction == null, Is.True);
            Assert.That(water.ReflectionTexture.height, Is.EqualTo(72));
            var clone = water.ReceiverMaterial;
            water.enabled = false;
            Assert.That(water.ReflectionTexture == null && water.RefractionTexture == null, Is.True);
            Assert.That(water.ReceiverMaterial, Is.SameAs(clone), "Disable retains material ownership until release/destroy.");
            water.ReleaseResources(); Assert.That(receiver.sharedMaterial, Is.SameAs(original));
        }
        [Test]
        public void RenderPolicyUsesNativeTagGroupsSortsClearFlagsAndHardwareMsaa()
        {
            Assert.That(PoolWaterRenderPass.DefaultLightModes, Is.EqualTo(new[] { "SRPDefaultUnlit" }));
            Assert.That(PoolWaterRenderPass.ForwardLightModes, Is.EqualTo(new[] { "PreUniversalForward", "UniversalForward", "AfterUniversalForward", "UniversalForwardOnly", "Outline" }));
            Assert.That(new PoolWaterRenderPass(null).renderPassEvent, Is.EqualTo(RenderPassEvent.BeforeRenderingShadows));
            Assert.That(PoolWaterRenderPass.GetSorting(false, true), Is.EqualTo(SortingCriteria.CommonOpaque));
            Assert.That(PoolWaterRenderPass.GetSorting(true, true), Is.EqualTo(SortingCriteria.CommonTransparent));
            Assert.That(PoolWaterRenderPass.GetClearColor(CameraClearFlags.Depth), Is.True);
            Assert.That(PoolWaterRenderPass.GetClearColor(CameraClearFlags.Skybox), Is.True);
            Assert.That(PoolWaterRenderPass.GetClearColor(CameraClearFlags.Nothing), Is.False);
            Assert.That(PoolWaterRenderPass.NeedsExplicitResolve(8, false, 1), Is.True);
            Assert.That(PoolWaterRenderPass.NeedsExplicitResolve(8, true, 1), Is.False);
            Assert.That(PoolWaterRenderPass.NeedsExplicitResolve(8, false, 0), Is.False);
            Assert.That(PoolWaterRenderPass.NeedsExplicitResolve(1, false, 1), Is.False);
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var output = new RenderTextureDescriptor(32, 24, RenderTextureFormat.ARGB32, 0);
            var draw = PoolWaterRenderPass.CreateDrawingDescriptor(output, 8);
            var requested = output; requested.depthBufferBits = 32; requested.msaaSamples = 8;
            requested.memoryless = RenderTextureMemoryless.None;
            Assert.That(draw.msaaSamples, Is.EqualTo(SystemInfo.GetRenderTextureSupportedMSAASampleCount(requested)));
            Assert.That(draw.depthBufferBits, Is.EqualTo(requested.depthBufferBits));
            Assert.That(draw.memoryless, Is.EqualTo(RenderTextureMemoryless.None));
            Assert.That(output.depthBufferBits, Is.Zero);
        }
        [TestCase(false)] [TestCase(true)]
        public void MatrixPreparationUsesSourceObliqueProjectionAndDoesNotChangeSourceCamera(bool reflected)
        {
            camera.aspect = 1.7f; camera.fieldOfView = 53;
            var beforeView = camera.worldToCameraMatrix; var beforeProjection = camera.projectionMatrix;
            var beforeCull = camera.cullingMatrix;
            var point = new Vector3(0, -.3f, 0); var normal = reflected ? Vector3.down : Vector3.up;
            PoolWater.CalculateCameraMatrices(camera, point, normal, .07f, reflected, out var view, out var projection);
            var expectedView = reflected ? beforeView * PoolWater.CalculateReflectionMatrix(normal, point, .07f) : beforeView;
            Assert.That(view, Is.EqualTo(expectedView));
            var expectedProjection = camera.CalculateObliqueMatrix(PoolWater.CameraSpacePlane(expectedView, point, normal, .07f, reflected ? 1 : -1));
            if (reflected)
            {
                float cot = 1f / Mathf.Tan(53f * Mathf.PI / 180f * .5f);
                expectedProjection[0] = cot / camera.aspect; expectedProjection[5] = cot;
            }
            Assert.That(projection, Is.EqualTo(expectedProjection));
            Assert.That(camera.worldToCameraMatrix, Is.EqualTo(beforeView));
            Assert.That(camera.projectionMatrix, Is.EqualTo(beforeProjection));
            Assert.That(camera.cullingMatrix, Is.EqualTo(beforeCull));
            Assert.That(PoolWater.CameraSpacePlane(Matrix4x4.identity, new Vector3(0, 2, 0), Vector3.up, .25f, -1),
                Is.EqualTo(new Vector4(0, -1, 0, 2.25f)));
            Assert.That(PoolWater.CalculateReflectionMatrix(Vector3.up, new Vector3(0, 2, 0), .25f).MultiplyPoint(new Vector3(3, 4, 5)),
                Is.EqualTo(new Vector3(3, .5f, 5)));
        }
        [Test]
        public void WaterAndSeaComponentShareOneCloneUntilLastOwnerReleasesAndChooseAuthoredSide()
        {
            var locator = New(BgBeachSeaCompMat.LocatorName, root.transform);
            var far = Material("Far sea"); var near = Material("Near sea");
            far.SetColor("_TestColor", Color.yellow); near.SetColor("_TestColor", Color.blue);
            var sea = receiverObject.AddComponent<BgBeachSeaCompMat>();
            typeof(BgBeachSeaCompMat).GetField("_matFarSea", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(sea, far);
            typeof(BgBeachSeaCompMat).GetField("_matNearSea", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(sea, near);
            camera.transform.position = new Vector3(2, 2, -4);
            water.Initialize(camera);
            var clone = water.ReceiverMaterial;
            Assert.That(sea.Material, Is.SameAs(clone));
            Assert.That(sea.SelectedMaterial, Is.EqualTo(BgBeachSeaCompMat.SeaMaterial.Near));
            Assert.That(water.EnableRefractionCharLayer, Is.True);
            Assert.That(clone.GetColor("_TestColor"), Is.EqualTo(Color.blue));
            camera.transform.position = new Vector3(-2, 2, -4); water.UpdateMaterial(camera);
            Assert.That(sea.SelectedMaterial, Is.EqualTo(BgBeachSeaCompMat.SeaMaterial.Far));
            Assert.That(water.EnableRefractionCharLayer, Is.False);
            Assert.That(clone.GetColor("_TestColor"), Is.EqualTo(Color.yellow));
            Assert.That(BgBeachSeaCompMat.SelectMaterial(locator.transform.position, locator.transform.position, locator.transform.right),
                Is.EqualTo(BgBeachSeaCompMat.SeaMaterial.Far));
            Assert.That(sea.BoundWaterCount, Is.EqualTo(1));
            sea.ReleaseResources(); // A retained binding prevents premature release.
            Assert.That(sea.Material, Is.SameAs(clone));
            water.ReleaseResources(); water.ReleaseResources();
            Assert.That(sea.BoundWaterCount, Is.Zero);
            sea.ReleaseResources();
            Assert.That(clone == null, Is.True); Assert.That(receiver.sharedMaterial, Is.SameAs(original));
        }
        [Test]
        public void RemovingOneOfTwoWatersRetainsSharedCompanionAndColdRebindRestoresOutside()
        {
            var secondObject = New("Second water", root.transform);
            secondObject.AddComponent<MeshRenderer>().sharedMaterial = Material("Second receiver");
            var second = secondObject.AddComponent<PoolWater>();
            var backgroundObject = New("Shared background", root.transform);
            var renderer = backgroundObject.AddComponent<MeshRenderer>();
            var borrowed = Material("Borrowed background"); renderer.sharedMaterial = borrowed;
            var background = backgroundObject.AddComponent<PoolBgBase>();
            background.outsideWaterMaterial = Material("Outside template");
            background.insideWaterMaterial = Material("Inside template");
            camera.transform.position = new Vector3(0, -2, -4);
            // In-memory feature binding exercises SetWaters without requiring a live
            // render pipeline or changing its settings. Rendering is covered separately.
            var feature = Keep(ScriptableObject.CreateInstance<PoolWaterRenderFeature>());
            typeof(PoolWaterRenderFeature).GetField("source", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(feature, camera);
            features.Add(feature);
            feature.SetWaters(new[] { water, second });
            var shared = background.Material;
            var retained = second.ReceiverMaterial;
            Assert.That(background.BoundWaterCount, Is.EqualTo(2));
            Assert.That(background.IsUnderWater, Is.True);
            Assert.That(shared.name, Is.EqualTo("Inside template"));
            feature.SetWaters(new[] { second });
            Assert.That(background.BoundWaterCount, Is.EqualTo(1));
            Assert.That(background.Material, Is.SameAs(shared));
            Assert.That(background.IsUnderWater, Is.True);
            Assert.That(second.ReceiverMaterial, Is.SameAs(retained));
            background.ReleaseResources();
            Assert.That(background.Material, Is.SameAs(shared), "An explicit release cannot invalidate a remaining binding.");
            second.UpdateMaterial(camera);
            Assert.That(background.Material.name, Is.EqualTo("Inside template"));
            feature.SetWaters(Array.Empty<PoolWater>());
            Assert.That(background.BoundWaterCount, Is.Zero);
            Assert.That(shared == null, Is.True);
            Assert.That(renderer.sharedMaterial, Is.SameAs(borrowed));
            camera.transform.position = new Vector3(0, 2, -4);
            feature.SetWaters(new[] { second }); // No Unity OnEnable is sent here.
            Assert.That(background.BoundWaterCount, Is.EqualTo(1));
            Assert.That(background.IsUnderWater, Is.False);
            Assert.That(background.Material.name, Is.EqualTo("Outside template"));
            Assert.That(borrowed.name, Is.EqualTo("Borrowed background"));
            feature.SetWaters(Array.Empty<PoolWater>());
            Assert.That(renderer.sharedMaterial, Is.SameAs(borrowed));
        }
        [Test]
        public void PoolBackgroundSwapsPropertiesButRetainsTextureReferencesNotTemplateScale()
        {
            var background = receiverObject.AddComponent<PoolBgBase>();
            var outside = Material("Outside"); var inside = Material("Inside");
            var texture = Keep(new Texture2D(1, 1));
            original.SetTexture("_MainTex", texture);
            // Component acquired before this change; use its OWNED material for native KeepTexture input.
            background.Initialize(); background.Material.SetTexture("_MainTex", texture);
            background.Material.SetTextureScale("_MainTex", new Vector2(2, 3));
            inside.SetTextureScale("_MainTex", new Vector2(7, 9)); inside.SetColor("_TestColor", Color.cyan);
            background.outsideWaterMaterial = outside; background.insideWaterMaterial = inside;
            background.SetUnderWater(true);
            Assert.That(background.Material.GetTexture("_MainTex"), Is.SameAs(texture));
            Assert.That(background.Material.GetTextureScale("_MainTex"), Is.EqualTo(new Vector2(7, 9)));
            Assert.That(background.Material.GetColor("_TestColor"), Is.EqualTo(Color.cyan));
            Assert.That(background.Material.name, Is.EqualTo("Inside"));
            background.SetUnderWater(false);
            Assert.That(background.Material.GetTexture("_MainTex"), Is.SameAs(texture));
            Assert.That(background.Material.name, Is.EqualTo("Outside"));
            background.ReleaseResources(); Assert.That(receiver.sharedMaterial, Is.SameAs(original));
        }
        [Test]
        public void ReleasePreservesMaterialReplacedByAnotherOwner()
        {
            water.Initialize(camera); var clone = water.ReceiverMaterial;
            var replacement = Material("Other owner"); receiver.sharedMaterial = replacement;
            water.ReleaseResources();
            Assert.That(receiver.sharedMaterial, Is.SameAs(replacement));
            Assert.That(clone == null, Is.True);
        }
        [TestCase(false)] [TestCase(true)]
        [Category("PoolWaterGpu")]
        public void CameraScopedPassDrawsRealRefractionPixelsAndRestoresGlobals(bool underwater)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
                Assert.Ignore("Needs active URP14 and a GPU; this test never replaces project pipeline settings.");
            var origin = new Vector3(15000, 15000, 15000); // Isolated synthetic fixture, not content positioning.
            root.transform.position = origin;
            receiverObject.transform.localScale = Vector3.one * .4f;
            water.textureSize = 64; water.renderTextureantiAliasing = 1; water.waterPlaneOffsetY = 0;
            water._ClearColor = Color.black;
            int casterLayer = LayerMask.NameToLayer("Default");
            foreach (float y in new[] { -.8f, .8f })
            {
                var cube = Keep(GameObject.CreatePrimitive(PrimitiveType.Cube));
                cube.transform.SetParent(root.transform, false); cube.transform.localPosition = new Vector3(0, y, 0);
                cube.transform.localScale = Vector3.one * .8f; cube.layer = casterLayer;
                var material = Material("Synthetic underwater caster"); material.SetFloat("_TestCaster", 1);
                cube.GetComponent<Renderer>().sharedMaterial = material;
            }
            camera.transform.position = origin + new Vector3(0, underwater ? -2 : 2, -4);
            camera.transform.LookAt(origin); camera.nearClipPlane = .1f; camera.farClipPlane = 20;
            camera.allowHDR = false; camera.allowMSAA = false;
            camera.cullingMask = (1 << casterLayer) | PoolWater.ResolveWaterMask();
            var output = Keep(new RenderTexture(64, 64, 24)); output.Create();
            camera.targetTexture = output;
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = output };
            if (!UnityEngine.Rendering.RenderPipeline.SupportsRenderRequest(camera, request)) Assert.Ignore("Active pipeline has no single-camera render requests.");
            var warnings = new List<string>();
            var feature = PoolWaterRenderFeature.Install(camera, new[] { water }, warnings.Add, 1 << casterLayer);
            Assert.That(feature, Is.Not.Null); features.Add(feature);
            var additional = camera.GetUniversalAdditionalCameraData();
            Assert.That(feature.IsInstalledOn(additional.scriptableRenderer), Is.True);
            var view = camera.worldToCameraMatrix; var projection = camera.projectionMatrix; var mask = camera.cullingMask;
            int pixelLights = QualitySettings.pixelLightCount;
            bool priorKeyword = Shader.IsKeywordEnabled(PoolWaterRenderPass.InWaterKeyword);
            bool priorInvert = GL.invertCulling;
            var priorActive = RenderTexture.active;
            try
            {
                Shader.DisableKeyword(PoolWaterRenderPass.InWaterKeyword);
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(camera, request);
                Assert.That(warnings, Is.Empty);
                Assert.That(water.RenderCount, Is.GreaterThan(0));
                Assert.That(water.LastRenderUsedReflection, Is.EqualTo(underwater));
                var refracted = ReadPixels(water.RefractionTexture);
                Assert.That(refracted.Count(c => c.g > 100 && c.r < 20 && c.b < 20), Is.GreaterThan(8), "A real clipped _IN_WATER caster draw must produce pixels.");
                var reflected = ReadPixels(water.ReflectionTexture);
                if (underwater)
                    Assert.That(reflected.Count(c => c.r > 100 && c.g < 20 && c.b < 20), Is.GreaterThan(8), "Underwater reflects the source side without _IN_WATER.");
                else
                    for (int i = 0; i < reflected.Length; i++)
                    {
                        Assert.That(Math.Abs(reflected[i].r - refracted[i].r), Is.LessThanOrEqualTo(2));
                        Assert.That(Math.Abs(reflected[i].g - refracted[i].g), Is.LessThanOrEqualTo(2));
                        Assert.That(Math.Abs(reflected[i].b - refracted[i].b), Is.LessThanOrEqualTo(2));
                    }
                Assert.That(camera.worldToCameraMatrix, Is.EqualTo(view));
                Assert.That(camera.projectionMatrix, Is.EqualTo(projection));
                Assert.That(camera.cullingMask, Is.EqualTo(mask));
                Assert.That(camera.targetTexture, Is.SameAs(output));
                Assert.That(QualitySettings.pixelLightCount, Is.EqualTo(pixelLights));
                Assert.That(GL.invertCulling, Is.EqualTo(priorInvert));
                Assert.That(Shader.IsKeywordEnabled(PoolWaterRenderPass.InWaterKeyword), Is.False);
                var unrelated = New("Unrelated water camera").AddComponent<Camera>();
                unrelated.CopyFrom(camera); unrelated.enabled = false;
                unrelated.transform.SetPositionAndRotation(camera.transform.position, camera.transform.rotation);
                unrelated.cullingMask = 1 << casterLayer;
                Assert.That(feature.AppliesTo(unrelated), Is.False);
                int count = water.RenderCount;
                UnityEngine.Rendering.RenderPipeline.SubmitRenderRequest(unrelated, request);
                Assert.That(water.RenderCount, Is.EqualTo(count));
                var ordinary = ReadPixels(output);
                Assert.That(ordinary.Count(c => c.r > 100 && c.g < 20 && c.b < 20), Is.GreaterThan(8), "Another camera must not inherit _IN_WATER.");
                var owned = water.ReceiverMaterial;
                feature.Uninstall(); features.Remove(feature);
                Assert.That(water.ReflectionTexture == null && water.RefractionTexture == null && owned == null, Is.True);
                Assert.That(receiver.sharedMaterial, Is.SameAs(original));
            }
            finally
            {
                RenderTexture.active = priorActive;
                if (priorKeyword) Shader.EnableKeyword(PoolWaterRenderPass.InWaterKeyword); else Shader.DisableKeyword(PoolWaterRenderPass.InWaterKeyword);
                GL.invertCulling = priorInvert;
            }
        }
        Color32[] ReadPixels(RenderTexture texture)
        {
            Assert.That(texture, Is.Not.Null);
            var previous = RenderTexture.active;
            var read = Keep(new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false, true));
            try
            {
                RenderTexture.active = texture;
                read.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0); read.Apply(false);
                return read.GetPixels32();
            }
            finally { RenderTexture.active = previous; }
        }
    }
}
