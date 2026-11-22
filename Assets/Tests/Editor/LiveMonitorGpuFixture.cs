using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Shared by the monitor-owned tests only. No checked-in pipeline/scene/settings assets change.
internal sealed class LiveMonitorGpuFixture : IDisposable
{
    private readonly RenderPipelineAsset previousDefault = GraphicsSettings.defaultRenderPipeline;
    private readonly RenderPipelineAsset previousQuality = QualitySettings.renderPipeline;
    private readonly List<Object> objects = new List<Object>();
    public readonly Scene Scene;
    public UniversalRenderPipelineAsset Pipeline { get; private set; }
    public T Own<T>(T value) where T : Object { value.hideFlags = HideFlags.HideAndDontSave; objects.Add(value); return value; }
    public LiveMonitorGpuFixture(params ScriptableRendererFeature[] features)
    {
        RequireGpu(); Scene = EditorSceneManager.NewPreviewScene();
        try
        {
            var template = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            Assert.That(template, Is.Not.Null, "Monitor camera contracts require URP14.");
            var field = typeof(UniversalRenderPipelineAsset).GetField("m_RendererDataList", BindingFlags.NonPublic | BindingFlags.Instance);
            var source = ((ScriptableRendererData[])field.GetValue(template)).OfType<UniversalRendererData>().First();
            var data = Own(Object.Instantiate(source)); data.rendererFeatures.Clear(); data.intermediateTextureMode = IntermediateTextureMode.Always;
            foreach (var feature in features) { Own(feature); data.rendererFeatures.Add(feature); }
            Pipeline = Own(Object.Instantiate(template));
            typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(Pipeline,null);
            field.SetValue(Pipeline,new ScriptableRendererData[]{data});
            typeof(UniversalRenderPipelineAsset).GetField("m_DefaultRendererIndex", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(Pipeline,0);
            Pipeline.renderScale = 1; Pipeline.msaaSampleCount = 1;
            GraphicsSettings.defaultRenderPipeline = Pipeline; QualitySettings.renderPipeline = Pipeline;
        }
        catch { Dispose(); throw; }
    }
    public static void RequireGpu()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat))
            Assert.Ignore("GPU required; this skip is not fidelity acceptance.");
    }
    public GameObject GameObject(string name)
    {
        var value = Own(new GameObject(name)); SceneManager.MoveGameObjectToScene(value,Scene); return value;
    }
    public Camera Camera(string name)
    {
        var camera = GameObject(name).AddComponent<Camera>(); camera.enabled = false;
        camera.scene = Scene; camera.overrideSceneCullingMask = EditorSceneManager.GetSceneCullingMask(Scene);
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Color.black;
        camera.allowHDR = true; camera.allowMSAA = false; camera.nearClipPlane = .1f; camera.farClipPlane = 20;
        camera.orthographic = true; camera.orthographicSize = 1;
        var extra = camera.GetUniversalAdditionalCameraData(); extra.SetRenderer(0); extra.renderPostProcessing = false; extra.requiresDepthTexture = true;
        return camera;
    }
    public Renderer Quad(Material material, Vector3 center, Vector2 size)
    {
        var go = GameObject("asymmetric depth plane"); go.transform.position = center;
        var mesh = Own(new Mesh());
        mesh.vertices = new[]{new Vector3(-size.x/2,-size.y/2,0),new Vector3(-size.x/2,size.y/2,0),new Vector3(size.x/2,size.y/2,0),new Vector3(size.x/2,-size.y/2,0)};
        mesh.uv = new[]{Vector2.zero,Vector2.up,Vector2.one,Vector2.right};
        mesh.triangles = new[]{0,1,2,0,2,3}; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = go.AddComponent<MeshRenderer>(); renderer.sharedMaterial = material; return renderer;
    }
    public Texture2D Pattern(int width = 16, int height = 16)
    {
        var texture = Own(new Texture2D(width,height,TextureFormat.RGBAFloat,false,true));
        texture.filterMode = FilterMode.Point; texture.wrapMode = TextureWrapMode.Clamp;
        var colors = new Color[width*height];
        for (int y=0;y<height;y++) for(int x=0;x<width;x++)
            colors[y*width+x] = new Color((x+.5f)/width,(y+.5f)/height,((x*3+y*5)%11)/12f,.2f+.6f*(x+1f)/width);
        texture.SetPixels(colors);texture.Apply(false);return texture;
    }
    public Material MonitorMaterial(Texture texture)
    {
        var material = Own(new Material(Shader.Find("UmaViewer/Live/Monitor")));
        material.mainTexture = texture; material.SetVector("_UVAdjust",new Vector4(1,1,0,0));
        material.SetColor("_ColorFade",new Color(.1f,.2f,.3f,1)); material.SetColor("_BaseColor",Color.clear); material.SetFloat("_Alpha",0);
        return material;
    }
    public RenderTexture Target(int width,int height,int depth = 24)
    {
        var target = Own(new RenderTexture(width,height,depth,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear));
        Assert.That(target.Create(),Is.True);return target;
    }
    public Color[] Render(Camera camera,RenderTexture target)
    {
        var request = new UniversalRenderPipeline.SingleCameraRequest {destination=target};
        Assert.That(RenderPipeline.SupportsRenderRequest(camera,request),Is.True);
        RenderPipeline.SubmitRenderRequest(camera,request);return Read(target);
    }
    public static Color[] Read(RenderTexture target)
    {
        var previous = RenderTexture.active;var read = new Texture2D(target.width,target.height,TextureFormat.RGBAFloat,false,true);
        try {RenderTexture.active=target;read.ReadPixels(new Rect(0,0,target.width,target.height),0,0);read.Apply(false);return read.GetPixels();}
        finally{RenderTexture.active=previous;Object.DestroyImmediate(read);}
    }
    public static void AssertImages(Color[] actual,Color[] expected,float tolerance,bool alpha=true)
    {
        Assert.That(actual.Length,Is.EqualTo(expected.Length));
        float worst=0;int location=0,channel=0;
        for(int i=0;i<actual.Length;i++)for(int c=0;c<(alpha?4:3);c++)
        {float difference=Mathf.Abs(actual[i][c]-expected[i][c]);if(difference>worst){worst=difference;location=i;channel=c;}}
        Assert.That(worst,Is.LessThanOrEqualTo(tolerance),"maximum error at pixel "+location+" channel "+channel);
    }
    public void RecreateRenderer()
        => typeof(UniversalRenderPipelineAsset).GetMethod("DestroyRenderers",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(Pipeline,null);
    public void Dispose()
    {
        GraphicsSettings.defaultRenderPipeline=previousDefault;QualitySettings.renderPipeline=previousQuality;
        for(int i=objects.Count-1;i>=0;i--)
        {if(objects[i] is RenderTexture target)target.Release();if(objects[i]!=null)Object.DestroyImmediate(objects[i]);}
        objects.Clear();if(Scene.IsValid())EditorSceneManager.ClosePreviewScene(Scene);
    }
}
