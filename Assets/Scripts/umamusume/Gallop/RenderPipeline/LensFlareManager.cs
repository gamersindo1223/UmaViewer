using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.RenderPipeline
{
    /// <summary>Native flare registration, per-camera ray jobs/fade and atlas instancing.</summary>
    public sealed class LensFlareManager : IDisposable
    {
        public readonly struct Tick
        {
            public readonly long Sequence;
            public readonly float DeltaTime;
            public Tick(long sequence, float deltaTime)
            {
                if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
                    throw new ArgumentOutOfRangeException(nameof(deltaTime));
                Sequence = sequence; DeltaTime = deltaTime;
            }
        }

        public readonly struct Observation
        {
            public readonly long Tick;
            public readonly int Advances, RayCount, DrawCount, ElementCount;
            public readonly bool Pending;
            internal Observation(CameraState state)
            { Tick = state.Tick; Advances = state.Advances; RayCount = state.LastRayCount; DrawCount = state.DrawCount; ElementCount = state.ElementCount; Pending = state.Pending; }
        }

        private sealed class Registration
        {
            public CustomLensFlare Flare;
            public Texture Texture;
            public int Pool;
        }
        private sealed class TexturePool
        {
            public Texture Texture;
            public int References;
        }
        internal struct PendingRay
        {
            public int Handle;
            public CustomLensFlare Flare;
            public float Step;
        }
        internal struct FlareSnapshot
        {
            public CustomLensFlare Source;
            public LensFlareData Data;
            public Vector3 Position;
            public Color Color;
            public float Brightness;
            public bool Enabled, Directional;
        }
        internal sealed class CameraState : IDisposable
        {
            public Camera Camera;
            public FlareLayer Layer;
            public bool Mirror, HasTick, Pending;
            public long Tick;
            public int Advances, LastRayCount, DrawCount, ElementCount;
            public readonly List<float> Visibility = new List<float>(128);
            public readonly List<FlareSnapshot> Snapshots = new List<FlareSnapshot>(128);
            public readonly List<PendingRay> RayOwners = new List<PendingRay>(300);
            public NativeArray<RaycastCommand> Commands;
            public NativeArray<RaycastHit> Hits;
            public JobHandle Job;
            public void Complete() { if (Pending) Job.Complete(); }
            public void Dispose()
            {
                Complete(); Pending = false;
                if (Commands.IsCreated) Commands.Dispose();
                if (Hits.IsCreated) Hits.Dispose();
                RayOwners.Clear(); Visibility.Clear(); Snapshots.Clear();
            }
        }

        private readonly List<Registration> _flares = new List<Registration>(128);
        private readonly List<TexturePool> _textures = new List<TexturePool>(16);
        private readonly Dictionary<Camera, CameraState> _cameras = new Dictionary<Camera, CameraState>(16);
        private readonly List<RaycastCommand> _commands = new List<RaycastCommand>(300);
        private readonly List<Camera> _deadCameras = new List<Camera>();
        private readonly Matrix4x4[] _matrices = new Matrix4x4[NativeFlareGeometry.InstancesPerDraw];
        private readonly Vector4[] _colors = new Vector4[NativeFlareGeometry.InstancesPerDraw];
        private readonly Vector4[] _uv = new Vector4[NativeFlareGeometry.InstancesPerDraw];
        private readonly Vector4[] _sizes = new Vector4[NativeFlareGeometry.InstancesPerDraw];
        private readonly MaterialPropertyBlock _block = new MaterialPropertyBlock();
        private Mesh _mesh;
        private bool _disposed;
        private int _registeredCount;
        private static readonly int MainTex = Shader.PropertyToID("_MainTex"), ColorId = Shader.PropertyToID("_Color"),
            UvId = Shader.PropertyToID("_UV"), SizeId = Shader.PropertyToID("_Size"), TextureSt = Shader.PropertyToID("_MainTex_ST");

        // Native GraphicSettings.GetCullingLayer(LayerSyetemUI=18), never 1<<enumOrdinal.
        // The stage's native layer context supplies the mapped bitmask (port TagManager names differ).
        public int SystemUiLayerMask { get; }
        public bool Enabled { get; set; } = true;
        public bool IsEnable => !_disposed && Enabled && _registeredCount > 0;
        public int RegisteredCount => _registeredCount;
        public int CameraCount => _cameras.Count;
        public int TexturePoolCount { get { int count = 0; foreach (var pool in _textures) if (pool != null) count++; return count; } }
        public bool HasNativeTopology => _mesh != null;

        public LensFlareManager(int systemUiLayerMask)
        {
            SystemUiLayerMask = systemUiLayerMask;
            SetNativeTopology(NativeFlareGeometry.Topology);
        }

        // Native Initialize0x50CAF00's six-index field template, independently linked through
        // two metadata prefix oracles; see NativeFlareGeometry.Topology provenance.
        public void SetNativeTopology(IReadOnlyList<int> indices)
        {
            ThrowIfDisposed();
            if (indices == null || indices.Count != 6) throw new ArgumentException("Native flare topology contains six indices.", nameof(indices));
            var triangles = new int[6];
            for (int i = 0; i < triangles.Length; i++)
            {
                if (indices[i] < 0 || indices[i] >= 4) throw new ArgumentOutOfRangeException(nameof(indices));
                triangles[i] = indices[i];
            }
            CoreUtils.Destroy(_mesh);
            _mesh = new Mesh { name = "NativeLensFlare.ZeroVertices", hideFlags = HideFlags.HideAndDontSave };
            _mesh.vertices = new Vector3[4]; // native Initialize: all four positions exactly zero.
            _mesh.SetTriangles(triangles, 0, false);
            _mesh.UploadMeshData(true);
        }

        public void AddFlare(CustomLensFlare flare, out int handleId, out int poolHandle)
        {
            ThrowIfDisposed();
            if (flare == null) throw new ArgumentNullException(nameof(flare));
            if (ReferenceEquals(flare.Manager, this) && IsRegistered(flare))
            { handleId = flare.HandleID; poolHandle = flare.PoolHandle; return; }
            if (flare.Manager != null && !ReferenceEquals(flare.Manager, this))
                throw new InvalidOperationException("A flare belongs to one render session at a time.");
            int slot = _flares.FindIndex(x => x == null);
            if (slot < 0)
            {
                slot = _flares.Count; _flares.Add(null);
                foreach (var camera in _cameras.Values) { camera.Visibility.Add(0f); camera.Snapshots.Add(default); }
            }
            else foreach (var camera in _cameras.Values) { camera.Visibility[slot] = 0f; camera.Snapshots[slot] = default; }
            var texture = flare.Flare != null ? flare.Flare.Texture : null;
            poolHandle = RetainTexture(texture);
            _flares[slot] = new Registration { Flare = flare, Texture = texture, Pool = poolHandle };
            _registeredCount++;
            handleId = slot;
            flare.SetHandles(this, slot, poolHandle);
        }
        private bool IsRegistered(CustomLensFlare flare)
        {
            int i = flare.HandleID;
            return i >= 0 && i < _flares.Count && _flares[i]?.Flare == flare;
        }
        public void RemoveFlare(CustomLensFlare flare)
        {
            if (ReferenceEquals(flare, null) || !IsRegistered(flare)) return;
            int handle = flare.HandleID;
            ReleaseTexture(_flares[handle].Pool); _flares[handle] = null; _registeredCount--;
            foreach (var camera in _cameras.Values) camera.Visibility[handle] = 0f;
            flare.Detached(this);
        }
        public void ResetVisibility(CustomLensFlare flare)
        {
            if (!IsRegistered(flare)) return;
            foreach (var state in _cameras.Values) state.Visibility[flare.HandleID] = 0f;
        }
        public void Invalidate(CustomLensFlare flare)
        {
            if (!IsRegistered(flare)) return;
            var entry = _flares[flare.HandleID];
            Texture texture = flare.Flare != null ? flare.Flare.Texture : null;
            if (texture == entry.Texture) return;
            ReleaseTexture(entry.Pool); entry.Texture = texture; entry.Pool = RetainTexture(texture);
            flare.SetHandles(this, flare.HandleID, entry.Pool);
            ResetVisibility(flare);
        }
        private int RetainTexture(Texture texture)
        {
            if (texture == null) return -1;
            for (int i = 0; i < _textures.Count; i++)
                if (_textures[i]?.Texture == texture) { _textures[i].References++; return i; }
            int slot = _textures.FindIndex(x => x == null);
            if (slot < 0) { slot = _textures.Count; _textures.Add(null); }
            _textures[slot] = new TexturePool { Texture = texture, References = 1 }; return slot;
        }
        private void ReleaseTexture(int pool)
        {
            if (pool >= 0 && pool < _textures.Count && _textures[pool] != null && --_textures[pool].References <= 0)
                _textures[pool] = null; // borrowed textures remain owned by the asset/session provider.
        }

        public bool AddCamera(Camera camera, bool mirror = false)
        {
            ThrowIfDisposed();
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (_cameras.TryGetValue(camera, out var existing)) { existing.Mirror = mirror; return true; }
            if (!camera.TryGetComponent<FlareLayer>(out var layer)) return false; //0x50CA030 native admission.
            var state = new CameraState { Camera = camera, Layer = layer, Mirror = mirror };
            for (int i = 0; i < _flares.Count; i++) { state.Visibility.Add(0f); state.Snapshots.Add(default); }
            _cameras.Add(camera, state); return true;
        }
        public void RemoveCamera(Camera camera)
        {
            if (ReferenceEquals(camera, null) || !_cameras.TryGetValue(camera, out var state)) return;
            state.Dispose(); _cameras.Remove(camera);
        }
        public bool CanRender(Camera camera)
            => IsEnable && camera != null && _cameras.TryGetValue(camera, out var state) && state.Layer != null && state.Layer.enabled;
        public bool IsMirror(Camera camera) => camera != null && _cameras.TryGetValue(camera, out var state) && state.Mirror;
        public float Visibility(Camera camera, CustomLensFlare flare)
            => camera != null && flare != null && IsRegistered(flare) && _cameras.TryGetValue(camera, out var state)
                ? state.Visibility[flare.HandleID] : 0f;
        public bool TryObserve(Camera camera, out Observation result)
        {
            if (camera != null && _cameras.TryGetValue(camera, out var state)) { result = new Observation(state); return true; }
            result = default; return false;
        }

        // Sequence is the session's explicit native render/update tick, NOT Time.frameCount.
        // Native advances on each Start/End pair using Time.deltaTime. A manual observational
        // capture must reuse the published sequence; normal playback supplies the next sequence.
        public bool StartUpdateFlare(Camera camera, Tick tick)
        {
            ThrowIfDisposed(); PruneCameras();
            if (!CanRender(camera)) return false;
            var state = _cameras[camera];
            if (state.HasTick && state.Tick == tick.Sequence) return false;
            EndUpdateFlare(camera);
            state.Tick = tick.Sequence; state.HasTick = true; state.Advances++;
            state.RayOwners.Clear(); _commands.Clear();
            Vector3 cameraPosition = camera.transform.position;
            for (int i = 0; i < _flares.Count; i++)
            {
                var entry = _flares[i]; if (entry == null) continue;
                var flare = entry.Flare;
                if (flare == null) continue;
                Invalidate(flare);
                state.Snapshots[i] = new FlareSnapshot { Source = flare, Data = flare.Flare,
                    Position = flare.IsDirectional ? flare.CacheTransform.TransformDirection(Vector3.back) : flare.CacheTransform.position,
                    Color = flare.Color, Brightness = flare.Brightness,
                    Enabled = flare.isActiveAndEnabled, Directional = flare.IsDirectional };
                if (!state.Snapshots[i].Enabled) { state.Visibility[i] = 0f; continue; }
                bool infinite = flare.IsDirectional;
                Vector3 position = infinite ? flare.CacheTransform.TransformDirection(Vector3.back) : flare.CacheTransform.position;
                Vector3 viewport = camera.WorldToViewportPoint(infinite ? cameraPosition + position : position);
                float step = tick.DeltaTime * flare.FadeSpeed;
                if (!NativeFlareGeometry.Ray(cameraPosition, camera.farClipPlane, position, viewport, infinite, out var direction, out float distance))
                { state.Visibility[i] = Mathf.Max(0f, state.Visibility[i] - step * 0.5f); continue; }
                int mask = ~(SystemUiLayerMask | flare.IgnoreLayers.value);
                // The camera culling mask is not an occlusion filter. Triggers/backfaces follow
                // RaycastCommand's native defaults, no arbitrary actor/rig ignore workaround.
                _commands.Add(new RaycastCommand(cameraPosition, direction,
                    new QueryParameters(mask, false, QueryTriggerInteraction.UseGlobal, false), distance));
                state.RayOwners.Add(new PendingRay { Handle = i, Flare = flare, Step = step });
            }
            int rayCount = _commands.Count;
            state.LastRayCount = rayCount;
            if (rayCount == 0) return true;
            state.Commands = new NativeArray<RaycastCommand>(rayCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            for (int i = 0; i < rayCount; i++) state.Commands[i] = _commands[i];
            state.Hits = new NativeArray<RaycastHit>(rayCount, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            state.Job = RaycastCommand.ScheduleBatch(state.Commands, state.Hits, 1, 1);
            state.Pending = true; return true;
        }
        public void EndUpdateFlare(Camera camera)
        {
            if (camera == null || !_cameras.TryGetValue(camera, out var state) || !state.Pending) return;
            state.Complete();
            try
            {
                for (int i = 0; i < state.RayOwners.Count; i++)
                {
                    var pending = state.RayOwners[i];
                    if (pending.Handle >= _flares.Count || _flares[pending.Handle]?.Flare != pending.Flare
                        || pending.Flare == null || !state.Snapshots[pending.Handle].Enabled) continue;
                    float previous = state.Visibility[pending.Handle];
                    state.Visibility[pending.Handle] = state.Hits[i].collider == null
                        ? Mathf.Min(1f, previous + pending.Step) : Mathf.Max(0f, previous - pending.Step * 0.5f);
                }
            }
            finally
            {
                state.Commands.Dispose(); state.Hits.Dispose(); state.Pending = false; state.RayOwners.Clear();
            }
        }

        // CommandBuffer snapshots each property block. Reverse camera render order cannot replace
        // queued transforms, color/UV/size arrays or texture. No RTs are owned by this additive pass.
        public int RecordGeometry(CommandBuffer cmd, Camera camera, Material material,
            Matrix4x4 view, Matrix4x4 projection, bool useFog, float fogDensity)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (!CanRender(camera) || material == null) return 0;
            if (_mesh == null) throw new InvalidOperationException("Native flare topology must be installed before rendering.");
            EndUpdateFlare(camera);
            var state = _cameras[camera]; state.DrawCount = state.ElementCount = 0;
            cmd.SetViewProjectionMatrices(Matrix4x4.identity, projection);
            for (int pool = 0; pool < _textures.Count; pool++)
            {
                var texture = _textures[pool]?.Texture; if (texture == null) continue;
                int count = 0;
                for (int handle = 0; handle < _flares.Count; handle++)
                {
                    var registration = _flares[handle];
                    if (registration == null || registration.Pool != pool) continue;
                    var flare = registration.Flare;
                    var snapshot = state.Snapshots[handle];
                    if (flare == null || snapshot.Source != flare || !snapshot.Enabled || !flare.gameObject.activeInHierarchy
                        || !(state.Visibility[handle] > 0f)) continue;
                    var data = snapshot.Data;
                    if (data == null || data.ElementArray == null || data.Texture == null) continue;
                    foreach (var source in data.ElementArray)
                    {
                        var element = NativeFlareGeometry.Build(source, data.TextureLayout, texture.width, texture.height,
                            view, snapshot.Position, snapshot.Directional, camera.nearClipPlane,
                            state.Visibility[handle] * snapshot.Brightness, snapshot.Color, data.UseFog && useFog, fogDensity);
                        _matrices[count] = Matrix4x4.Translate(element.Position);
                        _colors[count] = element.Color; _uv[count] = element.UV;
                        _sizes[count] = new Vector4(element.Size.x, element.Size.y, 0, 0);
                        state.ElementCount++; count++;
                        if (count == _matrices.Length) { Draw(cmd, material, texture, count); state.DrawCount++; count = 0; }
                    }
                }
                if (count > 0) { Draw(cmd, material, texture, count); state.DrawCount++; }
            }
            cmd.SetViewProjectionMatrices(view, projection);
            return state.ElementCount;
        }
        private void Draw(CommandBuffer cmd, Material material, Texture texture, int count)
        {
            _block.Clear(); _block.SetTexture(MainTex, texture); _block.SetVector(TextureSt, new Vector4(1, 1, 0, 0));
            if (SystemInfo.supportsInstancing)
            {
                _block.SetVectorArray(ColorId, _colors); _block.SetVectorArray(UvId, _uv); _block.SetVectorArray(SizeId, _sizes);
                cmd.DrawMeshInstanced(_mesh, 0, material, 0, _matrices, count, _block);
            }
            else
            {
                // Shader bundle carries the non-INSTANCING_ON program as well (VS2/PS5).
                for (int i = 0; i < count; i++)
                {
                    _block.SetVector(ColorId, _colors[i]); _block.SetVector(UvId, _uv[i]); _block.SetVector(SizeId, _sizes[i]);
                    cmd.DrawMesh(_mesh, _matrices[i], material, 0, 0, _block);
                }
            }
        }
        private void PruneCameras()
        {
            _deadCameras.Clear();
            foreach (var pair in _cameras) if (pair.Key == null) _deadCameras.Add(pair.Key);
            foreach (var camera in _deadCameras) RemoveCamera(camera);
        }
        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(nameof(LensFlareManager)); }
        public void Dispose()
        {
            if (_disposed) return;
            foreach (var camera in _cameras.Values) camera.Dispose(); _cameras.Clear();
            foreach (var flare in _flares) if (flare?.Flare != null) flare.Flare.Detached(this);
            _flares.Clear(); _textures.Clear(); _registeredCount = 0;
            CoreUtils.Destroy(_mesh); _mesh = null; _disposed = true;
        }
    }
}
