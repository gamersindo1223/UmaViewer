using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.Live.Cutt;
using NUnit.Framework;
using UnityEngine;
using Object=UnityEngine.Object;

public sealed class LiveMonitorExplicitSetupTests
{
    sealed class RendererOwner:ILiveMonitorRenderSourceOwner
    {
        public bool Throw,Disposed;
        public IDisposable Attach(Camera camera,LiveMonitorSession session)
        {if(Throw)throw new InvalidOperationException("provider failed");return new Lease(this);}
        sealed class Lease:IDisposable
        {readonly RendererOwner owner;public Lease(RendererOwner owner){this.owner=owner;}public void Dispose(){owner.Disposed=true;}}
    }
    [Test]
    public void MissingProviderRejectsBeforeAnySessionOrSourceMutation()
    {
        var root=new GameObject("explicit monitor");var output=new GameObject("output");
        var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();var data=ScriptableObject.CreateInstance<LiveTimelineData>();
        try
        {
            var control=root.AddComponent<LiveTimelineControl>();control.data=data;data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};
            var request=new LiveMonitorExplicitSetupRequest(control.MonitorSources,null,new Vector2Int(128,72),true,true,output.AddComponent<Camera>(),null,TimelinePlayerMode.Default);
            Assert.Throws<InvalidOperationException>(()=>LiveMonitorExplicitSetup.Attach(control,request));
            Assert.That(control.MonitorSession,Is.Null);Assert.That(control.MonitorSources.MonitorTextures,Is.Null);Assert.That(root.transform.childCount,Is.Zero);
        }
        finally{Object.DestroyImmediate(root);Object.DestroyImmediate(output);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);}
    }
    [Test]
    public void ExplicitProviderConnectsAndIdempotentTeardownRestoresOwnership()
    {
        var root=new GameObject("explicit monitor");var output=new GameObject("output");
        var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();var data=ScriptableObject.CreateInstance<LiveTimelineData>();
        IDisposable lease=null;
        try
        {
            var control=root.AddComponent<LiveTimelineControl>();control.data=data;data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};
            var owner=new RendererOwner();var camera=output.AddComponent<Camera>();
            var request=new LiveMonitorExplicitSetupRequest(control.MonitorSources,null,new Vector2Int(128,72),true,true,camera,owner,TimelinePlayerMode.Default);
            lease=LiveMonitorExplicitSetup.Attach(control,request);
            Assert.That(control.MonitorSession,Is.Not.Null);Assert.That(LiveMonitorCaptureHooks.NeedsMainCapture(camera),Is.True);
            lease.Dispose();lease.Dispose();
            Assert.That(owner.Disposed,Is.True);Assert.That(control.MonitorSession,Is.Null);
            Assert.That(control.MonitorSources.MonitorTextures,Is.Null);Assert.That(LiveMonitorCaptureHooks.NeedsMainCapture(camera),Is.False);
        }
        finally{lease?.Dispose();Object.DestroyImmediate(root);Object.DestroyImmediate(output);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);}
    }
    [Test]
    public void RendererProviderFailureRollsBackConstructedSession()
    {
        var root=new GameObject("explicit monitor");var output=new GameObject("output");
        var sheet=ScriptableObject.CreateInstance<LiveTimelineWorkSheet>();var data=ScriptableObject.CreateInstance<LiveTimelineData>();
        try
        {
            var control=root.AddComponent<LiveTimelineControl>();control.data=data;data.worksheetList=new List<LiveTimelineWorkSheet>{sheet};
            var request=new LiveMonitorExplicitSetupRequest(control.MonitorSources,null,new Vector2Int(128,72),true,true,output.AddComponent<Camera>(),new RendererOwner{Throw=true},TimelinePlayerMode.Default);
            Assert.Throws<InvalidOperationException>(()=>LiveMonitorExplicitSetup.Attach(control,request));
            Assert.That(control.MonitorSession,Is.Null);Assert.That(control.MonitorSources.MonitorTextures,Is.Null);Assert.That(root.transform.childCount,Is.Zero);
        }
        finally{Object.DestroyImmediate(root);Object.DestroyImmediate(output);Object.DestroyImmediate(sheet);Object.DestroyImmediate(data);}
    }
}
