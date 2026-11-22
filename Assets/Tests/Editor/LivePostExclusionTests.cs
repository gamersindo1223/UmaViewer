using System;
using System.Reflection;
using Gallop.Live;
using Gallop.RenderPipeline;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;

public sealed class LivePostExclusionTests
{
    [Test]
    public void NativeCharacterShadowSelectionIsNotAGenericUnionMask()
    {
        Assert.That(LivePostExclusionPlan.ComposeEvent,Is.EqualTo(250));Assert.That(LivePostExclusionPlan.RestoreEvent,Is.EqualTo(498));
        Assert.That(LivePostExclusionPlan.HideModel(1,0,0),Is.False,"October Hide0x558CD04 occurs inside selected-shadow branch.");
        Assert.That(LivePostExclusionPlan.HideModel(1,1,0),Is.True);Assert.That(LivePostExclusionPlan.HideShadow(1,0),Is.True);
        Assert.That(LivePostExclusionPlan.ForegroundModel(1,0),Is.True);Assert.That(LivePostExclusionPlan.ForegroundShadow(1,0),Is.True);
        Assert.That(LivePostExclusionPlan.Flag(0x80000000u,31),Is.True);Assert.That(LivePostExclusionPlan.Flag(1,32),Is.False);
        Assert.That(LivePostExclusionPlan.NativeActorSlots,Is.EqualTo(20));
    }
    [Test]
    public void PerCameraCompositionReceiptRejectsOtherFrameGenerationAndSelection()
    {
        var a=new GameObject("ExclusionA",typeof(Camera));var b=new GameObject("ExclusionB",typeof(Camera));
        try
        {
            var quality=new LivePostQuality(LiveGraphics3DQuality.Normal,false,false,false,false,false,false,false,false,true);
            var pa=new LiveCameraPostState(LivePostCameraRole.Main,-1,quality);var pb=new LiveCameraPostState(LivePostCameraRole.Main,-1,quality);
            var receipt=new LivePostExclusionState(a.GetComponent<Camera>(),pa);
            typeof(LivePostExclusionState).GetProperty("Enabled").SetValue(receipt,true);
            typeof(LivePostExclusionState).GetMethod("MarkRecorded",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(receipt,new object[]{7});
            Assert.That(receipt.IsRecorded(7),Is.True);Assert.That(receipt.IsRecorded(8),Is.False);
            pa.PreColorCorrection.ExcludeCharacters=2;Assert.That(receipt.IsRecorded(7),Is.False);
            pa.PreColorCorrection.ExcludeCharacters=0;pa.InvalidateHistory();Assert.That(receipt.IsRecorded(7),Is.False);
            using(var renderer=new LiveNativePostRenderer(pb))Assert.Throws<ArgumentException>(()=>renderer.BindExclusion(receipt));
        }
        finally{Object.DestroyImmediate(a);Object.DestroyImmediate(b);}
    }
    [Test]
    public void ProviderReadsCurrentOutfitInsteadOfCachingOldRendererArray()
    {
        var first=new GameObject("First",typeof(MeshRenderer));var second=new GameObject("Second",typeof(MeshRenderer));
        try
        {
            Renderer[] current={first.GetComponent<Renderer>()};
            var provider=new LivePostExclusionActors(()=>1,_=>current,_=>Array.Empty<Renderer>());
            Assert.That(provider.Models(0)[0],Is.SameAs(current[0]));current=new[]{second.GetComponent<Renderer>()};
            Assert.That(provider.Models(0)[0],Is.SameAs(second.GetComponent<Renderer>()));Assert.That(provider.Shadows(0),Is.Empty);
        }
        finally{Object.DestroyImmediate(first);Object.DestroyImmediate(second);}
    }
    [Test]
    public void OwnedLayerLeaseRestoresExactValuesAndPreservesInterveningOwnerWrite()
    {
        var go=new GameObject("Layer lease",typeof(MeshRenderer));go.layer=11;
        try
        {
            var type=typeof(LivePostExclusionPlan).Assembly.GetType("Gallop.RenderPipeline.LivePostExclusionLayerLease",true);
            var lease=(IDisposable)Activator.CreateInstance(type,true);var set=type.GetMethod("Set");
            set.Invoke(lease,new object[]{new[]{go.GetComponent<Renderer>()},13});Assert.That(go.layer,Is.EqualTo(13));lease.Dispose();Assert.That(go.layer,Is.EqualTo(11));
            lease=(IDisposable)Activator.CreateInstance(type,true);set.Invoke(lease,new object[]{new[]{go.GetComponent<Renderer>()},13});
            go.layer=15;lease.Dispose();Assert.That(go.layer,Is.EqualTo(15));
        }
        finally{Object.DestroyImmediate(go);}
    }
}
