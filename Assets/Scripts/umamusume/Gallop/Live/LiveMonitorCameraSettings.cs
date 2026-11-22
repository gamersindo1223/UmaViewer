using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using AnimateToUnity;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gallop.Live
{
    // Same bounded installed v22 reader as UI camera settings; no content numbers or paths cached in source.
    public sealed class LiveMonitorCameraSettings
    {
        public CameraClearFlags ClearFlags;
        public Color Background;
        public Rect Rect;
        public float Near,Far,Fov,OrthoSize,Depth;
        public int CullingMask;
        public bool Orthographic,Hdr,OcclusionCulling;
        public Vector3 LocalPosition,LocalScale;
        public Quaternion LocalRotation;

        public static LiveMonitorCameraSettings ReadInstalled(string persistentPath)
        {
            string data=Directory.GetParent(Path.GetFullPath(persistentPath))?.FullName;
            if(data==null)throw new FileNotFoundException("Installed resource directory missing.");
            using(var file=new AnNativeFontSettings.SerializedFile(Path.Combine(data,"resources.assets"),wantedClass:20))
            {
                var cameras=file.ReadClassObjects(20);
                var ids=new HashSet<long>();
                foreach(var bytes in cameras.Values)
                    using(var r=Reader(bytes)) { if(r.ReadInt32()==0)ids.Add(r.ReadInt64()); }
                var owners=file.ReadObjects(ids);
                LiveMonitorCameraSettings result=null;
                foreach(var bytes in cameras.Values)
                using(var r=Reader(bytes))
                {
                    if(r.ReadInt32()!=0)continue;
                    long owner=r.ReadInt64();
                    if(!owners.TryGetValue(owner,out var go))continue;
                    long transformId;
                    using(var g=Reader(go))
                    {
                        int count=g.ReadInt32();
                        if(count<1||count>1024)throw new InvalidDataException("Native camera component table changed.");
                        if(g.ReadInt32()!=0)continue;
                        transformId=g.ReadInt64();g.BaseStream.Position=4+count*12L;
                        g.ReadInt32();int length=g.ReadInt32();
                        if(length<0||length>65536||g.BaseStream.Position+length>g.BaseStream.Length)throw new InvalidDataException("Camera owner name invalid.");
                        if(Encoding.UTF8.GetString(g.ReadBytes(length))!="MonitorCamera")continue;
                    }
                    if(result!=null)throw new InvalidDataException("Multiple native MonitorCamera prefabs; no first-match substitute.");
                    var s=new LiveMonitorCameraSettings();
                    r.ReadInt32();s.ClearFlags=(CameraClearFlags)r.ReadInt32();
                    s.Background=new Color(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                    // Unity2022 Camera release layout verified by typed object read in native-monitor-prefab.json.
                    r.BaseStream.Position+=64;
                    s.Rect=new Rect(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                    s.Near=r.ReadSingle();s.Far=r.ReadSingle();s.Fov=r.ReadSingle();
                    s.Orthographic=r.ReadInt32()!=0;s.OrthoSize=r.ReadSingle();s.Depth=r.ReadSingle();
                    s.CullingMask=r.ReadInt32();r.ReadInt32();r.BaseStream.Position+=12;
                    r.ReadInt32();r.ReadInt32();s.Hdr=r.ReadBoolean();r.ReadBoolean();r.ReadBoolean();r.ReadBoolean();s.OcclusionCulling=r.ReadBoolean();
                    using(var t=Reader(file.ReadObjectClass(transformId,4)))
                    {
                        t.BaseStream.Position=12;s.LocalRotation=new Quaternion(t.ReadSingle(),t.ReadSingle(),t.ReadSingle(),t.ReadSingle());
                        s.LocalPosition=new Vector3(t.ReadSingle(),t.ReadSingle(),t.ReadSingle());s.LocalScale=new Vector3(t.ReadSingle(),t.ReadSingle(),t.ReadSingle());
                    }
                    if(!(s.Near>0&&s.Far>s.Near&&s.Fov>0&&s.Fov<180)||s.Orthographic)
                        throw new InvalidDataException("Native monitor projection changed.");
                    result=s;
                }
                return result??throw new InvalidDataException("Installed MonitorCamera prefab missing.");
            }
        }
        static BinaryReader Reader(byte[] bytes)=>new BinaryReader(new MemoryStream(bytes),Encoding.UTF8);
        public void Apply(Camera camera)
        {
            camera.clearFlags=ClearFlags;camera.backgroundColor=Background;camera.rect=Rect;
            camera.nearClipPlane=Near;camera.farClipPlane=Far;camera.fieldOfView=Fov;
            camera.orthographic=Orthographic;camera.orthographicSize=OrthoSize;camera.depth=Depth;
            camera.cullingMask=CullingMask;camera.allowHDR=Hdr;camera.useOcclusionCulling=OcclusionCulling;
            camera.transform.localPosition=LocalPosition;camera.transform.localRotation=LocalRotation;camera.transform.localScale=LocalScale;
            // SetupTargetCamera0x4D94F80 explicitly disables post/depth request and MSAA, independent of main/inset owners.
            camera.allowMSAA=false;
            var extra=camera.GetUniversalAdditionalCameraData();extra.renderPostProcessing=false;
            extra.requiresDepthTexture=false;extra.requiresColorTexture=false;
        }
    }
}
