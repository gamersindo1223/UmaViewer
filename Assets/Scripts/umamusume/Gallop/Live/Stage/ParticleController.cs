using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>October native stage particle group (TDI28226), distinct from timeline EFFECT.
    /// Initialization owns the group's real playStatus; stage pause never infers it from isPlaying.
    /// No implicit Unity Update clock: Stage owns AlterUpdate and the exact group array.</summary>
    [AddComponentMenu("")]
    public class ParticleController : MonoBehaviour, IDisposable
    {
        public enum Status { Stop = 0, Playing = 1, Pause = 2 }
        private sealed class ParticleData
        {
            public ParticleSystem ParticleSystem;
            public float StartEmissionRate;
            public Renderer Renderer;
        }
        [SerializeField, Range(0, 100)] private float _playSpeed = 1f; // ctor0x4D99BFD
        private ParticleData[] _particleDataArray;
        private readonly List<RendererMaterialLease> materials = new List<RendererMaterialLease>();
        private readonly Dictionary<int, ParticleData> _particleDictionary = new Dictionary<int, ParticleData>();
        private UnityEngine.MaterialPropertyBlock _materialPropertyBlock;
        private int _nameHash;
        private float _timer;
        private bool _isPause, _isInitialized, disposed;
        public bool PauseOnStart { get; set; } = true; // ctor0x4D99C32, NOT the stage-pause flag.
        public Status playStatus { get; protected set; }
        public bool IsInitialized => _isInitialized;
        public bool IsPaused => _isPause;
        public bool IsDisposed => disposed;
        public int ParticleCount => _particleDataArray != null ? _particleDataArray.Length : 0;
        public int NameHash => _nameHash;
        public float Timer => _timer;
        public float PlaySpeed { get => _playSpeed; set => _playSpeed = value; }
        private static readonly int TimerId = Shader.PropertyToID("_Timer"); // ShaderManager325
        private static readonly int FlickerLightId = Shader.PropertyToID("_FlickerLightRate"); //328
        private static readonly int FlickerDarkId = Shader.PropertyToID("_FlickerDarkRate"); //329

        public void Initialize() => Initialize(null);
        public void Initialize(Action<Material> translateMaterial)
        {
            RequireAlive();
            if (!gameObject.scene.IsValid()) throw new InvalidOperationException("Initialize an instantiated stage particle controller, not a prefab asset.");
            RequireStageOwned(transform);
            //0x4D98BFB→GameObject.GetComponentsInChildren<T>()0xACA650: recursive,
            // includeInactive=false. Only THIS explicit native controller root is searched.
            var systems = gameObject.GetComponentsInChildren<ParticleSystem>();
            if (systems == null || systems.Length == 0) return;
            foreach (var system in systems) RequireStageOwned(system.transform);
            // Validate the complete native Add keyset before borrowing any renderer slots.
            // Reinitializing the same named systems would also collide in native's retained
            // dictionary; fail without destroying this owner's already published state.
            var incomingNames = new HashSet<int>();
            foreach (var system in systems)
            {
                int hash = LiveBgColor2Evaluator.NameHash(system.name);
                if (!incomingNames.Add(hash) || _particleDictionary.ContainsKey(hash))
                    throw new ArgumentException("Duplicate native particle name/hash in the initialized group: " + system.name);
            }
            var data = new ParticleData[systems.Length];
            try
            {
                for (int i = 0; i < systems.Length; i++)
                {
                    var system = systems[i]; var renderer = system.GetComponent<Renderer>();
                    data[i] = new ParticleData { ParticleSystem = system, Renderer = renderer };
                    // Native0x4D98D14..DAF clones only the first shared material. Reuse
                    // the viewer's coordinated slot lease; do not clone over another owner.
                    if (renderer != null && renderer.sharedMaterial != null)
                    {
                        var lease = RendererMaterialLease.Acquire(renderer, 0); materials.Add(lease);
                        if (lease.IsFirstLease) translateMaterial?.Invoke(lease.Material);
                    }
                    //0x4D98E71 is Dictionary<int,ParticleData>.Add: duplicate names/hash
                    // collisions are invalid input, not a last-wins replacement.
                    _particleDictionary.Add(LiveBgColor2Evaluator.NameHash(system.name), data[i]);
                }
                _particleDataArray = data;
                PlayEmit();
                if (PauseOnStart) PauseEmit();
                _materialPropertyBlock = new UnityEngine.MaterialPropertyBlock();
                _nameHash = LiveBgColor2Evaluator.NameHash(gameObject.name.Replace("(Clone)", ""));
                _timer = 0; _isInitialized = true;
            }
            catch { ReleaseMaterials(); _particleDataArray = null; _particleDictionary.Clear(); _isInitialized = false; throw; }
        }

        internal static void RequireStageOwned(Transform node)
        {
            for (var current = node; current != null; current = current.parent)
                if (current.GetComponent<LiveNativeEffectRoot>() != null)
                    throw new InvalidOperationException("A stage particle/animation owner cannot adopt a separately owned timeline EFFECT root.");
        }
        private void RequireAlive()
        {
            if (disposed) throw new ObjectDisposedException(nameof(ParticleController));
        }
        private static ParticleSystem RequireSystem(ParticleData data)
        {
            if (data == null || data.ParticleSystem == null)
                throw new InvalidOperationException("The native stage particle group lost one of its initialized systems.");
            return data.ParticleSystem;
        }
        private static void SetEmissionConstant(ParticleSystem system, float constant)
        {
            var emission = system.emission;
            var rate = emission.rateOverTime;
            // Native0xD76350 is MinMaxCurve.set_constantMax, not set_constant:
            // preserve constantMin, mode, multiplier and authored curves.
            rate.constantMax = constant;
            emission.rateOverTime = rate;
        }

        //0x4D994E0. isPlaying is used ONLY for individual initialization/emit operations;
        // the native group status is assigned explicitly after the loop, never inferred.
        public void PlayEmit()
        {
            RequireAlive();
            if (_particleDataArray == null || playStatus != Status.Stop) return;
            foreach (var data in _particleDataArray)
            {
                var system = RequireSystem(data);
                if (system.isPlaying) continue;
                var main = system.main; main.simulationSpeed = _playSpeed;
                data.StartEmissionRate = system.emission.rateOverTime.constantMax;
                system.Play(); // Native no-argument overload includes children.
            }
            playStatus = Status.Playing;
        }
        //0x4D992F0: suppress emission without freezing existing particles or changing _isPause.
        public void PauseEmit()
        {
            RequireAlive();
            if (_particleDataArray == null || playStatus != Status.Playing) return;
            foreach (var data in _particleDataArray)
            {
                var system = RequireSystem(data);
                if (system.isPlaying) SetEmissionConstant(system, 0);
            }
            playStatus = Status.Pause;
        }
        public void ResumeEmit()
        {
            RequireAlive();
            if (_particleDataArray == null || playStatus != Status.Pause) return;
            foreach (var data in _particleDataArray)
            {
                var system = RequireSystem(data);
                if (system.isPlaying) SetEmissionConstant(system, data.StartEmissionRate);
            }
            playStatus = Status.Playing; //0x4D9979F
        }
        public void StopEmit()
        {
            RequireAlive();
            if (_particleDataArray == null || playStatus == Status.Stop) return;
            foreach (var data in _particleDataArray)
            {
                var system = RequireSystem(data);
                if (system.isPlaying) system.Stop();
            }
            playStatus = Status.Stop; //0x4D998FF; _isPause is not reset.
        }
        public void Pause()
        {
            RequireAlive();
            if (_particleDataArray == null || playStatus == Status.Stop || _isPause) return;
            foreach (var data in _particleDataArray) RequireSystem(data).Pause();
            _isPause = true; //0x4D994BC, after every system, independent of emission status.
        }
        public void Resume()
        {
            RequireAlive();
            if (_particleDataArray == null || playStatus == Status.Stop || !_isPause) return;
            foreach (var data in _particleDataArray) RequireSystem(data).Play();
            _isPause = false; //0x4D9983C. No rate/speed/status restoration or rewind.
        }
        public void AlterUpdate(float deltaTime)
        {
            RequireAlive();
            if (!_isInitialized || _particleDataArray == null || playStatus == Status.Stop) return;
            _timer += _isPause ? 0f : deltaTime;
            //0x4D98A79..AE1: publish timer even while paused; no second simulation call.
            _materialPropertyBlock.SetFloat(TimerId, _timer);
            foreach (var data in _particleDataArray)
            {
                if (data.Renderer == null) throw new InvalidOperationException("Native particle timer requires the initialized renderer.");
                data.Renderer.SetPropertyBlock(_materialPropertyBlock);
            }
        }
        public void UpdateFromTimeline(ref ParticleUpdateInfo info)
        {
            RequireAlive();
            //0x4D99920: group-name match fans out; otherwise a precise child-name hash.
            // These authored rate updates do not change playStatus/_isPause.
            if (info.TimelineNameHash == _nameHash)
            {
                if (_particleDataArray != null)
                    foreach (var data in _particleDataArray) SetEmissionConstant(RequireSystem(data), info.EmissionRate);
            }
            else if (_particleDictionary.TryGetValue(info.TimelineNameHash, out var target))
                SetEmissionConstant(RequireSystem(target), info.EmissionRate);
        }
        public void UpdateGroupFromTimeline(ref ParticleGroupUpdateInfo info)
        {
            RequireAlive();
            if (info.TimelineNameHash != _nameHash || _particleDataArray == null) return;
            _materialPropertyBlock.SetFloat(FlickerLightId, info.FlickerLightRate);
            _materialPropertyBlock.SetFloat(FlickerDarkId, info.FlickerDarkRate);
        }
        private void ReleaseMaterials()
        {
            for (int i = materials.Count - 1; i >= 0; i--) materials[i].Dispose();
            materials.Clear();
        }
        public void Dispose()
        {
            if (disposed) return;
            disposed = true;
            // Native OnDestroy0x4D991C0 releases material instances, not an implicit Resume.
            // These are owned scene roots; their destruction owns particle/MPB destruction.
            ReleaseMaterials(); _particleDictionary.Clear(); _particleDataArray = null;
            _materialPropertyBlock = null; _isInitialized = false;
        }
        public void OnDestroy() => Dispose();
    }
}

namespace Gallop.Live.Cutt
{
    // October TDI28560/TDI28559; channel dispatch remains the central timeline owner's job.
    public struct ParticleUpdateInfo
    {
        public int TimelineNameHash;
        public float EmissionRate;
    }
    public struct ParticleGroupUpdateInfo
    {
        public int TimelineNameHash;
        public float FlickerLightRate;
        public float FlickerDarkRate;
    }
}
