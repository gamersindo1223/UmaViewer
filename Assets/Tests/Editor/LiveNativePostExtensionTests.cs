using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;

public sealed class LiveNativePostExtensionTests
{
    private static LivePostQuality BaseQuality()=>new LivePostQuality(LiveGraphics3DQuality.Normal,false,false,false,false,false,false,false,false,true);
    private static LiveNativeQualityContext Quality()=>LiveNativeQualityContext.NativeDefault(new Vector2Int(1920,1080),false,false,false);
    [Test]
    public void OctoberKeyDefaultsAreDistinctFromPassDefaults()
    {
        var chromatic=new LiveTimelineKeyChromaticAberrationData();Assert.That(chromatic.isEnable,Is.True);Assert.That(chromatic.power,Is.EqualTo(1));
        var hatch=new LiveTimelineKeyHatchingData();Assert.That(hatch.StrokeAngle,Is.EqualTo(60));Assert.That(hatch.CircleMaskInnerRatio,Is.EqualTo(.5f));
        using(var state=new LiveNativePostExtensionState(new LiveCameraPostState(LivePostCameraRole.Main,-1,BaseQuality()),LiveNativePostExtensionQuality.FromSettledLive(Quality())))
        {
            Assert.That(state.Chromatic.Enabled,Is.False);Assert.That(state.Chromatic.Power,Is.Zero);
            Assert.That(state.Hatching.CircleInnerRatio,Is.EqualTo(.8f));
            Assert.That(state.Exposure.Parameter,Is.EqualTo(Vector4.zero));
            Assert.That(new LiveTimelineKeyEdgeStyleData().MaxDepthValue,Is.EqualTo(.05f));Assert.That(state.Edge.MaxDepth,Is.EqualTo(.9999f));
        }
    }
    [Test]
    public void HatchingInterpolationPreservesNativeCrossFieldAngleAndHeldTextureMode()
    {
        var a=new LiveTimelineKeyHatchingData {frame=0,CircleMaskSize=.2f,CircleMaskAngle=97,BlendMode=LiveNativePostExtensionHatchingBlend.Multiply};
        var b=new LiveTimelineKeyHatchingData {frame=10,interpolateType=LiveCameraInterpolateType.Linear,CircleMaskSize=.8f,CircleMaskAngle=10,BlendMode=LiveNativePostExtensionHatchingBlend.Additive};
        var sample=LiveNativePostExtensionEvaluator.Hatching(a,b,5);
        // Raw0x4DF2D95 reads current+0x58 (size), next+0x64(angle).
        Assert.That(sample.CircleAngle,Is.EqualTo(5.1f).Within(.00001f));Assert.That(sample.BlendMode,Is.EqualTo(a.BlendMode));
        b.interpolateType=LiveCameraInterpolateType.None;Assert.That(LiveNativePostExtensionEvaluator.Hatching(a,b,5).CircleAngle,Is.EqualTo(97));
    }
    [Test]
    public void LensValidityMatchesNativeEpsilonAxesAndSignedPacking()
    {
        var lens=new LiveNativePostExtensionLensDistortion {Intensity=.000001f,IntensityX=1,Scale=1};Assert.That(lens.IsValid,Is.False);
        lens.Intensity=-40;Assert.That(lens.IsValid,Is.True);lens.IntensityX=0;lens.IntensityY=0;Assert.That(lens.IsValid,Is.False);
        lens.IntensityY=1;Vector4 value=LiveNativePostExtensionParameters.LensAmount(lens);
        float theta=64*Mathf.Deg2Rad;Assert.That(value.x,Is.EqualTo(1/theta).Within(.000001f));Assert.That(value.y,Is.EqualTo(2*Mathf.Tan(theta*.5f)).Within(.000001f));
    }
    [Test]
    public void ChromaticOffsetsUseNativePercentScaleRatherThanWholeViewportOffsets()
    {
        var p=new UnityEngine.MaterialPropertyBlock();
        LiveNativePostExtensionParameters.Chromatic(p,new LiveNativePostExtensionChromatic { Red=new Vector2(2,-3),Green=new Vector2(4,5),Blue=new Vector2(-6,7),Power=.8f,Clip=.2f });
        Assert.That(p.GetVector("N_OffsetColorX"),Is.EqualTo(new Vector4(.02f,.04f,-.06f,0)));
        Assert.That(p.GetVector("N_OffsetColorY").x,Is.EqualTo(-.03f));
    }
    [Test]
    public void ToneTextureTruncatesNativeEightBitSamplesWithoutSharingCurves()
    {
        var a=AnimationCurve.Constant(0,1,.5f);var b=AnimationCurve.Constant(0,1,2f);
        var pixels=LiveNativePostExtensionParameters.TonePixels(a,b);Assert.That(pixels.Length,Is.EqualTo(512));
        Assert.That(pixels[0].r,Is.EqualTo(127));Assert.That(pixels[255].a,Is.EqualTo(255));Assert.That(pixels[256].r,Is.EqualTo(255));
    }
    [Test]
    public void NativeMainLateEventsRemainPerCameraNotInheritedByInset()
    {
        var owner=new GameObject("Extension owner");var main=new GameObject("Main",typeof(Camera));var inset=new GameObject("Inset",typeof(Camera));
        try
        {
            using(var registry=new LiveCameraPostRegistry(owner,BaseQuality()))
            {
                registry.Bind(main.GetComponent<Camera>(),LivePostCameraRole.Main);registry.Bind(inset.GetComponent<Camera>(),LivePostCameraRole.Inset,3);
                using(var session=LiveNativePostExtensionSession.Bind(registry,()=>main.GetComponent<Camera>(),null,Quality()))
                {
                    Assert.That(session.TryGet(main.GetComponent<Camera>(),out var a),Is.True);Assert.That(session.TryGet(inset.GetComponent<Camera>(),out var b),Is.True);
                    Assert.That(a.LensDistortion.RenderEvent,Is.EqualTo(602));Assert.That(a.Vortex.RenderEvent,Is.EqualTo(603));
                    Assert.That(b.LensDistortion.RenderEvent,Is.EqualTo(550));Assert.That(b.Vortex.RenderEvent,Is.EqualTo(550));
                    a.Chromatic.Enabled=true;Assert.That(b.Chromatic.Enabled,Is.False);
                    var original=a.ToneCurve;var exposure=a.Exposure;
                    // Independent October callback state contract0x4D2CB29/4D2B0A9: no writeback.
                    session.ObserveNativeToneCallback(a,new LiveNativePostExtensionToneCurve {Enabled=true,Min=Color.red,Max=Color.green});
                    session.ObserveNativeExposureCallback(a,new LiveNativePostExtensionExposure {Enabled=true,Parameter=Vector4.one});
                    Assert.That(a.ToneCurve.Enabled,Is.EqualTo(original.Enabled));Assert.That(a.ToneCurve.Curve,Is.SameAs(original.Curve));Assert.That(a.ToneCurve.Min,Is.EqualTo(original.Min));
                    Assert.That(a.Exposure.Enabled,Is.EqualTo(exposure.Enabled));Assert.That(a.Exposure.Parameter,Is.EqualTo(exposure.Parameter));
                    Assert.That(session.EvaluatedToneCurveCallbacks,Is.EqualTo(1));Assert.That(session.EvaluatedExposureCallbacks,Is.EqualTo(1));
                }
            }
        }
        finally{Object.DestroyImmediate(inset);Object.DestroyImmediate(main);Object.DestroyImmediate(owner);}
    }
    [Test]
    public void LateNativeOrderOnlyQueuesExplicitMainLensAndVortexEvents()
    {
        using(var state=new LiveNativePostExtensionState(new LiveCameraPostState(LivePostCameraRole.Main,-1,BaseQuality()),LiveNativePostExtensionQuality.FromSettledLive(Quality())))
        {
            state.LensDistortion.Intensity=15;state.LensDistortion.RenderEvent=602;state.Vortex.Enabled=true;state.Vortex.RenderEvent=603;
            CollectionAssert.AreEqual(new[]{602,603},LiveNativePostExtensionOrder.LateEvents(state));
            state.Quality=new LiveNativePostExtensionQuality(false,false,false,false,false,false,false,false,false);
            CollectionAssert.AreEqual(new[]{603},LiveNativePostExtensionOrder.LateEvents(state),"Native Vortex validity has no GraphicSettings gate.");
        }
    }
    [Test]
    public void TransmittedFlagsHoldDiscreteValuesAndInterpolateOnlyNativeScalars()
    {
        var a=new LiveTimelineKeyTransmittedLightData {frame=0,attribute=(LiveTimelineKeyAttribute)65536,Iterations=2,Intensity=1,Threshold=.1f,BlurSpread=.2f,BlendMode=LiveNativePostExtensionBloomBlend.Multiply};
        var b=new LiveTimelineKeyTransmittedLightData {frame=10,Iterations=5,Intensity=3,Threshold=.5f,BlurSpread=.8f,interpolateType=LiveCameraInterpolateType.Linear};
        var value=LiveNativePostExtensionEvaluator.TransmittedLight(a,b,5);Assert.That(value.Enabled,Is.True);Assert.That(value.Iterations,Is.EqualTo(2));Assert.That(value.BlendMode,Is.EqualTo(a.BlendMode));
        Assert.That(value.Intensity,Is.EqualTo(2));Assert.That(value.BlurSpread,Is.EqualTo(.5f));
    }
    [Test]
    public void LightShaftNormalizationDoesNotMutateSerializedKeysAndMaskIsTriangular()
    {
        var key=new LiveTimelineKeyLightShaftsData {frame=60,scale=2,maskAnimeTime=1,maskAlphaRange=new Vector2(.2f,.8f)};
        var first=LiveNativePostExtensionEvaluator.LightShafts(key,null,75,.5f);var second=LiveNativePostExtensionEvaluator.LightShafts(key,null,75,.5f);
        Assert.That(key.scale,Is.EqualTo(2));Assert.That(first.Scale,Is.EqualTo(2*1.7777777910232544f));Assert.That(first.Alpha.z,Is.EqualTo(.5f).Within(.00001f));
        Assert.That(first.Scale,Is.EqualTo(second.Scale));Assert.That(first.Speed.x,Is.EqualTo(-30));
    }
    [Test]
    public void AllNewNativeSourceFamiliesHaveTheirExactPassCounts()
    {
        string[] families={"ChromaticAberration","Exposure","Fluctuation","Hatching","IndirectLightShafts","LensDistortion","ToneCurve","Vortex","SunShaftsComposite","RainSplash","SunBorder"};
        int[] passes={4,1,1,1,2,1,1,1,5,6,1};
        for(int i=0;i<families.Length;i++)
        {
            var shader=Resources.Load<Shader>("RenderPipeline/LiveNativePostExtension"+families[i]);Assert.That(shader,Is.Not.Null,families[i]);
            var material=new Material(shader);try{Assert.That(material.passCount,Is.EqualTo(passes[i]),families[i]);}finally{Object.DestroyImmediate(material);}
        }
    }
}
