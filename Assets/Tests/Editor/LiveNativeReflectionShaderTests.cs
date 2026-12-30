using System;
using System.Collections.Generic;
using System.Linq;
using Gallop.Live;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

// SOURCE ONLY. Central runner executes native/D3D11 GPU comparisons after source freeze.
public sealed class LiveNativeReflectionShaderTests
{
    [TestCaseSource(typeof(LiveNativeReflectionShaderCensus),nameof(LiveNativeReflectionShaderCensus.Cases))]
    public void EveryPinnedReflectionPassLinksSourceAndPreservesNativeDefaultsTagsAndProperties(string identity)
    {
        using(var native=new LiveStageSourceShaderNativeReference())
        {
            var family=LiveNativeReflectionShaderCensus.Find(identity);var reference=native.Load(family);
            Assert.That(LiveNativeReflectionShaderLibrary.TryResolve(identity,out var source),Is.True);
            Assert.That(source,Is.Not.SameAs(reference));Assert.That(source.name,Is.EqualTo(LiveNativeReflectionShaderLibrary.SourcePrefix+identity));
            Assert.That(ShaderUtil.ShaderHasError(source),Is.False);
            Assert.That(source.passCount,Is.EqualTo(reference.passCount));Assert.That(source.GetPropertyCount(),Is.EqualTo(reference.GetPropertyCount()));
            var a=new Material(reference);var b=new Material(source);
            try
            {
                for(int i=0;i<reference.GetPropertyCount();i++)
                {
                    var name=reference.GetPropertyName(i);Assert.That(source.GetPropertyName(i),Is.EqualTo(name));
                    var type=reference.GetPropertyType(i);Assert.That(source.GetPropertyType(i),Is.EqualTo(type));
                    if(type==ShaderPropertyType.Texture)
                    {
                        Assert.That(b.GetTexture(name)?.name,Is.EqualTo(a.GetTexture(name)?.name));
                        Assert.That(b.GetTextureScale(name),Is.EqualTo(a.GetTextureScale(name)));Assert.That(b.GetTextureOffset(name),Is.EqualTo(a.GetTextureOffset(name)));
                    }
                    else if(type==ShaderPropertyType.Color || type==ShaderPropertyType.Vector)Assert.That(b.GetVector(name),Is.EqualTo(a.GetVector(name)));
                    else Assert.That(b.GetFloat(name),Is.EqualTo(a.GetFloat(name)));
                }
                for(int i=0;i<source.passCount;i++)
                {
                    Assert.That(b.GetPassName(i),Is.EqualTo(a.GetPassName(i)));
                    foreach(string tag in new[]{"LightMode","Queue","RenderType"})
                        Assert.That(source.FindPassTagValue(i,new ShaderTagId(tag)),Is.EqualTo(reference.FindPassTagValue(i,new ShaderTagId(tag))));
                }
            }
            finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
        }
    }
    [TestCaseSource(typeof(LiveNativeReflectionShaderCensus),nameof(LiveNativeReflectionShaderCensus.Cases))]
    public void EveryNativeReflectionKernelMatchesOnAsymmetricActualDepthStencilAndPaddedViewport(string identity)
    {
        using(var native=new LiveStageSourceShaderNativeReference())
        using(var fixture=new LiveStageSourceShaderGpuFixture())
        {
            var family=LiveNativeReflectionShaderCensus.Find(identity);
            var a=fixture.Material(native.Load(family));LiveNativeReflectionShaderLibrary.TryResolve(identity,out var shader);var b=fixture.Material(shader);
            fixture.Bind(a,family,0);fixture.Bind(b,family,0);
            var targetA=fixture.Target(61,79);var targetB=fixture.Target(61,79);var viewport=new Rect(7,9,39,53);
            foreach(var material in new[]{a,b})
            {
                if(material.HasProperty("_ReflectionRate"))material.SetFloat("_ReflectionRate",.67f);
                if(material.HasProperty("_WaveDiffusion"))material.SetFloat("_WaveDiffusion",.13f);
                if(material.HasProperty("_WaveDecline"))material.SetFloat("_WaveDecline",.94f);
                if(material.HasProperty("_BrushScale"))material.SetFloat("_BrushScale",.37f);
                if(identity==LiveNativeReflectionShaderLibrary.FastBlur)material.SetVector("_Parameter",new Vector4(1,-1,0,0));
                if(identity==LiveNativeReflectionShaderLibrary.SimplePaint)
                {
                    material.SetVector("_PaintUV",new Vector4(.39f,.61f,0,0));
                    material.SetVector("_ControlColor",new Vector4(.5f,.5f,.5f,1));
                }
            }
            for(int pass=0;pass<family.Passes.Length;pass++)
            {
                if((pass&1)==0){fixture.Render(targetA,viewport,a,pass,0,0);fixture.Render(targetB,viewport,b,pass,0,0);}
                else{fixture.Render(targetB,viewport,b,pass,0,0);fixture.Render(targetA,viewport,a,pass,0,0);}
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.Read(targetB.Color),fixture.Read(targetA.Color),.004f,identity+" pass"+pass);
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.Compose(targetB,viewport,true),fixture.Compose(targetA,viewport,true),.001f,identity+" depth"+pass);
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.ReadStencil(targetB,viewport),fixture.ReadStencil(targetA,viewport),0f,identity+" stencil"+pass);
                var control=fixture.Read(targetA.Color);fixture.Render(targetA,viewport,a,pass,0,0);
                LiveStageSourceShaderGpuFixture.AssertImage(fixture.Read(targetA.Color),control,.0002f,identity+" repeat noise");
            }
            fixture.Render(targetA,viewport,null,-1,0,0);
            var depth=fixture.Compose(targetA,viewport,true);
            Assert.That(depth.Max(c=>c.b)-depth.Min(c=>c.b),Is.GreaterThan(.005f),"Native reference comparison must have actual nonuniform depth.");
        }
    }
    [TestCase(false)]
    [TestCase(true)]
    public void DeferredMirrorRestoresWindingAndGlobalsBeforeNextCamera(bool incoming)
    {
        int invert = Shader.PropertyToID("_GlobalInvertCulling"), draw = Shader.PropertyToID("_DrawObjectPassData"), scale = Shader.PropertyToID("_ScaleBiasRt");
        bool oldCull = GL.invertCulling;
        float oldInvert = Shader.GetGlobalFloat(invert);
        Vector4 oldDraw = Shader.GetGlobalVector(draw), oldScale = Shader.GetGlobalVector(scale);
        try
        {
            GL.invertCulling = incoming;
            Shader.SetGlobalFloat(invert, .37f);
            Shader.SetGlobalVector(draw, Vector4.one);
            Shader.SetGlobalVector(scale, Vector4.zero);
            var state = new LiveNativeReflectionRenderState();
            using var cmd = new CommandBuffer();
            state.Begin(cmd);
            state.SetDraw(cmd, true, true);
            state.Restore(cmd);
            Graphics.ExecuteCommandBuffer(cmd);
            Assert.That(GL.invertCulling, Is.EqualTo(incoming));
            Assert.That(Shader.GetGlobalFloat(invert), Is.EqualTo(.37f));
            Assert.That(Shader.GetGlobalVector(draw), Is.EqualTo(Vector4.one));
            Assert.That(Shader.GetGlobalVector(scale), Is.EqualTo(Vector4.zero));
            cmd.Clear();
            state.Restore(cmd);
            Assert.That(cmd.sizeInBytes, Is.Zero);
        }
        finally
        {
            GL.invertCulling = oldCull;
            Shader.SetGlobalFloat(invert, oldInvert);
            Shader.SetGlobalVector(draw, oldDraw);
            Shader.SetGlobalVector(scale, oldScale);
        }
    }

    [Test]
    public void RenderGlobalScopeRestoresIncomingStateAndPreservesForeignWrites()
    {
        int invert=Shader.PropertyToID("_GlobalInvertCulling");int draw=Shader.PropertyToID("_DrawObjectPassData");
        float old=Shader.GetGlobalFloat(invert);Vector4 oldDraw=Shader.GetGlobalVector(draw);bool gl=GL.invertCulling;
        try
        {
            Shader.SetGlobalFloat(invert,.37f);Shader.SetGlobalVector(draw,new Vector4(4,3,2,1));
            var state=new LiveNativeReflectionRenderState();
            using(var cmd=new CommandBuffer())
            {state.Begin(cmd);state.SetDraw(cmd,true,false);Graphics.ExecuteCommandBuffer(cmd);cmd.Clear();state.Restore(cmd);Graphics.ExecuteCommandBuffer(cmd);}
            Assert.That(Shader.GetGlobalFloat(invert),Is.EqualTo(.37f));Assert.That(Shader.GetGlobalVector(draw),Is.EqualTo(new Vector4(4,3,2,1)));
            state=new LiveNativeReflectionRenderState();
            using(var cmd=new CommandBuffer())
            {
                state.Begin(cmd);state.SetDraw(cmd,false,true);Graphics.ExecuteCommandBuffer(cmd);cmd.Clear();
                Shader.SetGlobalFloat(invert,.83f);Shader.SetGlobalVector(draw,Vector4.one*7);
                state.Restore(cmd);Graphics.ExecuteCommandBuffer(cmd);
            }
            Assert.That(Shader.GetGlobalFloat(invert),Is.EqualTo(.83f));Assert.That(Shader.GetGlobalVector(draw),Is.EqualTo(Vector4.one*7));
        }
        finally{Shader.SetGlobalFloat(invert,old);Shader.SetGlobalVector(draw,oldDraw);GL.invertCulling=gl;}
    }
}
