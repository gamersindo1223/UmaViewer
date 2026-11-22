using System;
using System.Collections.Generic;
using Gallop.Live;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Three deliberately distinct call sites: native early LightShafts before CC; early Hatching,
    // EdgeStyle,Chromatic after Tilt; late insetTransmitted then Fluctuation/Tone/Exposure/Vortex/
    // mainTransmitted/LensDistortion after inset radial. Not enum-ordered/global-active dispatch.
    public sealed class LiveNativePostExtensionSession : IDisposable
    {
        private readonly LiveCameraPostRegistry _registry;
        private readonly Func<Camera> _activeMain;
        private readonly Func<IReadOnlyList<Camera>> _mainCameras;
        private readonly Dictionary<LiveCameraPostState,LiveNativePostExtensionState> _states=new Dictionary<LiveCameraPostState,LiveNativePostExtensionState>();
        private readonly LiveNativePostExtensionResources _resources;
        private readonly LiveTimelineData _data;
        private LiveNativeQualityContext _quality;
        private LiveNativePostExtensionQuality _gates;
        private bool _disposed;
        public LiveCameraPostRegistry Registry => _registry;
        public bool IsDisposed => _disposed || _registry.IsDisposed;
        public Func<float> TimelineTimescale;
        public Func<bool> IsPlaying;
        public Func<float> CurrentLiveTime;
        public ILivePostExclusionActors Actors;
        public IReadOnlyList<Renderer> StageRenderers;
        public Func<Renderer,int,Material> NativeSourceMaterial;
        public long EvaluatedToneCurveCallbacks { get; private set; }
        public long EvaluatedExposureCallbacks { get; private set; }
        public readonly List<string> LastDispatch=new List<string>();
        public LiveNativePostExtensionSession(LiveCameraPostRegistry registry,Func<Camera> activeMain,
            LiveTimelineData data,LiveNativeQualityContext quality,ILiveMovieAssetProvider provider=null,
            Func<IReadOnlyList<Camera>> mainCameras=null)
        {
            _registry=registry ?? throw new ArgumentNullException(nameof(registry));
            _activeMain=activeMain ?? throw new ArgumentNullException(nameof(activeMain));_data=data;
            _quality=quality ?? throw new ArgumentNullException(nameof(quality));_gates=LiveNativePostExtensionQuality.FromSettledLive(quality);
            _mainCameras=mainCameras;
            if(provider!=null)_resources=new LiveNativePostExtensionResources(provider,data?.indirectLightShaftsSettings);
        }
        public static LiveNativePostExtensionSession Bind(LiveCameraPostRegistry registry,Func<Camera> activeMain,
            LiveTimelineData data,LiveNativeQualityContext quality,ILiveMovieAssetProvider provider=null,
            Func<IReadOnlyList<Camera>> mainCameras=null)
            => new LiveNativePostExtensionSession(registry,activeMain,data,quality,provider,mainCameras);
        public bool TryGet(Camera camera,out LiveNativePostExtensionState state)
        {
            state=null;if(_disposed || !_registry.TryGet(camera,out var post) || !post.IsEffectCamera)return false;
            state=State(post);return true;
        }
        public bool HasWork(Camera camera) => TryGet(camera,out var state) && state.HasWork;
        private LiveNativePostExtensionState State(LiveCameraPostState post)
        {
            if(!_states.TryGetValue(post,out var result))
            {
                result=new LiveNativePostExtensionState(post,_gates);LiveNativePostExtensionNativeDefaults.InitializeMain(result);_states.Add(post,result);
            }
            result.LogicalScreenSize=_quality.LogicalScreenSize;result.Actors=Actors;result.StageRenderers=StageRenderers;result.NativeSourceMaterial=NativeSourceMaterial;
            return result;
        }
        private LiveNativePostExtensionState Main()
        {
            var camera=_activeMain();if(camera==null)return null;
            var post=_registry.State(camera);
            if(post.Role!=LivePostCameraRole.Main)throw new InvalidOperationException("Extension active-main provider returned a non-main camera.");
            return State(post);
        }
        public void SetQuality(LiveNativeQualityContext quality,LiveNativePostExtensionQuality? gates=null)
        {
            Check();_quality=quality ?? throw new ArgumentNullException(nameof(quality));_gates=gates ?? LiveNativePostExtensionQuality.FromSettledLive(quality);
            foreach(var state in _states.Values){state.Quality=_gates;state.LogicalScreenSize=quality.LogicalScreenSize;}
        }
        private static bool Find<T>(LiveTimelineKeyDataListTemplate<T> keys,int frame,TimelinePlayerMode mode,out T current,out T next,bool listGates=true) where T:LiveTimelineKey
        {
            current=next=null;
            if(keys?.thisList==null || (listGates && (keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) || !keys.EnablePlayModeTimeline(mode))))return false;
            LiveTimelineControl.FindTimelineKey(out var c,out var n,keys,frame);current=c as T;next=n as T;return current!=null;
        }
        private static bool Readable<T>(LiveTimelineKeyDataListTemplate<T> keys,TimelinePlayerMode mode) where T:LiveTimelineKey
            => keys?.thisList!=null && !keys.HasAttribute(LiveTimelineKeyDataListAttr.Disable) && keys.EnablePlayModeTimeline(mode);
        public void UpdateLightShafts(LiveTimelineWorkSheet sheet,int frame,TimelinePlayerMode mode)
        {
            Check();LastDispatch.Clear();if(sheet?.lightShaftsKeysLine==null)return;
            foreach(var group in sheet.lightShaftsKeysLine)
            {
                if(!Readable(group?.keys,mode))continue;
                if(!Find(group.keys,frame,mode,out var c,out var n))continue;
                float timescale=TimelineTimescale?.Invoke() ?? 1;
                var cameras=_mainCameras?.Invoke();
                if(cameras==null)
                {
                    var main=Main();if(main!=null)ApplyShafts(main,c,n,frame,timescale);
                }
                else for(int i=0;i<cameras.Count;i++)
                {
                    var camera=cameras[i];if(camera==null)continue;
                    var post=_registry.State(camera);if(post.Role!=LivePostCameraRole.Main)throw new InvalidOperationException("Native light-shafts array contains a non-main camera.");
                    ApplyShafts(State(post),c,n,frame,timescale);
                }
                LastDispatch.Add("LightShafts");
            }
        }
        private void ApplyShafts(LiveNativePostExtensionState state,LiveTimelineKeyLightShaftsData c,LiveTimelineKeyLightShaftsData n,int frame,float timescale)
        {
            state.LightShafts=LiveNativePostExtensionEvaluator.LightShafts(c,n,frame,timescale,state.LightShafts);
            // Director.OnUpdateLightShafts0x4D2B99B..B9DC converts degrees to turns per main.
            state.LightShafts.Angle/=360f;ReadyResources(state);
        }
        public void UpdateAfterTilt(LiveTimelineWorkSheet sheet,int frame,TimelinePlayerMode mode)
        {
            Check();if(sheet==null)return;var main=Main();
            if(main!=null && Find(sheet.hatchingKeys,frame,mode,out var hc,out var hn))
            {main.Hatching=LiveNativePostExtensionEvaluator.Hatching(hc,hn,frame,main.Hatching);LastDispatch.Add("Hatching");}
            if(main!=null && Find(sheet.edgeStyleKeys,frame,mode,out var ec,out var en))
            {
                main.Edge=LiveNativePostExtensionEvaluator.Edge(ec,en,frame,main.Edge);
                // Director0x4D2AE8C reads _liveCurrentTime (+0x60), not wall-clock/render time.
                main.Edge.AppTime=CurrentLiveTime?.Invoke() ?? frame/60f;LastDispatch.Add("EdgeStyle");
            }
            if(main==null || sheet.chromaticAberrationList==null)return;
            foreach(var group in sheet.chromaticAberrationList)
            {
                if(!Readable(group?.keys,mode))continue;
                if(!Find(group.keys,frame,mode,out var c,out var n))continue;
                main.Chromatic=LiveNativePostExtensionEvaluator.Chromatic(c,n,frame,main.Chromatic);LastDispatch.Add("ChromaticAberration");
            }
        }
        public void UpdateLate(LiveTimelineWorkSheet sheet,int frame,TimelinePlayerMode mode,bool enablePost)
        {
            Check();if(sheet==null || !enablePost)return;
            var groups=sheet.MultiCameraTransmittedLightDataList;
            if(groups!=null)foreach(var group in groups)
            {
                if(!Readable(group?.keys,mode))continue;
                // Native0x4DDA670: missing current exits THIS family, not all later late channels.
                if(!Find(group.keys,frame,mode,out var c,out var n))break;
                if(_registry.TryGetSource(group.MultiCameraNo,out var post))
                {var state=State(post);state.TransmittedLight=LiveNativePostExtensionEvaluator.TransmittedLight(c,n,frame,state.TransmittedLight);}
                LastDispatch.Add("MultiCameraTransmittedLight");
            }
            var main=Main();
            // Fluctuation/ToneCurve/Exposure/Vortex native AlterUpdate overloads omit list-attribute
            // and play-mode gates. Preserve this asymmetry; do not reuse Readable indiscriminately.
            if(main!=null && Find(sheet.FluctuationKeys,frame,mode,out var fc,out var fn,false))
            {
                var sample=LiveNativePostExtensionEvaluator.Fluctuation(fc,fn,frame,main.Fluctuation);
                main.Fluctuation.Enabled=sample.Enabled;main.Fluctuation.DisableGraphicSettings=sample.DisableGraphicSettings;
                // Director callback0x4D2B373 updates scalar data only if native validity succeeds.
                if(sample.Enabled && (_gates.Fluctuation || sample.DisableGraphicSettings))
                {
                    if(IsPlaying!=null && !IsPlaying())sample.MovePower=0;
                    main.Fluctuation=sample;ReadyResources(main);
                }
                LastDispatch.Add("Fluctuation");
            }
            if(Find(sheet.ToneCurveKeys,frame,mode,out var tc,out var tn,false))
            {
                var sample=LiveNativePostExtensionEvaluator.ToneCurve(tc,tn,frame);
                ObserveNativeToneCallback(main,sample);LastDispatch.Add("ToneCurve.NativeNoPublication");
            }
            if(Find(sheet.ExposureKeys,frame,mode,out var xc,out var xn,false))
            {
                var sample=LiveNativePostExtensionEvaluator.Exposure(xc,xn,frame);
                ObserveNativeExposureCallback(main,sample);LastDispatch.Add("Exposure.NativeNoPublication");
            }
            if(main!=null && Find(sheet.VortexKeys,frame,mode,out var vc,out var vn,false))
            {main.Vortex=LiveNativePostExtensionEvaluator.Vortex(vc,vn,frame,main.Vortex);LastDispatch.Add("Vortex");}
            if(main!=null && Find(sheet.TransmittedLightKeys,frame,mode,out var trc,out var trn))
            {main.TransmittedLight=LiveNativePostExtensionEvaluator.TransmittedLight(trc,trn,frame,main.TransmittedLight);LastDispatch.Add("TransmittedLight");}
            if(main!=null && Find(sheet.LensDistortionKeys,frame,mode,out var lc,out var ln))
            {main.LensDistortion=LiveNativePostExtensionEvaluator.LensDistortion(lc,ln,frame,main.LensDistortion);LastDispatch.Add("LensDistortion");}
        }
        public void ObserveNativeToneCallback(LiveNativePostExtensionState state,LiveNativePostExtensionToneCurve sample)
        {
            // Matching October0x4D2CB29..CB8F copies ref return to STACK, edits that copy and
            // RETURNS. No writeback: authored timeline activity is a valid native no-op, not an
            // unsupported channel. Explicit state/kernel API remains usable by other native owners.
            EvaluatedToneCurveCallbacks++;
        }
        public void ObserveNativeExposureCallback(LiveNativePostExtensionState state,LiveNativePostExtensionExposure sample)
        {
            // Matching October0x4D2B0A9..B0CA only local stack stores; never writes ref parameter.
            EvaluatedExposureCallbacks++;
        }
        private void ReadyResources(LiveNativePostExtensionState state)
        {
            if(_resources!=null){_resources.Apply(state);return;}
            if(state.Fluctuation.Enabled && (_gates.Fluctuation || state.Fluctuation.DisableGraphicSettings) && state.Fluctuation.Noise==null)
                throw new InvalidOperationException("Authored native fluctuation requires the session's local exact-index asset provider.");
            if(state.LightShafts.Enabled && _gates.IndirectLightShafts && state.LightShafts.Textures==null)
                throw new InvalidOperationException("Authored native shafts require the session's local exact-index asset provider.");
        }
        private void Check(){if(_disposed || _registry.IsDisposed)throw new ObjectDisposedException(nameof(LiveNativePostExtensionSession));}
        public void Dispose()
        {
            if(_disposed)return;_disposed=true;
            foreach(var state in _states.Values)state.Dispose();_states.Clear();_resources?.Dispose();
            Actors=null;StageRenderers=null;NativeSourceMaterial=null;TimelineTimescale=null;IsPlaying=null;CurrentLiveTime=null;
        }
    }
}
