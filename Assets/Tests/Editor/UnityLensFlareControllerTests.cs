using System;
using System.Reflection;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class UnityLensFlareControllerTests
{
    [Test]
    public void UninitializedControllerDoesNotConsumeInputOrChangeFlare()
    {
        using (var f = new Fixture(false, false))
        {
            f.Flare.Brightness = 12f; f.Flare.Color = Color.magenta; f.Flare.enabled = false;
            var info = Input(3f, Color.cyan); info.offset = Vector3.one;
            f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.Brightness, Is.EqualTo(12f));
            Assert.That(f.Flare.Color, Is.EqualTo(Color.magenta));
            Assert.That(f.Flare.enabled, Is.False);
            Assert.That(f.Go.transform.localPosition, Is.EqualTo(f.InitialPosition));
        }
    }

    [Test]
    public void NoMaterialUsesOnlyFactorAndManualBrightnessWithoutRotationOrMeshEnable()
    {
        using (var f = new Fixture())
        {
            var rotation = Quaternion.Euler(23f, 51f, 7f); f.Go.transform.localRotation = rotation;
            f.Renderer.enabled = false; f.Controller.Color = Color.black;
            var info = Input(2.75f, new Color(0.4f, 0.8f, 1.2f, 0.25f));
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.Color, Is.EqualTo(info.color));
            Assert.That(f.Flare.Brightness, Is.EqualTo(2.75f));
            Assert.That(f.Flare.enabled, Is.True);
            Assert.That(Quaternion.Angle(rotation, f.Go.transform.localRotation), Is.LessThan(0.0001f));
            Assert.That(f.Renderer.enabled, Is.False);
        }
    }

    [Test]
    public void MaterialColorPowerAndFactorMultiplyRgbaAndTrackBlinkOwnedReplacement()
    {
        using (var f = new Fixture(true))
        {
            var baseColor = new Color(0.5f, 0.25f, 1f, 0.5f);
            f.Material.SetColor("_MulColor0", baseColor); f.Material.SetFloat("_ColorPower", 3f);
            var info = Input(1f, new Color(0.2f, 0.4f, 0.8f, 0.25f));
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            AssertColor(f.Flare.Color, baseColor * info.color * 6f);
            Assert.That(f.Renderer.sharedMaterial, Is.SameAs(f.Material), "Controller must not clone shared ownership");
            var replacement = new Material(f.Material.shader);
            try
            {
                replacement.SetColor("_MulColor0", Color.red); replacement.SetFloat("_ColorPower", 2f);
                f.Renderer.sharedMaterial = replacement;
                f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
                AssertColor(f.Flare.Color, Color.red * info.color * 4f);
            }
            finally { f.Renderer.sharedMaterial = f.Material; Object.DestroyImmediate(replacement); }
        }
    }

    [Test]
    public void DisabledShaderColorUsesExternallyDrivenColorInsteadOfMulColor()
    {
        using (var f = new Fixture(true))
        {
            f.Material.SetFloat("_ColorPower", 1f); f.Material.SetColor("_MulColor0", Color.red);
            f.Controller.IsEnabledShaderColor = false; f.Controller.Color = Color.cyan;
            var info = Input(1f, Color.white); f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            AssertColor(f.Flare.Color, Color.cyan * 2f);
        }
    }

    [Test]
    public void ParameterDisabledHoldsColorBrightnessFadeAndPositionButUpdatesAutoAndActive()
    {
        using (var f = new Fixture())
        {
            var info = Input(4f, Color.cyan); info.offset = new Vector3(1f, 2f, 3f); info.fadeSpeed = 0.7f;
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            var position = f.Go.transform.localPosition;
            info.enableParameter = false; info.enable = false; info.IsAutoBrightness = true;
            info.offset = new Vector3(90f, 80f, 70f); info.color = Color.black; info.brightness = 100f; info.fadeSpeed = 9f;
            f.Controller.UpdateInfo(ref info);
            Assert.That(f.Go.activeSelf, Is.False); Assert.That(f.Controller.IsAutoBrightness, Is.True);
            Assert.That(f.Go.transform.localPosition, Is.EqualTo(position)); Assert.That(f.Flare.FadeSpeed, Is.EqualTo(0.7f));
            info.enable = true; info.IsAutoBrightness = false; f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Go.activeSelf, Is.True); Assert.That(f.Flare.Brightness, Is.EqualTo(4f));
            Assert.That(f.Flare.Color, Is.EqualTo(Color.cyan));
        }
    }

    [Test]
    public void RelativeOffsetUsesInitializePositionAndDoesNotAccumulate()
    {
        using (var f = new Fixture())
        {
            var info = Input(1f, Color.white); info.offset = new Vector3(2f, 3f, 4f);
            f.Controller.UpdateInfo(ref info); f.Controller.UpdateInfo(ref info);
            Assert.That(f.Go.transform.localPosition, Is.EqualTo(f.InitialPosition + info.offset));
            info.IsOverridePosition = true; f.Controller.UpdateInfo(ref info);
            Assert.That(f.Go.transform.localPosition, Is.EqualTo(info.offset));
        }
    }

    [Test]
    public void BlackOrUseGateDisableWithoutErasingStoredBrightnessAndMissingCameraHoldsIt()
    {
        using (var f = new Fixture())
        {
            var info = Input(5f, Color.white); f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            f.Controller.UseLensFlare(false); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.enabled, Is.False); Assert.That(f.Flare.Brightness, Is.EqualTo(5f));
            f.Controller.UseLensFlare(true); info.color = Color.black; f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.enabled, Is.False); Assert.That(f.Flare.Brightness, Is.EqualTo(5f));
            info.color = Color.white; info.brightness = 9f; f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(null, null);
            Assert.That(f.Flare.enabled, Is.True); Assert.That(f.Flare.Brightness, Is.EqualTo(5f));
        }
    }

    [TestCase(-2f, false)]
    [TestCase(0f, false)]
    [TestCase(0.25f, true)]
    public void ManualBrightnessIsWrittenRawAndEnabledFollowsPositiveValue(float value, bool enabled)
    {
        using (var f = new Fixture())
        {
            var info = Input(value, Color.white); f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.Brightness, Is.EqualTo(value)); Assert.That(f.Flare.enabled, Is.EqualTo(enabled));
        }
    }

    [Test]
    public void AlphaAloneDoesNotEnableAFlareAndRgbThresholdIsStrict()
    {
        using (var f = new Fixture())
        {
            var info = Input(1f, new Color(0.000001f, 0f, 0f, 10f));
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.enabled, Is.False);
            info.color.r = 0.000002f; f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.enabled, Is.True);
        }
    }

    [TestCase(0.5f, 0f)]
    [TestCase(2f, 0.75f)]
    [TestCase(6f, 3f)]
    public void AutoBrightnessUsesNegativeCameraForwardDotFlareUpAndAuthoredRange(float authored, float expected)
    {
        using (var f = new Fixture())
        {
            f.Controller.Initialize(3f, 1f);
            f.Go.transform.rotation = Quaternion.Euler(-30f, 0f, 0f); // -dot=0.5
            var info = Input(authored, Color.white); info.IsAutoBrightness = true;
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.Brightness, Is.EqualTo(expected).Within(0.00001f));
        }
    }

    [Test]
    public void EnableAngleCullsAutoBrightnessButDoesNotChangeAuthoredRotation()
    {
        using (var f = new Fixture())
        {
            Set(f.Controller, "_enableAngleDegree", 60f); f.Controller.Initialize();
            f.Go.transform.rotation = Quaternion.Euler(-20f, 0f, 0f);
            var rotation = f.Go.transform.rotation;
            var info = Input(2f, Color.white); info.IsAutoBrightness = true;
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Flare.Brightness, Is.Zero); Assert.That(f.Flare.enabled, Is.False);
            Assert.That(Quaternion.Angle(rotation, f.Go.transform.rotation), Is.LessThan(0.0001f));
        }
    }

    [Test]
    public void ScreenFitAccumulatesOriginalPositionSidePlaneCorrectionsAndNearGate()
    {
        using (var f = new Fixture())
        {
            f.Camera.fieldOfView = 60f; f.Camera.aspect = 1f; f.Camera.nearClipPlane = 0.3f; f.Camera.farClipPlane = 100f;
            var info = Input(1f, Color.white); info.IsOverridePosition = true; info.IsScreenFit = true;
            info.offset = new Vector3(8f, 7f, 5f);
            var planes = GeometryUtility.CalculateFrustumPlanes(f.Camera);
            Vector3 expected = info.offset;
            for (int i = 0; i < 4; i++)
            {
                float distance = planes[i].GetDistanceToPoint(info.offset);
                if (distance < 0f) expected -= planes[i].normal * (distance - 0.01f);
            }
            f.Controller.UpdateInfo(ref info); f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(Vector3.Distance(f.Go.transform.localPosition, expected), Is.LessThan(0.00001f));
            info.offset = new Vector3(8f, 7f, -1f); f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Go.transform.localPosition, Is.EqualTo(info.offset));
        }
    }

    [Test]
    public void AutoBrightnessIgnoresScreenFitAndInitializationWithoutFlareDisablesOnlyController()
    {
        using (var f = new Fixture())
        {
            var info = Input(1f, Color.white); info.IsOverridePosition = true; info.IsScreenFit = true; info.IsAutoBrightness = true;
            info.offset = new Vector3(100f, 100f, 1f); f.Controller.UpdateInfo(ref info);
            f.Controller.AlterUpdate(f.Camera, f.Camera.transform);
            Assert.That(f.Go.transform.localPosition, Is.EqualTo(info.offset));
        }
        var go = new GameObject("Missing flare"); go.SetActive(false);
        try
        {
            var renderer = go.AddComponent<MeshRenderer>(); var controller = go.AddComponent<UnityLensFlareController>();
            controller.Initialize(); Assert.That(controller.enabled, Is.False); Assert.That(renderer.enabled, Is.True);
        }
        finally { Object.DestroyImmediate(go); }
    }

    private static LensFlareUpdateInfo Input(float brightness, Color color)
        => new LensFlareUpdateInfo { enable = true, enableParameter = true, brightness = brightness, color = color };

    private static void Set<T>(UnityLensFlareController controller, string name, T value)
        => typeof(UnityLensFlareController).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(controller, value);

    private static void AssertColor(Color actual, Color expected)
    {
        Assert.That(actual.r, Is.EqualTo(expected.r).Within(0.00001f));
        Assert.That(actual.g, Is.EqualTo(expected.g).Within(0.00001f));
        Assert.That(actual.b, Is.EqualTo(expected.b).Within(0.00001f));
        Assert.That(actual.a, Is.EqualTo(expected.a).Within(0.00001f));
    }

    private sealed class Fixture : IDisposable
    {
        public readonly GameObject Go;
        public readonly Vector3 InitialPosition = new Vector3(1f, 2f, 5f);
        public readonly Camera Camera;
        public readonly MeshRenderer Renderer;
        public readonly Material Material;
        public readonly CustomLensFlare Flare;
        public readonly UnityLensFlareController Controller;

        public Fixture(bool material = false, bool initialize = true)
        {
            Go = new GameObject("Native flare consumer test"); Go.SetActive(false);
            Go.transform.localPosition = InitialPosition;
            Renderer = Go.AddComponent<MeshRenderer>();
            Flare = Go.AddComponent<CustomLensFlare>();
            if (material)
            {
                var shader = Shader.Find("Hidden/UmaViewer/BgColor2BindingTest"); Assert.That(shader, Is.Not.Null);
                Material = new Material(shader); Renderer.sharedMaterial = Material;
            }
            Controller = Go.AddComponent<UnityLensFlareController>();
            var cameraObject = new GameObject("Flare camera"); cameraObject.SetActive(false);
            Camera = cameraObject.AddComponent<Camera>();
            if (initialize) Controller.Initialize();
        }

        public void Dispose()
        {
            Object.DestroyImmediate(Go); Object.DestroyImmediate(Camera.gameObject);
            if (Material != null) Object.DestroyImmediate(Material);
        }
    }
}
