using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// Native-reference suite: every authored pass and keyword mode is drawn against the installed
// October shader, not against another copy of the port arithmetic. No fixture shader substitutes.
public sealed class LiveMultiCameraNativePostGpuTests
{
    [Test]
    public void EveryNativePassAndKeywordMatchesAsymmetricColorAndRealDepth()
    {
        RequireGpu();
        using (var f = new Fixture())
        {
            string path = System.Environment.GetEnvironmentVariable("UMAVIEWER_NATIVE_POST_SHADER_BUNDLE");
            if (string.IsNullOrEmpty(path)) path = "D:/il2cppdumper/_dump_oct/shaders/shader_dec.bundle";
            Assert.That(System.IO.File.Exists(path), Is.True, "Native shader reference is required, not skipped.");
            AssetBundle bundle = AssetBundle.LoadFromFile(path);
            Assert.That(bundle, Is.Not.Null);
            try
            {
                var nativeShaders = bundle.LoadAllAssets<Shader>();
                foreach (string family in LiveNativePostRenderer.ShaderFamilies)
                {
                    var reference = Array.Find(nativeShaders, s => s.name.EndsWith("/" + family, StringComparison.Ordinal));
                    Assert.That(reference, Is.Not.Null, family);
                    var port = LiveNativePostRenderer.LoadShader(family); Assert.That(port, Is.Not.Null, family);
                    foreach (int mode in FilmModes(family))
                    foreach (int blend in BlendModes(family))
                    foreach (int flags in FlagModes(family))
                    {
                        string keywords = Keywords(family, mode, blend, flags);
                        var n = f.Material(reference, keywords); var p = f.Material(port, keywords);
                        Assert.That(p.passCount, Is.EqualTo(n.passCount), family);
                        for (int pass = 0; pass < n.passCount; pass++)
                        {
                            f.BindAll(n, false, family); f.BindAll(p, true, family);
                            f.DrawNative(n, pass, f.Reference);
                            f.DrawPort(p, pass, f.Port);
                            // Compare the whole image, including alpha, after asymmetric real-depth draws.
                            AssertImages(f.Read(f.Port), f.Read(f.Reference), .003f, family + "/" + pass + "/" + keywords);
                        }
                        Object.DestroyImmediate(n); Object.DestroyImmediate(p);
                    }
                }
            }
            finally { bundle.Unload(false); }
        }
    }

