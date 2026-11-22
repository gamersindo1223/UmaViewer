using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    // Explicit output-camera registry; neither camera type/name nor global Game+post predicates are proof of ownership.
    public static class LiveMonitorCaptureHooks
    {
        private static readonly Dictionary<Camera,LiveMonitorSession> sessions=new Dictionary<Camera,LiveMonitorSession>();
        public static void Bind(Camera output,LiveMonitorSession session)
        {
            if(output==null||session==null)throw new ArgumentNullException();
            if(sessions.TryGetValue(output,out var old)&&old!=session)throw new InvalidOperationException("Live output already owns another monitor session.");
            Unbind(session); // output switch is atomic after conflict validation, no stale old camera key.
            sessions[output]=session;session.SetOutputCamera(output);
        }
        public static void Unbind(LiveMonitorSession session)
        {
            var keys=new List<Camera>();foreach(var pair in sessions)if(pair.Value==session)keys.Add(pair.Key);
            foreach(var key in keys)sessions.Remove(key);
        }
        public static bool NeedsMainCapture(Camera camera)=>camera!=null&&sessions.TryGetValue(camera,out var session)&&session.OwnsOutput(camera);
        // INSERT into LiveBloomPass.Execute immediately after acquiring its cmd, before first source sample.
        // Owned renderer ordering must place GlobalFog before this boundary (native0x50D3306..0x50D337F).
        public static void BeforeBloom(CommandBuffer cmd,Camera camera,RenderTargetIdentifier source,Vector2Int virtualResolution)
        { if(camera!=null&&sessions.TryGetValue(camera,out var session))session.RecordPreScreenMakeup(cmd,camera,source,virtualResolution); }
        public static void BeforeBloom(CommandBuffer cmd,Camera camera,LiveMonitorImageView source)
        { if(camera!=null&&sessions.TryGetValue(camera,out var session))session.RecordPreScreenMakeup(cmd,camera,source); }
        public static void AfterMainRender(CommandBuffer cmd,Camera camera,LiveMonitorImageView source)
        { if(camera!=null&&sessions.TryGetValue(camera,out var session))session.RecordSavedMain(cmd,camera,source); }
        public static void FinalComposite(CommandBuffer cmd,Camera camera,LiveMonitorImageView source,Material material,int pass,MaterialPropertyBlock properties)
        { if(camera!=null&&sessions.TryGetValue(camera,out var session))session.RecordFinalComposite(cmd,camera,source,material,pass,properties); }
        public static void AfterMainRender(CommandBuffer cmd,Camera camera,RenderTargetIdentifier lowResMainSource)
        { if(camera!=null&&sessions.TryGetValue(camera,out var session))session.RecordSavedMain(cmd,camera,lowResMainSource); }
        public static void FinalComposite(CommandBuffer cmd,Camera camera,Texture compositeSource,Material nativeCompositeMaterial)
        { if(camera!=null&&sessions.TryGetValue(camera,out var session))session.RecordFinalComposite(cmd,camera,compositeSource,nativeCompositeMaterial); }
    }
}
