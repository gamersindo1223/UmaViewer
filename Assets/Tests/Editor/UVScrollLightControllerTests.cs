using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class UVScrollLightControllerTests
{
    private GameObject _root;
    private Material _authored;
    private Material _runtime;
    private UVScrollLightController _controller;

    [SetUp]
    public void SetUp()
    {
        _root = new GameObject("UV light fixture");
        var shader = Shader.Find("Hidden/UmaViewer/Tests/UVScrollLight");
        Assert.That(shader, Is.Not.Null);
        _authored = new Material(shader) { name = "uv_light_fixture" };
        var renderer = _root.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = _authored;
        _controller = new UVScrollLightController();
        // Setup is a runtime material-instancing path; this EditMode fixture owns and destroys the copy.
        LogAssert.Expect(LogType.Error, "Instantiating material due to calling renderer.material during edit mode. This will leak materials into the scene. You most likely want to use renderer.sharedMaterial instead.");
        Assert.That(_controller.Setup(_root), Is.True);
        _runtime = renderer.sharedMaterial;
        Assert.That(_runtime, Is.Not.SameAs(_authored));
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(_root);
        Object.DestroyImmediate(_runtime);
        Object.DestroyImmediate(_authored);
    }

    private static UVScrollLightUpdateInfo Info(float elapsed)
    {
        return new UVScrollLightUpdateInfo
        {
            color0 = new Color(0.1f, 0.2f, 0.3f, 0.4f), color1 = new Color(0.5f, 0.6f, 0.7f, 0.8f),
            colorPower = 0.75f, scrollOffsetX = 0.125f, scrollOffsetY = -0.25f,
            scrollSpeedX = -1f, scrollSpeedY = 2f, progressTime = elapsed
        };
    }

    [Test]
    public void WritesNativePropertyNamesWithoutSwappingSpeedAndOffset()
    {
        var info = Info(3.25f);
        _controller.UpdateInfo(ref info);
        _controller.Update(100f);
        Assert.That(_runtime.GetColor("_MulColor0"), Is.EqualTo(info.color0));
        Assert.That(_runtime.GetColor("_MulColor1"), Is.EqualTo(info.color1));
        Assert.That(_runtime.GetFloat("_ColorPower"), Is.EqualTo(0.75f));
        Assert.That(_runtime.GetFloat("_UVScrollX"), Is.EqualTo(-1f));
        Assert.That(_runtime.GetFloat("_UVScrollY"), Is.EqualTo(2f));
        Assert.That(_runtime.GetFloat("_UVScrollOffsetX"), Is.EqualTo(0.125f));
        Assert.That(_runtime.GetFloat("_UVScrollOffsetY"), Is.EqualTo(-0.25f));
        Assert.That(_runtime.GetFloat("_AppTime"), Is.EqualTo(3.25f));
    }

    [TestCase(0f)]
    [TestCase(3.25f)]
    [TestCase(100f)]
    public void ElapsedTimeNeverOverwritesAuthoredBrightnessMultiplier(float elapsed)
    {
        var info = Info(elapsed);
        _controller.UpdateInfo(ref info);
        _controller.Update(123f);
        Assert.That(_runtime.GetFloat("_ColorPowerMultiply"), Is.EqualTo(0.625f));
        Assert.That(_runtime.GetFloat("_AppTime"), Is.EqualTo(elapsed));
        Assert.That(_authored.GetFloat("_AppTime"), Is.Zero);
        Assert.That(_authored.GetFloat("_ColorPower"), Is.EqualTo(1f));
    }

    [Test]
    public void TextureIsChangedOnlyWhenExplicitlyEnabledAndNonNull()
    {
        var texture = new Texture2D(1, 1);
        try
        {
            var before = _runtime.GetTexture("_MainTex");
            var info = Info(1f);
            info.texture = texture;
            _controller.UpdateInfo(ref info);
            _controller.Update(1f);
            Assert.That(_runtime.GetTexture("_MainTex"), Is.SameAs(before));
            info.isEnabledTexture = true;
            _controller.UpdateInfo(ref info);
            _controller.Update(1f);
            Assert.That(_runtime.GetTexture("_MainTex"), Is.SameAs(texture));
            info.texture = null;
            _controller.UpdateInfo(ref info);
            _controller.Update(1f);
            Assert.That(_runtime.GetTexture("_MainTex"), Is.SameAs(texture));
        }
        finally { Object.DestroyImmediate(texture); }
    }
}
