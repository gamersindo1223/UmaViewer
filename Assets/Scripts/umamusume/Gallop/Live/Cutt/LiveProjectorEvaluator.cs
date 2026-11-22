using System;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live.Cutt
{
    [Serializable] public sealed class LiveTimelineKeyProjectorData : LiveTimelineKeyWithInterpolate
    {
        public int motionID, materialID;
        public float speed;
        public Color color1;
        public float power;
        public Vector3 position;
        public float rotate;
        public Vector2 size;
        public LightBlendMode LightBlendMode;
        public LiveTimelineKeyLoopType loopType;
        public int loopCount, loopExecutedCount, loopIntervalFrame;
        public bool isPasteLoopUnit, isChangeLoopInterpolate;
        public bool IsAnimContinuous() => ((int)attribute & 65536) != 0;
    }
    [Serializable] public sealed class LiveTimelineKeyProjectorDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyProjectorData> { }
    [Serializable] public sealed class LiveTimelineProjectorData : ILiveTimelineGroupDataWithName
    { public LiveTimelineKeyProjectorDataList keys; }
    public struct ProjectorUpdateInfo
    {
        public float progressTime;
        public int nameHash, motionId, materialId;
        public float speed;
        public Color color1;
        public float power;
        public Vector3 position;
        public float rotate;
        public Vector2 size;
        public LightBlendMode LightBlendMode;
    }
    public static class LiveProjectorEvaluator
    {
        // October0x4DDD320. Continuous motion walks back through predecessor continuation
        // keys to the original motion anchor; no mutable cache means backwards seek is stable.
        public static bool TryEvaluate(LiveTimelineProjectorData group,int frame,TimelinePlayerMode mode,out ProjectorUpdateInfo info)
        {
            info=default;
            if(group==null||!LiveTextureRendererEvaluator.IsEnabled(group.keys,mode))return false;
            var found=group.keys.FindKeyCached(frame,true);
            if(!(found.key is LiveTimelineKeyProjectorData current))return false;
            var next=group.keys.At(found.index+1) as LiveTimelineKeyProjectorData;
            int anchor=current.frame;
            if(current.IsAnimContinuous())
                for(int i=found.index-1;i>=0;i--)
                {var prior=group.keys.At(i) as LiveTimelineKeyProjectorData;if(prior==null)break;anchor=prior.frame;if(!prior.IsAnimContinuous())break;}
            info=new ProjectorUpdateInfo {nameHash=LiveBgColor2Evaluator.NameHash(group.name),progressTime=(frame-anchor)/60f,
                motionId=current.motionID,materialId=current.materialID,speed=current.speed,color1=current.color1,power=current.power,
                position=current.position,rotate=current.rotate,size=current.size,LightBlendMode=current.LightBlendMode};
            if(next!=null&&next.interpolateType!=LiveCameraInterpolateType.None)
            {
                float t=LiveTimelineControl.CalculateInterpolationValue(current,next,frame);
                info.speed=Mathf.LerpUnclamped(current.speed,next.speed,t);info.color1=Color.LerpUnclamped(current.color1,next.color1,t);
                info.power=Mathf.LerpUnclamped(current.power,next.power,t);info.position=Vector3.LerpUnclamped(current.position,next.position,t);
                info.rotate=Mathf.LerpUnclamped(current.rotate,next.rotate,t);info.size=Vector2.LerpUnclamped(current.size,next.size,t);
            }
            return true;
        }
    }
}
