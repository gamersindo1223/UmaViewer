using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

// Source only: the central engine owner runs this with the explicit native scene,
// settings and texture source. It must not be interpreted as passed by compilation.
public sealed class LiveNativeShadowGpuTests
{
    [UnityTest]
    public IEnumerator NativeShadowFeatureProducesRealMainAndPunctualAtlasesAndRestoresCameraState()
    {
        string persistent=Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_PERSISTENT_PATH");
        if(string.IsNullOrEmpty(persistent))Assert.Ignore("Supply pinned native installation for full settings/Soft reference; skip is not acceptance.");
        if(SystemInfo.graphicsDeviceType!=GraphicsDeviceType.Direct3D11)Assert.Ignore("Pinned native DXBC reference requires D3D11.");
        var settings=LiveNativeShadowSettingsReader.ReadInstalled(persistent);
        var owned=new List<Object>();
        UniversalRenderPipelineAsset pipeline=null;
        UniversalRendererData rendererData=null;
        LiveNativeShadowRenderFeature feature=null;
        var oldPipeline=GraphicsSettings.renderPipelineAsset;
        var oldQuality=QualitySettings.renderPipeline;
        var oldSun=RenderSettings.sun;
        var oldShadow=Shader.GetGlobalVector("_MainLightShadowParams");
        var oldKeyword=Shader.IsKeywordEnabled("_ADDITIONAL_LIGHT_SHADOWS");
        using(var native=new LiveStageSourceShaderNativeReference())
        using(var soft=LiveNativeShadowSoftTexture.ReadInstalled(persistent))
        using(var session=new LiveNativeShadowSession())
        try
        {
            rendererData=ScriptableObject.CreateInstance<UniversalRendererData>();owned.Add(rendererData);
            pipeline=ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();owned.Add(pipeline);
            feature=ScriptableObject.CreateInstance<LiveNativeShadowRenderFeature>();owned.Add(feature);feature.Bind(session);
            rendererData.rendererFeatures.Add(feature);rendererData.opaqueLayerMask=-1;rendererData.transparentLayerMask=-1;
            var binding=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
            typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList",binding).SetValue(pipeline,new ScriptableRendererData[]{rendererData});
            typeof(UniversalRenderPipelineAsset).GetField("m_MainLightShadowsSupported",binding).SetValue(pipeline,true);
            typeof(UniversalRenderPipelineAsset).GetField("m_AdditionalLightShadowsSupported",binding).SetValue(pipeline,true);
            typeof(UniversalRenderPipelineAsset).GetField("m_AdditionalLightsRenderingMode",binding).SetValue(pipeline,LightRenderingMode.PerPixel);
            typeof(UniversalRenderPipelineAsset).GetField("m_ShadowDistance",binding).SetValue(pipeline,settings.ShadowDistance);
            typeof(UniversalRenderPipelineAsset).GetField("m_AdditionalLightsPerObjectLimit",binding).SetValue(pipeline,settings.AdditionalLightsPerObject);
            GraphicsSettings.renderPipelineAsset=pipeline;QualitySettings.renderPipeline=pipeline;
            var cameraObject=new GameObject("Native shadow acceptance camera");owned.Add(cameraObject);var camera=cameraObject.AddComponent<Camera>();
            camera.transform.position=new Vector3(.3f,2.7f,-5.3f);camera.transform.LookAt(new Vector3(.1f,0,0));camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.13f,.19f,.31f,1);camera.nearClipPlane=.1f;camera.farClipPlane=30;
            var target=new RenderTexture(79,101,24,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear){filterMode=FilterMode.Point};target.Create();owned.Add(target);camera.targetTexture=target;camera.rect=new Rect(.07f,.09f,.79f,.81f);
            var directionalObject=new GameObject("Native authored main shadow light");owned.Add(directionalObject);var directional=directionalObject.AddComponent<Light>();directional.type=LightType.Directional;directional.shadows=LightShadows.Hard;directional.shadowStrength=.79f;directional.shadowBias=.37f;directional.shadowNormalBias=.19f;directional.transform.rotation=Quaternion.Euler(43,-27,0);RenderSettings.sun=directional;
            var spotObject=new GameObject("Native authored spot shadow light");owned.Add(spotObject);var spot=spotObject.AddComponent<Light>();spot.type=LightType.Spot;spot.range=8;spot.spotAngle=57;spot.intensity=3;spot.shadows=LightShadows.Soft;spot.shadowStrength=.71f;spot.shadowBias=.23f;spot.shadowNormalBias=.17f;spot.shadowResolution=LightShadowResolution.Low;spot.transform.position=new Vector3(1.1f,2.1f,-1.3f);spot.transform.LookAt(new Vector3(-.1f,0,.3f));
            var pointObject=new GameObject("Native authored point shadow light");owned.Add(pointObject);var point=pointObject.AddComponent<Light>();point.type=LightType.Point;point.range=7;point.intensity=2;point.shadows=LightShadows.Hard;point.shadowStrength=.63f;point.shadowResolution=LightShadowResolution.Low;point.transform.position=new Vector3(-1.1f,1.7f,.7f);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);owned.Add(ground);ground.transform.localScale=new Vector3(5,.13f,4);ground.transform.position=new Vector3(0,-.2f,0);
            var block=GameObject.CreatePrimitive(PrimitiveType.Cube);owned.Add(block);block.transform.position=new Vector3(.13f,.51f,.17f);block.transform.localScale=new Vector3(.73f,1.21f,.59f);block.transform.rotation=Quaternion.Euler(7,23,3);
            var source=new Material(LiveStageSourceShaderLibrary.Require("Gallop/3D/Live/Stage/DefaultShadow"));owned.Add(source);source.SetColor("_AmbientColor",new Color(.71f,.63f,.51f,1));source.EnableKeyword("USE_SHADOW_PARAM");source.SetVector("_ShadowFadeParam",new Vector4(2,3,1,0));source.SetColor("_ShadowStartColor",new Color(.19f,.23f,.31f,1));source.SetColor("_ShadowEndColor",new Color(.13f,.29f,.17f,1));
            var oracle=new Material(native.Load(LiveStageSourceShaderCensus.Find("Gallop/3D/Live/Stage/DefaultShadow")));owned.Add(oracle);oracle.CopyPropertiesFromMaterial(source);
            ground.GetComponent<Renderer>().sharedMaterial=source;block.GetComponent<Renderer>().sharedMaterial=source;
            bool enabled=true;
            using(var lease=session.RegisterInstalled(camera,settings,()=>enabled,soft.Texture))
            {
                yield return new WaitForEndOfFrame();
                Assert.That(feature.TryGetReport(camera,out var report),Is.True);Assert.That(report.MainSlices,Is.GreaterThan(0));Assert.That(report.AdditionalSlices,Is.GreaterThanOrEqualTo(7));Assert.That(report.DrawShadowsCalls,Is.EqualTo(report.MainSlices+report.AdditionalSlices));
                var first=Read(target);ground.GetComponent<Renderer>().sharedMaterial=oracle;block.GetComponent<Renderer>().sharedMaterial=oracle;
                yield return new WaitForEndOfFrame();var reference=Read(target);
                LiveStageSourceShaderGpuFixture.AssertImage(first,reference,.008f,"native shadow feature source/native receiver");
                ground.GetComponent<Renderer>().sharedMaterial=source;block.GetComponent<Renderer>().sharedMaterial=source;
                yield return new WaitForEndOfFrame();LiveStageSourceShaderGpuFixture.AssertImage(Read(target),first,.001f,"native shadow repeated camera noise");
                enabled=false;yield return new WaitForEndOfFrame();
                Assert.That(LiveStageSourceShaderGpuFixture.MaxDifference(Read(target),first),Is.GreaterThan(.001f),"Real native shadow atlases must change visible receiver pixels.");
            }
            var beforeShadow=Shader.GetGlobalVector("_MainLightShadowParams");
            var beforeKeyword=Shader.IsKeywordEnabled("_ADDITIONAL_LIGHT_SHADOWS");
            feature.Unbind();
            Assert.That(Shader.GetGlobalVector("_MainLightShadowParams"),Is.EqualTo(beforeShadow));
            Assert.That(Shader.IsKeywordEnabled("_ADDITIONAL_LIGHT_SHADOWS"),Is.EqualTo(beforeKeyword));
        }
        finally
        {
            feature?.Unbind();GraphicsSettings.renderPipelineAsset=oldPipeline;QualitySettings.renderPipeline=oldQuality;RenderSettings.sun=oldSun;
            Shader.SetGlobalVector("_MainLightShadowParams",oldShadow);if(oldKeyword)Shader.EnableKeyword("_ADDITIONAL_LIGHT_SHADOWS");else Shader.DisableKeyword("_ADDITIONAL_LIGHT_SHADOWS");
            for(int i=owned.Count-1;i>=0;i--){if(owned[i]is RenderTexture rt)rt.Release();if(owned[i]!=null)Object.DestroyImmediate(owned[i]);}
        }
    }
    static Color[] Read(RenderTexture target)
    {
        var previous=RenderTexture.active;var image=new Texture2D(target.width,target.height,TextureFormat.RGBAFloat,false,true);
        try{RenderTexture.active=target;image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply(false,false);return image.GetPixels();}
        finally{RenderTexture.active=previous;Object.DestroyImmediate(image);}
    }
}
