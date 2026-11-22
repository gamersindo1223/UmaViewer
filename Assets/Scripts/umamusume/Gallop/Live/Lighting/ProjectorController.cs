using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Mesh projector rig (not CustomProjector). October UpdateStatus0x4D9A960,
    // UpdateAnimation0x4D9A470; renderer enabled only when texture and motion exist.
    public sealed class ProjectorController : MonoBehaviour
    {
        [SerializeField] private string _projectorName = string.Empty;
        [SerializeField] private Texture[] _projectorTextureArray;
        private int _projectorNameHash;
        private Renderer[] _renderers;
        private Animation _animation;
        private readonly List<string> _clips = new List<string>();
        private readonly List<RendererMaterialLease> _leases = new List<RendererMaterialLease>();
        private readonly List<bool> _initialEnabled = new List<bool>();
        private Vector3 _initialPosition,_initialScale;
        private Quaternion _initialRotation;
        private bool _initialized;
        private string _originalName;
        public string ProjectorName => string.IsNullOrEmpty(_projectorName) ? name : _projectorName;
        public Texture[] ProjectorTextureArray { get => _projectorTextureArray; set => _projectorTextureArray = value; }
        public int NameHash => _projectorNameHash;
        public void Initialize(string projectorName = null)
        {
            if(_initialized)return;
            _originalName=_projectorName;
            if(projectorName!=null)_projectorName=projectorName;
            if(string.IsNullOrEmpty(_projectorName))_projectorName=name;
            _projectorNameHash=LiveBgColor2Evaluator.NameHash(_projectorName);
            _initialPosition=transform.localPosition;_initialRotation=transform.localRotation;_initialScale=transform.localScale;
            _renderers=GetComponentsInChildren<Renderer>(true);
            foreach(var renderer in _renderers)
            {
                _initialEnabled.Add(renderer.enabled);renderer.enabled=false;
                if(renderer.sharedMaterial!=null)_leases.Add(RendererMaterialLease.Acquire(renderer,0));
            }
            _animation=GetComponent<Animation>();
            if(_animation!=null)foreach(AnimationState state in _animation)_clips.Add(state.name);
            _initialized=true;
        }
        public bool UpdateStatus(ref ProjectorUpdateInfo info)
        {
            if(!_initialized||info.nameHash!=_projectorNameHash)return false;
            transform.localPosition=info.position;
            transform.localEulerAngles=new Vector3(0,info.rotate%360f,0);
            transform.localScale=new Vector3(info.size.x,1,info.size.y);
            Texture texture=_projectorTextureArray!=null&&(uint)info.materialId<_projectorTextureArray.Length?_projectorTextureArray[info.materialId]:null;
            bool materialReady=texture!=null&&_leases.Count>0;
            if(materialReady)foreach(var lease in _leases)
            {
                if(!lease.IsAlive)continue;
                var m=lease.Material;
                m.SetTexture("_MainTex",texture);
                if(m.HasProperty("_MulColor0"))m.SetColor("_MulColor0",info.color1);
                if(m.HasProperty("_ColorPower"))m.SetFloat("_ColorPower",info.power);
                NativeProjectionConsumer.ApplyBlend(m,info.LightBlendMode);
            }
            bool animationReady=_animation!=null&&(uint)info.motionId<_clips.Count;
            if(animationReady)
            {
                string clip=_clips[info.motionId];var state=_animation[clip];
                _animation.Stop();state.enabled=true;state.weight=1;state.time=info.progressTime*info.speed;
                _animation.Sample();state.enabled=false;
            }
            foreach(var renderer in _renderers)if(renderer!=null)renderer.enabled=materialReady&&animationReady;
            return materialReady&&animationReady;
        }
        public void Release()
        {
            if(!_initialized)return;
            for(int i=0;i<_renderers.Length;i++)if(_renderers[i]!=null)_renderers[i].enabled=_initialEnabled[i];
            for(int i=_leases.Count-1;i>=0;i--)_leases[i].Dispose();_leases.Clear();_initialEnabled.Clear();_clips.Clear();
            transform.localPosition=_initialPosition;transform.localRotation=_initialRotation;transform.localScale=_initialScale;
            _projectorName=_originalName;_projectorNameHash=LiveBgColor2Evaluator.NameHash(ProjectorName);_initialized=false;
        }
        private void OnDestroy(){Release();}
    }
}
