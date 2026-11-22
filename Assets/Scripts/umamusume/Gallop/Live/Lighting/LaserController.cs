using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Native is a plain owned controller, not a bundle MonoBehaviour. The bundle's AssetHolder
    // supplies Controller/Ray/Light slots in original order. Never discover rays by hierarchy order.
    public sealed class LaserController : IDisposable
    {
        public const float RAY_DISTANCE=90f; // OctoberTDI28150/native ray division0x4D7D...
        private sealed class RayOwner
        {
            public Transform Parent,Ray;
            public Renderer Renderer;
            public RendererMaterialLease Material;
            public Vector3 ParentPosition,ParentScale,RayScale;
            public Quaternion ParentRotation,RayRotation;
            public bool OriginalEnabled,Enabled;
        }
        private readonly List<RayOwner> _rays=new List<RayOwner>();
        private readonly List<Renderer> _lights=new List<Renderer>();
        private readonly List<bool> _lightEnabled=new List<bool>();
        private readonly List<RendererMaterialLease> _lightMaterials=new List<RendererMaterialLease>();
        private readonly bool[] _randomBlink=new bool[256]; // native ctor data count, initialized once from UnityEngine.Random.
        private GameObject _root;
        private Transform _controller;
        private Vector3 _position,_scale;
        private Quaternion _rotation,_controllerRotation;
        private bool _active,_ownedRoot,_initialized;
        private int _count,_raycastMask;
        private LaserUpdateInfo _info;
        public GameObject Root=>_root;
        public int RayCount=>_rays.Count;

        public void Initialize(GameObject instance,int raycastMask,Material sourceMaterial=null,bool ownsInstance=false)
        {
            if(_initialized)throw new InvalidOperationException("Laser already initialized.");
            if(instance==null)throw new ArgumentNullException(nameof(instance));
            var holder=instance.GetComponent<AssetHolder>();
            if(holder?._assetTable?.list==null)throw new InvalidOperationException("Native laser requires its AssetHolder.");
            GameObject controller=null;
            var rays=new List<GameObject>();var lights=new List<GameObject>();
            var ordered=new List<string>();var values=new Dictionary<string,UnityEngine.Object>(StringComparer.Ordinal);
            foreach(var pair in holder._assetTable.list)
            {
                if(pair==null||pair.Key==null)continue;
                if(!values.ContainsKey(pair.Key))ordered.Add(pair.Key);
                values[pair.Key]=pair.Value;
            }
            foreach(string key in ordered)
            {
                if(key=="Controller")controller=values[key] as GameObject;
                // October GetObjects<T>0xA64170 enumerates DataDic then Contains0x1CA76F0.
                // Independent searches permit a key to appear in both authored Ray/Light lists.
                if(key.Contains("Ray"))rays.Add(values[key] as GameObject);
                if(key.Contains("Light"))lights.Add(values[key] as GameObject);
            }
            if(controller==null)throw new InvalidOperationException("Native laser Controller slot missing.");
            Bind(instance,controller.transform,rays,lights,raycastMask,sourceMaterial,ownsInstance);
        }
        public void Bind(GameObject root,Transform controller,IReadOnlyList<GameObject> rays,IReadOnlyList<GameObject> lights,
            int raycastMask,Material material=null,bool ownsInstance=false)
        {
            if(_initialized)throw new InvalidOperationException("Laser already initialized.");
            if(rays==null)throw new ArgumentNullException(nameof(rays));
            _root=root??throw new ArgumentNullException(nameof(root));_controller=controller??throw new ArgumentNullException(nameof(controller));
            _raycastMask=raycastMask;_ownedRoot=ownsInstance;
            _position=root.transform.localPosition;_rotation=root.transform.localRotation;_scale=root.transform.localScale;
            _active=root.activeSelf;_controllerRotation=controller.localRotation;
            _initialized=true; // Dispose restores partial construction if an authored slot fails validation.
            foreach(var ray in rays)
            {
                if(ray==null)throw new InvalidOperationException("Missing authored laser ray slot.");
                var renderer=ray.GetComponent<Renderer>();var parent=ray.transform.parent;
                if(renderer==null||parent==null)throw new InvalidOperationException("Malformed authored laser ray.");
                _rays.Add(new RayOwner{Ray=ray.transform,Parent=parent,Renderer=renderer,ParentPosition=parent.localPosition,ParentRotation=parent.localRotation,
                    ParentScale=parent.localScale,RayScale=ray.transform.localScale,RayRotation=ray.transform.localRotation,OriginalEnabled=renderer.enabled,
                    Material=renderer.sharedMaterial!=null?AcquireMaterial(renderer,material):null});
            }
            if(lights!=null)foreach(var light in lights)
            {
                if(light==null)continue;var renderer=light.GetComponent<Renderer>();if(renderer==null)continue;
                _lights.Add(renderer);_lightEnabled.Add(renderer.enabled);
                if(renderer.sharedMaterial!=null)_lightMaterials.Add(AcquireMaterial(renderer,material));
            }
            for(int i=0;i<_randomBlink.Length;i++)_randomBlink[i]=UnityEngine.Random.Range(0,2)==0;
            _initialized=true;
        }
        private static RendererMaterialLease AcquireMaterial(Renderer renderer,Material template)
        {
            var lease=RendererMaterialLease.Acquire(renderer,0);
            try
            {
                // Native Initialize order is wash -> laser -> foot -> neon -> movie -> UV borrow.
                // Re-template only through the explicit shared-slot API, never CopyProperties on
                // a clone borrowed from another owner as a hidden Acquire fallback.
                if(template!=null)lease.ApplyNativeTemplate(template);
                if(template!=null||lease.IsFirstLease)Gallop.RenderPipeline.NativeProjectedShaderLibrary.Translate(lease.Material);
                return lease;
            }
            catch{lease.Dispose();throw;}
        }
        public static int FormationCount(LaserFormation formation)
        {
            // StaticVariableDefine.Live.LaserController.cctor0x57832E0.
            int value=(int)formation;
            if(value>=1&&value<=5)return value;
            if(value>=8&&value<=11)return value-6;
            return 0;
        }
        public static void Formation(LaserFormation formation,int index,out Vector3 position,out float interval,out float pitchRate)
        {
            // RayController.UpdateFormation0x4D851C0. Native enum holes are retained.
            position=Vector3.zero;interval=1;pitchRate=1;
            switch(formation)
            {
                case LaserFormation.One:interval=0;break;
                case LaserFormation.Linear_2:position.x=index==0?1:-1;interval=0.5f;break;
                case LaserFormation.Linear_3:position.x=index-1;break;
                case LaserFormation.Linear_4:position.x=(index&1)==0?1:-1;interval=index>1?1.5f:0.5f;if(index<=1)pitchRate=1f/3f;break;
                case LaserFormation.Linear_5:
                    if(index==0){interval=0;break;}
                    position.x=index>=3?1:-1;if((index&1)!=0)pitchRate=0.5f;else interval=2;break;
                case LaserFormation.Circle_2:position.x=index==0?1:-1;break;
                case LaserFormation.Circle_3:position=Quaternion.Euler(0,index*120f,0)*Vector3.forward;position.Normalize();break;
                case LaserFormation.Circle_4:float sign=index<=1?-1:1;if((index&1)!=0)position.z=sign;else position.x=sign;break;
                case LaserFormation.Circle_5:position=Quaternion.Euler(0,index*72f,0)*Vector3.forward;position.Normalize();break;
            }
        }
        public void UpdateInfo(ref LaserUpdateInfo info)
        {
            if(!_initialized)return;_info=info;_root.SetActive(info.isEnabledRender);if(!info.isEnabledRender)return;
            _root.transform.localPosition=info.objectPosition;_root.transform.localRotation=info.objectRotation;_root.transform.localScale=info.objectScale;
            _count=FormationCount(info.formation);
            if(_count>_rays.Count)throw new InvalidOperationException("Authored laser rig lacks rays required by formation.");
            _controller.localRotation=info.rotation*Quaternion.AngleAxis(info.degRootYaw,Vector3.up);
            for(int i=0;i<_rays.Count;i++)
            {
                var ray=_rays[i];ray.Enabled=i<_count;
                if(i>=_count)continue;
                Formation(info.formation,i,out var offset,out float interval,out float pitchRate);
                Vector3 axis=Vector3.Cross(Vector3.up,offset);
                ray.Parent.localPosition=offset*(interval*info.posInterval);
                ray.Parent.localRotation=Quaternion.AngleAxis(info.degLaserPitch*pitchRate,axis);
            }
            foreach(var light in _lights)if(light!=null)light.enabled=!info.IsDisabledRootLight&&info.formation!=LaserFormation.Off;
            ApplyBlink(info.blink,info.blinkPeroid>0?(int)(info.ProgressTime/info.blinkPeroid):info.ProgressFrame);
        }
        private void ApplyBlink(LaserBlink blink,int iterations)
        {
            // Native replays from key start each evaluation, so reverse seeks have no hysteresis.
            bool initial=blink!=LaserBlink.AscendingOn&&blink!=LaserBlink.DescendingOn;
            for(int i=0;i<_count;i++)_rays[i].Enabled=initial;
            if(blink==LaserBlink.None)return;
            int cursor=0;
            for(int step=0;step<iterations;step++)
            {
                for(int i=0;i<_count;i++)
                {
                    var ray=_rays[i];
                    switch(blink)
                    {
                        case LaserBlink.All:ray.Enabled=!ray.Enabled;break;
                        case LaserBlink.Random:ray.Enabled=!ray.Enabled&&_randomBlink[(i+_count*step)%_randomBlink.Length];break;
                        case LaserBlink.AscendingOn:ray.Enabled=i==cursor;break;
                        case LaserBlink.DescendingOn:ray.Enabled=_count-i-1==cursor;break;
                        case LaserBlink.AscendingOff:ray.Enabled=i!=cursor;break;
                        case LaserBlink.DescendingOff:ray.Enabled=_count-i-1!=cursor;break;
                    }
                }
                cursor=_count>1?(cursor+1)%_count:0;
            }
        }
        public void Publish(Camera camera)
        {
            if(!_initialized||!_root.activeInHierarchy||camera==null)return;
            foreach(var ray in _rays)
            {
                ray.Renderer.enabled=ray.Enabled;
                if(!ray.Enabled)continue;
                // Native resets local rotation, faces camera about the beam's world up axis,
                // then resets scale before occlusion. This is not a camera-facing flare quad.
                ray.Ray.localRotation=Quaternion.identity;
                Vector3 axis=ray.Ray.up;
                Vector3 toCamera=camera.transform.position-ray.Ray.position;
                Vector3 forward=toCamera-axis*Vector3.Dot(toCamera,axis);
                if(forward.sqrMagnitude>0)ray.Ray.rotation=Quaternion.LookRotation(forward,axis);
                ray.Ray.localScale=Vector3.one;
                if(_info.IsEnabledRaycast&&_info.RaycastDistance>0.000001f&&Physics.Raycast(ray.Ray.position,ray.Ray.up,out var hit,_info.RaycastDistance,_raycastMask))
                {var scale=ray.Ray.localScale;scale.y=hit.distance/RAY_DISTANCE;ray.Ray.localScale=scale;}
            }
        }
        public void Dispose()
        {
            if(!_initialized)return;
            foreach(var ray in _rays)
            {
                ray.Material?.Dispose();
                if(ray.Ray!=null){ray.Ray.localRotation=ray.RayRotation;ray.Ray.localScale=ray.RayScale;}
                if(ray.Parent!=null){ray.Parent.localPosition=ray.ParentPosition;ray.Parent.localRotation=ray.ParentRotation;ray.Parent.localScale=ray.ParentScale;}
                if(ray.Renderer!=null)ray.Renderer.enabled=ray.OriginalEnabled;
            }
            for(int i=0;i<_lights.Count;i++)if(_lights[i]!=null)_lights[i].enabled=_lightEnabled[i];
            foreach(var lease in _lightMaterials)lease.Dispose();_lightMaterials.Clear();_lights.Clear();_rays.Clear();
            if(_controller!=null)_controller.localRotation=_controllerRotation;
            if(_root!=null)
            {
                if(_ownedRoot)UnityEngine.Rendering.CoreUtils.Destroy(_root);
                else{_root.transform.localPosition=_position;_root.transform.localRotation=_rotation;_root.transform.localScale=_scale;_root.SetActive(_active);}
            }
            _root=null;_initialized=false;
        }
    }
}
