using System;
using System.Collections.Generic;
using Gallop.Live;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    // Monitor-only evaluator. Keeps current viewer main/inset camera helpers untouched.
    public sealed class LiveMonitorCameraEvaluator
    {
        private readonly LiveTimelineControl control;
        private readonly Camera[] cameras;
        private readonly Vector3[] minimum,difference,positionOffset;
        private readonly float[] roll;
        private readonly Dictionary<LiveTimelineKey,int> cachedFrame=new Dictionary<LiveTimelineKey,int>();
        private readonly Dictionary<LiveTimelineKey,Vector3> cachedPosition=new Dictionary<LiveTimelineKey,Vector3>();
        // Authoritative props resolver returns null when native lookup found no attachment.
        public Func<LiveCharaPositionFlag,int,int,Transform> PropsAttachNode;
        // Current viewer locator's position modes are not implemented; require its real provider rather than synthesize.
        public Func<ILiveTimelineCharactorLocator,int,Vector3> PositionMode;
        public LiveMonitorCameraEvaluator(LiveTimelineControl control,Camera[] cameras)
        {
            this.control=control??throw new ArgumentNullException(nameof(control));
            this.cameras=cameras??throw new ArgumentNullException(nameof(cameras));
            minimum=new Vector3[cameras.Length];difference=new Vector3[cameras.Length];positionOffset=new Vector3[cameras.Length];roll=new float[cameras.Length];
        }
        public void Reset()
        {
            Array.Clear(minimum,0,minimum.Length);Array.Clear(difference,0,difference.Length);
            Array.Clear(positionOffset,0,positionOffset.Length);Array.Clear(roll,0,roll.Length);
            cachedFrame.Clear();cachedPosition.Clear();
        }
        public void Evaluate(LiveTimelineWorkSheet sheet,int frame,int oldFrame,float time,float deltaTimeRatio,TimelinePlayerMode mode,
            LiveMonitorUsageState usage,bool isMonitor)
        {
            Array.Clear(minimum,0,minimum.Length);Array.Clear(difference,0,difference.Length);Array.Clear(positionOffset,0,positionOffset.Length);
            var layers=sheet.monitorCameraLayerKeys;
            if(layers!=null)
                for(int i=0;i<layers.Count&&i<cameras.Length;i++)
                {
                    var list=layers[i]?.keys;if(!Admitted(list,mode))continue;
                    LiveTimelineControl.FindTimelineKey(out var current,out var following,list,frame);
                    if(!(current is LiveTimelineKeyMonitorCameraLayerData key))continue;
                    var next=following as LiveTimelineKeyMonitorCameraLayerData;
                    float t=next!=null?Factor(key,next,frame):0;
                    minimum[i]=next!=null?Vector3.LerpUnclamped(key.offsetMinPosition,next.offsetMinPosition,t):key.offsetMinPosition;
                    var maximum=next!=null?Vector3.LerpUnclamped(key.offsetMaxPosition,next.offsetMaxPosition,t):key.offsetMaxPosition;
                    difference[i]=maximum-minimum[i];
                }
            var positions=sheet.monitorCameraPosKeys;
            if(positions!=null)
                for(int i=0;i<positions.Count&&i<cameras.Length;i++)
                {
                    var list=positions[i]?.keys;var camera=cameras[i];if(camera==null||!Admitted(list,mode))continue;
                    LiveTimelineControl.FindTimelineKey(out var current,out var following,list,frame);
                    if(!(current is LiveTimelineKeyMonitorCameraPositionData key))continue;
                    key.ApplyNativeCullingMigration();
                    var next=following as LiveTimelineKeyMonitorCameraPositionData;
                    CacheFuturePosition(list,key,next,frame,false);
                    // Native0x4DE78DA pose uses FLOAT TIME; separate FOV/roll path0x4DD6708 uses integer frame.
                    float t=next!=null?Factor(key,next,time*60f):0;
                    Vector3 position=Value(key);
                    if(next!=null&&next.interpolateType!=LiveCameraInterpolateType.None)
                        position=Interpolate(position,Value(next),next.bezierPoints,t,((int)next.attribute&0x10000)!=0);
                    if(Delay(key,frame,oldFrame)) position=Vector3.Slerp(camera.transform.position,position,key.traceSpeed*deltaTimeRatio);
                    camera.transform.position=position;
                    if(LayerOffset(i,key.charaRelativeBase,out var offset))positionOffset[i]=offset;
                    float f=next!=null?Factor(key,next,frame):0;
                    camera.fieldOfView=next!=null?Mathf.LerpUnclamped(key.fov,next.fov,f):key.fov;
                    roll[i]=next!=null?Mathf.LerpUnclamped(key.roll,next.roll,f):key.roll;
                    camera.nearClipPlane=key.nearClip;camera.farClipPlane=key.farClip;
                    bool enabled=usage.CameraEnabled(i,key.enable,isMonitor);
                    camera.gameObject.SetActive(enabled);
                    if(!enabled)continue;
                    if(((int)key.attribute&0x20000)!=0)camera.cullingMask=control.ResolveCullingMask((int)key.cullingLayer);
                    if(((int)key.attribute&0x40000)!=0)camera.backgroundColor=key.ResolveBackground(control.CameraBackgroundPaletteLookup);
                }
            var lookAt=sheet.monitorCameraLookAtKeys;
            if(lookAt!=null)
                for(int i=0;i<lookAt.Count&&i<cameras.Length;i++)
                {
                    var list=lookAt[i]?.keys;var camera=cameras[i];if(camera==null||!Admitted(list,mode))continue;
                    // CalculateMonitorCameraLookAt0x4DE89C0 demands SAME ORDINAL position group, never joins group names.
                    if(positions==null||i>=positions.Count||positions[i]?.keys==null)break;
                    LiveTimelineControl.FindTimelineKey(out var current,out var following,list,frame);
                    //0x4DD5E2D exits the complete look-at pass on a failed calculation, not just this group.
                    if(!(current is LiveTimelineKeyMonitorCameraLookAtData key))break;
                    var next=following as LiveTimelineKeyMonitorCameraLookAtData;
                    CacheFutureLookAt(list,key,next,frame);
                    float t=next!=null?Factor(key,next,time*60f):0;
                    Vector3 target=Value(key);
                    if(next!=null&&next.interpolateType!=LiveCameraInterpolateType.None)
                        target=Interpolate(target,Value(next),next.bezierPoints,t,((int)next.attribute&0x10000)!=0);
                    var transform=camera.transform;
                    if(Delay(key,frame,oldFrame))
                    {
                        Vector3 direction=target-transform.position;float distance=direction.magnitude;
                        if(distance>=float.Epsilon)target=transform.position+Vector3.Slerp(transform.forward,direction/distance,key.traceSpeed*deltaTimeRatio)*distance;
                    }
                    transform.LookAt(target,Vector3.up);
                    float scale=HeightRate(key);
                    if(next!=null&&next.interpolateType!=LiveCameraInterpolateType.None)scale=Mathf.LerpUnclamped(scale,HeightRate(next),t);
                    transform.localScale=Vector3.one*scale;
                    // Both local layer offsets apply only with positive current look-at flag height, regardless of Direct/Character.
                    if(LayerOffset(i,key.lookAtCharaPos,out var lookOffset))
                        LiveCameraLayerState.Apply(transform,ref target,positionOffset[i],lookOffset);
                }
            //0x4DD6A8E rolls every cached camera after look-at, including inactive/skipped tracks.
            for(int i=0;i<cameras.Length;i++)if(cameras[i]!=null)cameras[i].transform.Rotate(0,0,roll[i],Space.Self);
        }
        static bool Admitted(ILiveTimelineKeyDataList list,TimelinePlayerMode mode)
            =>list!=null&&!list.HasAttribute(LiveTimelineKeyDataListAttr.Disable)&&list.EnablePlayModeTimeline(mode);
        static float Factor(LiveTimelineKey key,LiveTimelineKeyWithInterpolate next,float frame)
            =>next.interpolateType==LiveCameraInterpolateType.None?0:LiveTimelineControl.CalculateInterpolationValue(key,next,frame);
        static bool Delay(LiveTimelineKey key,int frame,int oldFrame)
            =>((int)key.attribute&2)!=0&&(oldFrame>=key.frame||frame<key.frame||((int)key.attribute&4)!=0);
        static Vector3 Round(Vector3 value)=>new Vector3(Mathf.Round(value.x*1000)/1000,Mathf.Round(value.y*1000)/1000,Mathf.Round(value.z*1000)/1000);
        static Vector3 Interpolate(Vector3 from,Vector3 to,Vector3[] relative,float t,bool forceNewBezier)
        {
            if(relative==null||relative.Length==0)return Vector3.LerpUnclamped(from,to,t);
            // NecessaryToUseNewBezierCalcMethod0x4E05780/0x4E04720: attribute0x10000
            // or >3 points takes de Casteljau; older <=3 path uses native polynomial ordering.
            var points=new Vector3[relative.Length+2];points[0]=from;points[points.Length-1]=to;
            for(int i=0;i<relative.Length;i++)points[i+1]=to+relative[i];
            if(!forceNewBezier&&relative.Length<=3)
            {
                Vector3 result;
                switch(relative.Length)
                {
                    case 1:BezierUtil.Calc(ref from,ref to,ref points[1],t,out result);break;
                    case 2:BezierUtil.Calc(ref from,ref to,ref points[1],ref points[2],t,out result);break;
                    default:BezierUtil.Calc(ref from,ref to,ref points[1],ref points[2],ref points[3],t,out result);break;
                }
                return result;
            }
            for(int n=points.Length-1;n>0;n--)
                for(int i=0;i<n;i++)points[i]=Vector3.LerpUnclamped(points[i],points[i+1],t);
            return points[0];
        }
        bool LayerOffset(int index,LiveCharaPositionFlag flags,out Vector3 offset)
        {
            float height=Height(flags,false);offset=Vector3.zero;
            if(!(height>0))return false;
            offset=minimum[index]+difference[index]*((height-130)/60);return true;
        }
        float Height(LiveCharaPositionFlag flags,bool ratio)
        {
            if((int)flags<=0)return 1;
            float value=0;int count=0;
            for(int i=0;i<control.liveCharactorLocators.Length;i++)
            {
                var actor=control.liveCharactorLocators[i];
                if(actor==null||!LiveCharaSlots.Contains(flags,i))continue;
                value+=ratio?actor.liveCharaHeightValue/158f:actor.liveCharaHeightValue;count++;
            }
            return count>1?value/count:value;
        }
        float HeightRate(LiveTimelineKeyMonitorCameraLookAtData key)=>key.lookAtType==LiveCameraLookAtType.Direct?1:Height(key.lookAtCharaPos,true);
        Vector3 Value(LiveTimelineKeyMonitorCameraPositionData key)
            =>key.setType==LiveCameraPositionType.Direct?key.position:World(key,key.position,key.charaRelativeBase,(int)key.charaRelativeParts,key.charaPos,
                key.CharaPositionAtStartFrame,key.IsUseCharaPositionAtPrevKeyStartFrame,key.IsAttachedToProps,key.PropsIndex,key.PropsAttachNodeIndex);
        Vector3 Value(LiveTimelineKeyMonitorCameraLookAtData key)
            =>key.lookAtType==LiveCameraLookAtType.Direct?key.position:Round(World(key,key.position,key.lookAtCharaPos,(int)key.lookAtCharaParts,key.charaPos,
                key.CharaPositionAtStartFrame,key.IsUseCharaPositionAtPrevKeyStartFrame,key.IsAttachedToProps,key.PropsIndex,key.PropsAttachNodeIndex));
        Vector3 World(LiveTimelineKey key,Vector3 offset,LiveCharaPositionFlag flags,int parts,Vector3 authoredPosition,Vector3 authoredCache,
            bool usePrevious,bool attached,int props,int node)
        {
            if(parts==20)
            {
                if(!cachedPosition.TryGetValue(key,out var cache))
                {
                    cache=usePrevious?authoredCache:Anchor(flags,0);
                    cachedPosition[key]=cache;cachedFrame[key]=key.frame;
                }
                return offset+cache;
            }
            if(attached)
            {
                if(PropsAttachNode==null)throw new NotSupportedException("Native props attach-node resolver is required for this monitor key.");
                var attachment=PropsAttachNode(flags,props,node);
                return attachment!=null?attachment.position+attachment.rotation*offset:offset;
            }
            switch(parts)
            {
                case 11:return Anchor(flags,17)+authoredPosition+offset;
                case 12:return Anchor(flags,18)+authoredPosition+offset;
                case 13:return Anchor(flags,19)+authoredPosition+offset;
                case 14:return authoredPosition+offset;
                default:return Anchor(flags,parts)+offset;
            }
        }
        Vector3 Anchor(LiveCharaPositionFlag flags,int part)
        {
            if((int)flags==0)return control.liveStageCenterPos;
            Vector3 value=Vector3.zero;int count=0;
            for(int i=0;i<control.liveCharactorLocators.Length;i++)
            {
                var a=control.liveCharactorLocators[i];if(a==null||!LiveCharaSlots.Contains(flags,i))continue;
                Vector3 point;
                switch(part)
                {
                    case 0:point=a.liveCharaHeadPosition;break;case 1:point=a.liveCharaWaistPosition;break;
                    case 2:point=a.liveCharaLeftHandWristPosition;break;case 3:point=a.liveCharaRightHandAttachPosition;break;
                    case 4:point=a.liveCharaChestPosition;break;case 5:point=a.liveCharaFootPosition;break;
                    case 6:point=a.liveCharaConstHeightHeadPosition;break;case 7:point=a.liveCharaConstHeightWaistPosition;break;
                    case 8:point=a.liveCharaConstHeightChestPosition;break;case 9:point=a.liveCharaRightHandWristPosition;break;
                    case 10:point=a.liveCharaLeftHandAttachPosition;break;
                    case 17:point=a.liveCharaInitialHeightHeadPosition;break;case 18:point=a.liveCharaInitialHeightChestPosition;break;
                    case 19:point=a.liveCharaInitialHeightWaistPosition;break;
                    case 15:case 16:
                        if(PositionMode==null)throw new NotSupportedException("Native monitor Position/WithoutOffset locator is unbound.");
                        point=PositionMode(a,part);break;
                    default:continue;
                }
                value+=point;count++;
            }
            return count>1?value/count:value;
        }
        void CacheFuturePosition(LiveTimelineKeyMonitorCameraPositionDataList list,LiveTimelineKeyMonitorCameraPositionData key,LiveTimelineKeyMonitorCameraPositionData next,int frame,bool unused)
        {
            if(next==null||next.interpolateType==LiveCameraInterpolateType.None||!next.IsUseCharaPositionAtPrevKeyStartFrame||frame<key.frame)return;
            int index=list.FindCurrentKey(frame).index+1;
            for(;index<list.Count;index++)
            {
                var future=(LiveTimelineKeyMonitorCameraPositionData)list.At(index);
                if(!future.IsUseCharaPositionAtPrevKeyStartFrame)break;
                Cache(future,(int)future.charaRelativeParts,future.charaRelativeBase,key.frame);
            }
        }
        void CacheFutureLookAt(LiveTimelineKeyMonitorCameraLookAtDataList list,LiveTimelineKeyMonitorCameraLookAtData key,LiveTimelineKeyMonitorCameraLookAtData next,int frame)
        {
            if(next==null||next.interpolateType==LiveCameraInterpolateType.None||!next.IsUseCharaPositionAtPrevKeyStartFrame||frame<key.frame)return;
            int index=list.FindCurrentKey(frame).index+1;
            for(;index<list.Count;index++)
            {
                var future=(LiveTimelineKeyMonitorCameraLookAtData)list.At(index);
                if(!future.IsUseCharaPositionAtPrevKeyStartFrame)break;
                Cache(future,(int)future.lookAtCharaParts,future.lookAtCharaPos,key.frame);
            }
        }
        void Cache(LiveTimelineKey key,int part,LiveCharaPositionFlag flags,int frame)
        {
            if(part!=20||cachedFrame.TryGetValue(key,out int old)&&old==frame)return;
            cachedFrame[key]=frame;cachedPosition[key]=Anchor(flags,0);
        }
    }
}
