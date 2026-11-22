using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public enum LaserFormation { Off=0,One=1,Linear_2=2,Linear_3=3,Linear_4=4,Linear_5=5,LightOnly=6,Circle_2=8,Circle_3=9,Circle_4=10,Circle_5=11 }
    public enum LaserBlink { None=0,All=1,Random=2,AscendingOn=3,DescendingOn=4,AscendingOff=5,DescendingOff=6,Max=7 }
    [Serializable] public sealed class LiveTimelineKeyLaserData : LiveTimelineKeyWithInterpolate
    {
        public Vector3 objectPosition,objectRotate,objectScale;
        public LaserFormation formation;
        public Vector3 rotate;
        public float degRootYaw,degLaserPitch,posInterval;
        public LaserBlink blink;
        public float blinkPeriod,RaycastDistance;
        public bool IsEnabledRender=>((int)attribute&65536)!=0;
        public bool IsEnabledRaycast=>((int)attribute&131072)!=0;
        public bool IsDisabledRootLight=>((int)attribute&262144)!=0;
    }
    [Serializable] public sealed class LiveTimelineKeyLaserDataList : LiveTimelineKeyDataListTemplate<LiveTimelineKeyLaserData>{}
    [Serializable] public sealed class LiveTimelineLaserData : ILiveTimelineGroupDataWithName
    {
        public LiveTimelineKeyLaserDataList keys;
        [SerializeField] private int _objectIndex,_materialIndex;
        public int ObjectIndex{get=>_objectIndex;set=>_objectIndex=value;}
        public int MaterialIndex{get=>_materialIndex;set=>_materialIndex=value;}
    }
    public struct LaserUpdateInfo
    {
        public int timelineIndex,ProgressFrame;
        public float ProgressTime;
        public Vector3 objectPosition;
        public Quaternion objectRotation;
        public Vector3 objectScale;
        public bool isEnabledRender;
        public LaserFormation formation;
        public Quaternion rotation;
        public float degRootYaw,degLaserPitch,posInterval;
        public LaserBlink blink;
        public float blinkPeroid;
        public bool IsDisabledRootLight,IsEnabledRaycast;
        public float RaycastDistance;
    }
    public static class LiveLaserEvaluator
    {
        // October AlterUpdate_Laser0x4DD15C0. RaycastDistance is discrete/current, NOT lerped.
        public static bool TryEvaluate(LiveTimelineLaserData group,int timelineIndex,int frame,float time,
            TimelinePlayerMode mode,out LaserUpdateInfo result)
        {
            result=default;
            if(group==null||!LiveTextureRendererEvaluator.IsEnabled(group.keys,mode))return false;
            var found=group.keys.FindKeyCached(frame,true);
            if(!(found.key is LiveTimelineKeyLaserData a))return false;
            var b=group.keys.At(found.index+1) as LiveTimelineKeyLaserData;
            result=new LaserUpdateInfo{timelineIndex=timelineIndex,ProgressFrame=frame-a.frame,ProgressTime=Mathf.Max(0,time-a.frame/60f),
                objectPosition=a.objectPosition,objectRotation=Quaternion.Euler(a.objectRotate),objectScale=a.objectScale,
                isEnabledRender=a.IsEnabledRender,formation=a.formation,rotation=Quaternion.Euler(a.rotate),degRootYaw=a.degRootYaw,
                degLaserPitch=a.degLaserPitch,posInterval=a.posInterval,blink=a.blink,blinkPeroid=a.blinkPeriod,
                IsDisabledRootLight=a.IsDisabledRootLight,IsEnabledRaycast=a.IsEnabledRaycast,RaycastDistance=a.RaycastDistance};
            if(b!=null&&b.interpolateType!=LiveCameraInterpolateType.None)
            {
                float t=LiveTimelineControl.CalculateInterpolationValue(a,b,frame);
                result.objectPosition=Vector3.LerpUnclamped(a.objectPosition,b.objectPosition,t);
                result.objectRotation=Quaternion.Slerp(Quaternion.Euler(a.objectRotate),Quaternion.Euler(b.objectRotate),t);
                result.objectScale=Vector3.LerpUnclamped(a.objectScale,b.objectScale,t);
                result.rotation=Quaternion.Slerp(Quaternion.Euler(a.rotate),Quaternion.Euler(b.rotate),t);
                result.degRootYaw=Mathf.LerpUnclamped(a.degRootYaw,b.degRootYaw,t);result.degLaserPitch=Mathf.LerpUnclamped(a.degLaserPitch,b.degLaserPitch,t);
                result.posInterval=Mathf.LerpUnclamped(a.posInterval,b.posInterval,t);result.blinkPeroid=Mathf.LerpUnclamped(a.blinkPeriod,b.blinkPeriod,t);
            }
            return true;
        }
    }
}