    [Test]
    public void CombinedDrawModesUseCameraLocalTargetsAndNativeOrderAcrossReverseCameraExecution()
    {
        RequireGpu();
        using (var f = new Fixture())
        {
            var q = new LivePostQuality(LiveGraphics3DQuality.Normal, false, true, true, true, true, true, true, true, true);
            var a = new LiveCameraPostState(LivePostCameraRole.Main, -1, q); var b = new LiveCameraPostState(LivePostCameraRole.Inset, 0, q);
            using (var ra = new LiveNativePostRenderer(a))
            using (var rb = new LiveNativePostRenderer(b))
            {
                foreach (LivePostDrawType draw in Enum.GetValues(typeof(LivePostDrawType)))
                foreach (LiveDofBlurType blur in Enum.GetValues(typeof(LiveDofBlurType)))
                {
                    Configure(a, draw, blur); Configure(b, draw, blur); b.Bloom.intensity = a.Bloom.intensity * .5f;
                    var source = new LivePostTarget(f.Color, f.PaddedViewport);
                    using (var cmd = new CommandBuffer())
                    {
                        ra.Render(cmd, f.CameraA, source, new LivePostTarget(f.Port), new LivePostTarget(f.Depth, f.PaddedViewport));
                        rb.Render(cmd, f.CameraB, source, new LivePostTarget(f.Second), new LivePostTarget(f.Depth, f.PaddedViewport));
                        Graphics.ExecuteCommandBuffer(cmd);
                    }
                    var expectedA = f.Read(f.Port); var expectedB = f.Read(f.Second);
                    using (var cmd = new CommandBuffer())
                    {
                        rb.Render(cmd, f.CameraB, source, new LivePostTarget(f.Second), new LivePostTarget(f.Depth, f.PaddedViewport));
                        ra.Render(cmd, f.CameraA, source, new LivePostTarget(f.Port), new LivePostTarget(f.Depth, f.PaddedViewport));
                        Graphics.ExecuteCommandBuffer(cmd);
                    }
                    AssertImages(f.Read(f.Port), expectedA, .00001f, draw + "/A");
                    AssertImages(f.Read(f.Second), expectedB, .00001f, draw + "/B");
                    Assert.That(a.DrawType, Is.EqualTo(draw));
                    Assert.That(ra.AllocatedTargetCount, Is.LessThan(24), "Allocate only used native scratch, not eight whole pyramids.");
                    a.InvalidateHistory(); b.InvalidateHistory();
                }
                Configure(a, LivePostDrawType.Bloom, LiveDofBlurType.Mixed);
                a.Tilt = new LivePostTilt { Mode = TiltShiftMode.Iris, Quality = TiltShiftQuality.Normal, MaxBlurSize = 2, BlurArea = 1, Downsample = 1 };
                a.Radial = new LivePostRadial { Type = MoveBlurType.Circle, Downsample = 3, Iteration = 2, EndArea = 1, Power = .7f, EllipseDirection = Vector2.one };
                int before = 0; ra.PreScreenMakeup = (_, camera, target) => { Assert.That(camera, Is.SameAs(f.CameraA)); before++; };
                using (var cmd = new CommandBuffer()) { ra.Render(cmd, f.CameraA, new LivePostTarget(f.Color, f.PaddedViewport), new LivePostTarget(f.Port), new LivePostTarget(f.Depth, f.PaddedViewport)); Graphics.ExecuteCommandBuffer(cmd); }
                Assert.That(before, Is.EqualTo(1));
                int tilt = ra.LastDraws.FindIndex(s => s.StartsWith("TiltShift")); int radial = ra.LastDraws.FindIndex(s => s.StartsWith("Radial"));
                Assert.That(tilt, Is.GreaterThanOrEqualTo(0)); Assert.That(radial, Is.GreaterThan(tilt));
                ra.Dispose(); rb.Dispose(); Assert.That(ra.AllocatedTargetCount, Is.Zero); Assert.That(rb.MaterialCount, Is.Zero);
            }
        }
    }
    private static void Configure(LiveCameraPostState s, LivePostDrawType draw, LiveDofBlurType blur)
    {
        s.Dof = LivePostDof.NativeDefault(); s.Dof.FocalType = LiveDofFocalType.Point; s.Dof.FocalPoint = 21;
        s.Dof.FocalSize = 4; s.Dof.Smoothness = .5f; s.Dof.BlurType = blur; s.Dof.Quality = LiveDofQuality.BackgroundAndForeground;
        s.Dof.ForegroundSize = .3f; s.Dof.BallIntensity = .7f; s.Dof.BallPower = .3f; s.Dof.BallThreshold = .3f;
        s.Dof.Enabled = draw == LivePostDrawType.Dof || draw == LivePostDrawType.DofBloom || draw == LivePostDrawType.DiffusionDofBloom || draw == LivePostDrawType.OldDof || draw == LivePostDrawType.OldDofFastBloom;
        s.Dof.OldDof = draw == LivePostDrawType.OldDof || draw == LivePostDrawType.OldDofFastBloom;
        s.Bloom = LiveMultiCameraBloomEvaluator.NativeDefault(); s.Bloom.bloomDofWeight = .6f;
        s.Bloom.IsEnableBloom = draw == LivePostDrawType.Bloom || draw == LivePostDrawType.DiffusionBloom || draw == LivePostDrawType.DofBloom || draw == LivePostDrawType.DiffusionDofBloom || draw == LivePostDrawType.OldDofFastBloom;
        s.Bloom.isEnabledDiffusion = draw == LivePostDrawType.DiffusionBloom || draw == LivePostDrawType.DiffusionDofBloom;
        Array.Clear(s.Films, 0, s.Films.Length);
        if (draw == LivePostDrawType.OverlayOnly) s.Films[1] = new LivePostFilm { Value = new PostFilmUpdateInfo { filmMode = PostFilmMode.Add, filmPower = .4f, color0 = new Color(.13f,.4f,.7f,.6f), color1=Color.red,color2=Color.blue,color3=Color.green, FilmScale = Vector2.one } };
    }
    private static int[] FilmModes(string f) => f.StartsWith("Post") ? new[] { 1,2,3,4,5,6,7,8,9 } : new[] { 0 };
    private static int[] BlendModes(string f) => f.StartsWith("Post") ? new[] { -1,0,1,2,3 } : new[] { 0 };
    private static int[] FlagModes(string f) => f == "RadialBlur" ? new[] {0,1,2,3} : f == "ColorCorrectionCurvesSimple" ? new[] {0,1} : new[] {0};
    private static string Keywords(string family, int mode, int blend, int flags)
    {
        if (family == "RadialBlur") return ((flags & 1) != 0 ? "ENABLE_DEPTH " : "") + ((flags & 2) != 0 ? "ENABLE_DEPTH_CANCEL_RECT" : "");
        if (family == "ColorCorrectionCurvesSimple") return flags == 0 ? "MASK_RECTANGLE" : "MASK_VIGNETTE";
        if (!family.StartsWith("Post")) return "";
        return LiveNativePostRenderer.FilmKeywords(new LivePostFilm { Value = new PostFilmUpdateInfo { filmMode = (PostFilmMode)mode,
            layerMode = blend < 0 ? LiveTimelineKeyPostFilmData.LayerMode.Color : LiveTimelineKeyPostFilmData.LayerMode.UVMovie }, ColorBlend = (LiveTimelineKeyPostFilmData.ColorBlend)Math.Max(blend,0) });
    }
    private static void RequireGpu() { Assert.That(SystemInfo.graphicsDeviceType, Is.Not.EqualTo(GraphicsDeviceType.Null), "Native GPU contract requires a GPU."); }
    private static void AssertImages(Color[] actual, Color[] expected, float tolerance, string context)
    {
        Assert.That(actual.Length, Is.EqualTo(expected.Length)); float error = 0;
        for (int i=0;i<actual.Length;i++) for(int c=0;c<4;c++)
        {
            Assert.That(float.IsNaN(actual[i][c]) || float.IsInfinity(actual[i][c]), Is.False, context+" non-finite pixel");
            error = Mathf.Max(error, Mathf.Abs(actual[i][c]-expected[i][c]));
        }
        Assert.That(error, Is.LessThanOrEqualTo(tolerance), context+" max RGBA error");
    }
    private sealed class Fixture : IDisposable
    {
        public readonly RectInt PaddedViewport = new RectInt(5, 7, 37, 53);
        public readonly Camera CameraA, CameraB;
        public readonly RenderTexture Color, Depth, Reference, Port, Second;
        private readonly List<Object> _objects = new List<Object>();
        private readonly Texture2D _pattern;
        public Fixture()
        {
            CameraA = Own(new GameObject("Native post camera A",typeof(Camera))).GetComponent<Camera>(); CameraB = Own(new GameObject("Native post camera B",typeof(Camera))).GetComponent<Camera>();
            foreach(var c in new[]{CameraA,CameraB}) { c.enabled=false;c.nearClipPlane=1;c.farClipPlane=101;c.aspect=37f/53;c.transform.SetPositionAndRotation(new Vector3(3,5,-11),Quaternion.Euler(9,17,0)); }
            Color = Target(47,67,0); Depth = Own(new RenderTexture(47,67,24,RenderTextureFormat.Depth)); Assert.That(Depth.Create(),Is.True);
            Reference = Target(37,53,0); Port=Target(37,53,0); Second=Target(37,53,0);
            _pattern=Own(new Texture2D(47,67,TextureFormat.RGBAFloat,false,true)); var pixels=new Color[47*67];
            for(int y=0;y<67;y++)for(int x=0;x<47;x++)pixels[y*47+x]=new Color(.03f+.61f*x/47,.07f+.57f*y/67,((x+2*y)%5)*.16f,.4f+.3f*y/67);
            _pattern.SetPixels(pixels);_pattern.Apply();_pattern.wrapMode=TextureWrapMode.Clamp;_pattern.filterMode=FilterMode.Bilinear;
            var shader=Shader.Find("Hidden/Gallop/Tests/LivePostAsymmetricDepth");Assert.That(shader,Is.Not.Null);var mat=Own(new Material(shader));
            using(var cmd=new CommandBuffer())
            {
                cmd.SetRenderTarget(new RenderTargetIdentifier(Color),new RenderTargetIdentifier(Depth));cmd.ClearRenderTarget(true,true,UnityEngine.Color.magenta);
                cmd.SetViewport(new Rect(PaddedViewport.x,PaddedViewport.y,PaddedViewport.width,PaddedViewport.height));
                var props=new MaterialPropertyBlock();props.SetVector("_ZBufferParams",LiveNativePostParameters.ZBuffer(CameraA));
                CoreUtils.DrawFullScreen(cmd,mat,props,0);Graphics.ExecuteCommandBuffer(cmd);
            }
        }
        private T Own<T>(T o) where T:Object {_objects.Add(o);o.hideFlags=HideFlags.HideAndDontSave;return o;}
        public RenderTexture Target(int w,int h,int depth) {var r=Own(new RenderTexture(w,h,depth,RenderTextureFormat.ARGBFloat,RenderTextureReadWrite.Linear));Assert.That(r.Create(),Is.True);r.filterMode=FilterMode.Bilinear;r.wrapMode=TextureWrapMode.Clamp;return r;}
        public Material Material(Shader s,string keywords) {var m=new Material(s);foreach(string k in keywords.Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries))m.EnableKeyword(k);return m;}
        public void BindAll(Material m,bool port,string family)
        {
            var values=new Dictionary<string,Vector4>
            {
                ["_MainTex_TexelSize"]=new Vector4(1f/37,1f/53,37,53),["_GlobalMipBias"]=Vector4.zero,["_ZBufferParams"]=LiveNativePostParameters.ZBuffer(CameraA),
                ["_DimmerColor"]=new Vector4(.83f,.91f,.77f,1),["_Parameter"]=new Vector4(.006f,.011f,.23f,.64f),["_PixelSize"]=new Vector4(.012f,.009f,0,0),
                ["_CurveParams"]=new Vector4(7.3f,7.3f,.23f,.19f),["_InvRenderTargetSize"]=new Vector4(1f/37,1f/53,0,0),["offsets"]=new Vector4(.013f,.017f,0,0),
                ["_MaxCoC"]=new Vector4(.04f,0,0,0),["_Aspect"]=new Vector4(53f/37,0,0,0),["_dofForegroundSize"]=new Vector4(.4f,0,0,0),
                ["_bloomDofWeight"]=new Vector4(.7f,0,0,0),["_BloomIsScreenBlend"]=new Vector4(.37f,0,0,0),["_ColorParam"]=new Vector4(.91f,.7f,1.13f,.19f),
                ["_PostFilmPower"]=new Vector4(.61f,0,0,0),["_DepthPower"]=new Vector4(.67f,0,0,0),["_DepthClip"]=new Vector4(.27f,0,0,0),
                ["_PostFilmOffsetParam"]=new Vector4(.09f,-.13f,0,0),["_PostFilmOptionParam"]=new Vector4(.71f,.4f,.2f,.1f),
                ["_PostFilmRollParameter"]=new Vector4(.6f,.8f,37f/53,0),["_PostFilmScaleParameter"]=new Vector4(.7f,1.3f,1,1),
                ["_PostFilmColor0"]=new Vector4(.17f,.71f,.31f,.73f),["_PostFilmColor1"]=new Vector4(.81f,.11f,.41f,.23f),
                ["_PostFilmColor2"]=new Vector4(.37f,.19f,.91f,.47f),["_PostFilmColor3"]=new Vector4(.67f,.51f,.07f,.89f),
                ["_PostFilmIsAlphaMasking"]=Vector4.one,["_PostFilmIsUVMovieNoScale"]=Vector4.one,["_movieScale"]=new Vector4(.6f,.7f,0,0),["_movieOffset"]=new Vector4(.1f,.2f,0,0),["_colorBlendFactor"]=new Vector4(.41f,0,0,0),
                ["_BlurPower"]=new Vector4(.9f,0,0,0),["_BlurStartArea"]=new Vector4(.1f,0,0,0),["_BlurEndArea"]=new Vector4(.7f,0,0,0),["_BlurParam"]=new Vector4(.43f,.61f,.7f,1.1f),["_BlurParamEx"]=new Vector4(.8f,.6f,0,0),
                ["_DepthPowerFront"]=new Vector4(.1f,0,0,0),["_DepthPowerBack"]=new Vector4(.7f,0,0,0),["_DepthCancelRect"]=new Vector4(.1f,.2f,.7f,.8f),["_DepthCancelBlendLength"]=new Vector4(.13f,0,0,0),
                ["_BlurSize"]=new Vector4(3,0,0,0),["_BlurArea"]=new Vector4(1.2f,0,0,0),["_Params"]=new Vector4(.1f,-.2f,.6f,.8f),["_Saturation"]=new Vector4(.83f,0,0,0),
                ["selColor"]=new Vector4(.2f,.4f,.6f,1),["targetColor"]=new Vector4(.7f,.1f,.3f,1),["_ForegroundBlurExtrude"]=new Vector4(1.15f,0,0,0)
            };
            foreach (string n in new[] { "unity_CameraProjection", "glstate_matrix_projection", "_NowView", "_OldView", "_InverseView" })
                m.SetMatrix(port ? LiveNativePostParameters.Uniform(n) : n, Matrix4x4.identity);
            BindNativeProperties(m, port, values);
            int shaderPropertyCount = m.shader.GetPropertyCount();
            for (int property = 0; property < shaderPropertyCount; property++)
            {
                string name = m.shader.GetPropertyName(property);
                if (values.TryGetValue(name, out var value))
                {
                    var type = m.shader.GetPropertyType(property);
                    if (type == ShaderPropertyType.Float || type == ShaderPropertyType.Range) m.SetFloat(name, value.x);
                }
            }
            foreach(string n in new[]{"_MainTex","_Bloom","_TapLowBackground","_TapLowForeground","_TapHigh","_TapLow","_TapMedium","_MaskTex","_EmissiveTex","_RgbTex","_RgbDepthTex","_ZCurve","_texMovie","_texMovieMask","_BlurTex","_Blurred","_MaskTexture","_TransmittedMaskTex"})
            {
                string id=port?LiveNativePostParameters.Uniform(n):n;m.SetTexture(id,_pattern);
                if(port){m.SetVector(id+"_LiveST",new Vector4(1,1,0,0));m.SetVector(id+"_LiveTexel",Vector4.zero);}
            }
            m.SetTexture(port?"N_CameraDepthTexture":"_CameraDepthTexture",Depth);
            if(port){m.SetVector("N_CameraDepthTexture_LiveST",new Vector4(1,1,0,0));m.SetVector("N_CameraDepthTexture_LiveTexel",Vector4.zero);}
        }
        private static void BindNativeProperties(Material material, bool port, Dictionary<string, Vector4> values)
        {
            var scalar = new HashSet<string> { "_MaxCoC", "_Aspect", "_dofForegroundSize", "_bloomDofWeight", "_BloomIsScreenBlend",
                "_PostFilmPower", "_DepthPower", "_DepthClip", "_PostFilmIsAlphaMasking", "_PostFilmIsUVMovieNoScale", "_colorBlendFactor",
                "_BlurPower", "_BlurStartArea", "_BlurEndArea", "_DepthPowerFront", "_DepthPowerBack", "_DepthCancelBlendLength",
                "_BlurSize", "_BlurArea", "_Saturation", "_ForegroundBlurExtrude" };
            foreach (var v in values)
            {
                if (port) material.SetVector(LiveNativePostParameters.Uniform(v.Key), v.Value);
                else if (scalar.Contains(v.Key)) material.SetFloat(v.Key, v.Value.x);
                else material.SetVector(v.Key, v.Value);
            }
        }
        public void DrawPort(Material m,int pass,RenderTexture target)
        {using(var cmd=new CommandBuffer()){cmd.SetRenderTarget(target);cmd.ClearRenderTarget(false,true,new Color(.11f,.19f,.31f,.43f));cmd.SetViewport(new Rect(0,0,target.width,target.height));CoreUtils.DrawFullScreen(cmd,m,null,pass);Graphics.ExecuteCommandBuffer(cmd);}}
        public void DrawNative(Material m,int pass,RenderTexture target)
        {var previous=RenderTexture.active;RenderTexture.active=target;GL.Clear(false,true,new Color(.11f,.19f,.31f,.43f));Graphics.Blit(_pattern,target,m,pass);RenderTexture.active=previous;}
        public Color[] Read(RenderTexture target)
        {var previous=RenderTexture.active;var t=new Texture2D(target.width,target.height,TextureFormat.RGBAFloat,false,true);try{RenderTexture.active=target;t.ReadPixels(new Rect(0,0,target.width,target.height),0,0);t.Apply();return t.GetPixels();}finally{RenderTexture.active=previous;Object.DestroyImmediate(t);}}
        public void Dispose(){for(int i=_objects.Count-1;i>=0;i--){if(_objects[i] is RenderTexture rt)rt.Release();if(_objects[i]!=null)Object.DestroyImmediate(_objects[i]);}_objects.Clear();}
    }
}
