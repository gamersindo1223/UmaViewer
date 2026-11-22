using System;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Required implementation must own/restore a LIVE CLONE'S renderer order and supply the distinct
    // pre-screen-makeup, saved-main and native final-multicamera sources. This interface is not itself
    // a provider. The ordinary Director must NOT fabricate one or auto-enable an unbound session.
    public interface ILiveMonitorRenderSourceOwner
    {
        IDisposable Attach(Camera outputCamera, LiveMonitorSession session);
    }

    public sealed class LiveMonitorExplicitSetupRequest
    {
        public readonly LiveMonitorSourceContext Sources;
        public readonly LiveMonitorCameraSettings NativeCameraSettings;
        public readonly Vector2Int VirtualResolution;
        public readonly bool IsMonitor, IsMonitorCamera;
        public readonly Camera OutputCamera;
        public readonly ILiveMonitorRenderSourceOwner RenderSourceOwner;
        public readonly TimelinePlayerMode PlayMode;
        public Func<LiveCharaPositionFlag,int,int,Transform> PropsAttachNode;
        public Func<ILiveTimelineCharactorLocator,int,Vector3> PositionMode;

        // Quality, resolution and prefab values are required inputs, with no implicit quality preset.
        public LiveMonitorExplicitSetupRequest(LiveMonitorSourceContext sources, LiveMonitorCameraSettings nativeCameraSettings,
            Vector2Int virtualResolution, bool isMonitor, bool isMonitorCamera, Camera outputCamera,
            ILiveMonitorRenderSourceOwner renderSourceOwner, TimelinePlayerMode playMode)
        {
            Sources=sources;NativeCameraSettings=nativeCameraSettings;VirtualResolution=virtualResolution;
            IsMonitor=isMonitor;IsMonitorCamera=isMonitorCamera;OutputCamera=outputCamera;
            RenderSourceOwner=renderSourceOwner;PlayMode=playMode;
        }

        public void Validate(LiveTimelineControl control)
        {
            if(control==null||control.data?.worksheetList==null)throw new ArgumentException("Loaded monitor worksheets are required.");
            if(Sources==null||!ReferenceEquals(Sources,control.MonitorSources))
                throw new ArgumentException("Supply the stable source context already bound by this control's stage.");
            if(control.MonitorSession!=null)throw new InvalidOperationException("A monitor session is already attached.");
            if(OutputCamera==null||RenderSourceOwner==null)throw new InvalidOperationException("Explicit output and native render-source owner required; no automatic fallback.");
            if(VirtualResolution.x<=0||VirtualResolution.y<=0)throw new ArgumentOutOfRangeException(nameof(VirtualResolution));
            foreach(var sheet in control.data.worksheetList)
            {
                if(sheet==null)continue;
                if((sheet.monitorCameraPosKeys?.Count??0)>0||(sheet.monitorCameraLookAtKeys?.Count??0)>0)
                    if(NativeCameraSettings==null)throw new InvalidOperationException("Supply the installed native monitor-camera settings; no invented camera defaults.");
                if(!sheet.enableAtRuntime)continue;
                foreach(var group in sheet.monitorControlList??new System.Collections.Generic.List<LiveTimelineMonitorControlData>())
                {
                    var keys=group?.keys;if(!Admitted(keys))continue;
                    foreach(var key in keys.thisList)
                    {
                        if(key==null||key.dispID<0||key.IsMonitorCameraFlag)continue;
                        switch(key.extraContent)
                        {
                            case LiveTimelineKeyMonitorControlData.ExtraContent.None:
                                ValidateMovie(key.dispID);
                                ValidateMovie(key.DispID2);
                                foreach(var setting in key.ChangeUVSettingArray??Array.Empty<LiveTimelineKeyMonitorControlData.ChangeUVSetting>())
                                    if(setting!=null&&setting.IsChangeUVSetting&&setting.DispID>=0)
                                        foreach(var condition in setting.ConditionArray??Array.Empty<LiveTimelineKeyMonitorControlData.ChangeUVSetting.ChangeUVSettingCondition>())
                                            if(condition!=null&&condition.IsCheck&&(condition.CharaId>0||condition.DressId>0)&&Sources.GetCharacter==null)
                                                throw new InvalidOperationException("Authored UVMovie cast/dress override needs its character provider.");
                                break;
                            case LiveTimelineKeyMonitorControlData.ExtraContent.ChampionsMeetingLogo:
                                if(Sources.ChampionsMeetingLogo==null)throw new InvalidOperationException("Authored monitor logo source unavailable.");break;
                            case LiveTimelineKeyMonitorControlData.ExtraContent.ChampionsMeetingGoal:
                                if(Sources.ChampionsMeetingGoalCapture==null&&Sources.ChampionsMeetingGoalFallback==null)
                                    throw new InvalidOperationException("Authored monitor goal capture/fallback unavailable.");break;
                        }
                    }
                }
                foreach(var group in sheet.monitorCameraPosKeys??new System.Collections.Generic.List<LiveTimelineMonitorCameraPositionData>())
                    if(Admitted(group?.keys))foreach(var key in group.keys.thisList)
                        if(key!=null&&key.setType==LiveCameraPositionType.Character)ValidatePose(key.IsAttachedToProps,(int)key.charaRelativeParts);
                foreach(var group in sheet.monitorCameraLookAtKeys??new System.Collections.Generic.List<LiveTimelineMonitorCameraLookAtData>())
                    if(Admitted(group?.keys))foreach(var key in group.keys.thisList)
                        if(key!=null&&key.lookAtType==LiveCameraLookAtType.Character)ValidatePose(key.IsAttachedToProps,(int)key.lookAtCharaParts);
            }
        }
        private void ValidateMovie(int displayId)
        {
            if(displayId<=0)return;
            var movies=Sources.Movies;
            if(movies==null||movies.Length==0)throw new InvalidOperationException("Authored UVMovie source array unavailable.");
            int index=displayId-1;
            var movie=(uint)index<movies.Length?movies[index]:null;
            movie=movie??movies[0];
            if(movie==null||movie is ILiveMovieFrameSource source&&!source.IsReady)
                throw new InvalidOperationException("Authored UVMovie slot and native fallback are unavailable: "+displayId);
        }
        bool Admitted(ILiveTimelineKeyDataList keys)=>keys!=null&&!keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable)&&keys.EnablePlayModeTimeline(PlayMode);
        void ValidatePose(bool attached,int parts)
        {
            if(attached&&PropsAttachNode==null)throw new InvalidOperationException("Native monitor props attach-node provider unavailable.");
            if(!attached&&(parts==15||parts==16)&&PositionMode==null)throw new InvalidOperationException("Native monitor Position/WithoutOffset provider unavailable.");
        }
    }

    // Explicit, opt-in connection seam. No ordinary Director invocation is added by this file.
    public static class LiveMonitorExplicitSetup
    {
        public static IDisposable Attach(LiveTimelineControl control,LiveMonitorExplicitSetupRequest request)
        {
            if(request==null)throw new ArgumentNullException(nameof(request));request.Validate(control);
            LiveMonitorSession session=null;IDisposable renderLease=null;
            try
            {
                session=new LiveMonitorSession(control,request.Sources,request.VirtualResolution,request.IsMonitor,
                    request.IsMonitorCamera,"",request.NativeCameraSettings);
                session.Evaluator.PropsAttachNode=request.PropsAttachNode;session.Evaluator.PositionMode=request.PositionMode;
                renderLease=request.RenderSourceOwner.Attach(request.OutputCamera,session)
                    ??throw new InvalidOperationException("Render-source owner did not return its ownership lease.");
                LiveMonitorCaptureHooks.Bind(request.OutputCamera,session);
                control.SetMonitorSession(session);
                return new Lease(control,session,renderLease);
            }
            catch
            {
                try{renderLease?.Dispose();}finally{session?.Dispose();}throw;
            }
        }
        sealed class Lease:IDisposable
        {
            LiveTimelineControl control;LiveMonitorSession session;IDisposable rendering;
            public Lease(LiveTimelineControl control,LiveMonitorSession session,IDisposable rendering)
            {this.control=control;this.session=session;this.rendering=rendering;}
            public void Dispose()
            {
                if(session==null)return;
                var old=session;session=null;
                if(control!=null&&ReferenceEquals(control.MonitorSession,old))control.SetMonitorSession(null);
                try{rendering?.Dispose();}finally{old.Dispose();rendering=null;control=null;}
            }
        }
    }
}
