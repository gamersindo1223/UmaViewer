using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop.Live
{
    public interface ILiveProjectionAssets
    {
        Texture ResolveTexture(ProjectedContentType content, int authoredTextureId);
    }
    public interface ILiveProjectionActors
    {
        bool TryGetPosition(int originalSlot, out Vector3 position);
        IReadOnlyList<Renderer> Renderers { get; }
    }

    public interface ILiveProjectionReceiverMetadata
    {
        Material GetNativeMaterial(Renderer renderer, int slot);
    }

    /// <summary>Owns authored projector consumers, receiver material snapshots and camera admission.</summary>
    public sealed class LiveProjectedLightingSession : IDisposable
    {
        private sealed class Binding
        {
            public ILiveProjector Projector;
            public Vector3 Position, Scale;
            public Quaternion Rotation;
            public bool Enabled;
            public float Time;
            public int Hash;
            public Action Restore;
        }
        private readonly Dictionary<int, List<Binding>> _byName = new Dictionary<int, List<Binding>>();
        private readonly List<Binding> _projectors = new List<Binding>();
        private readonly List<Renderer> _stageRenderers = new List<Renderer>();
        private readonly HashSet<Camera> _cameras = new HashSet<Camera>();
        private readonly Dictionary<(Camera, ILiveProjector, Renderer, int), Material> _drawMaterials = new Dictionary<(Camera, ILiveProjector, Renderer, int), Material>();
        private readonly Dictionary<(Material, Shader), (bool receiverPass, int cutoffType)> _receiverMaterialCache = new Dictionary<(Material, Shader), (bool, int)>();
        private static readonly int IdCutoffType = Shader.PropertyToID("_CutoffType");
        private static readonly int IdCutoffTex = Shader.PropertyToID("_CutoffTex");
        private static readonly int IdCutoff = Shader.PropertyToID("_Cutoff");
        private static readonly int IdMainTex = Shader.PropertyToID("_MainTex");
        private static readonly int IdTripleMaskMap = Shader.PropertyToID("_TripleMaskMap");
        private static readonly int IdUnityProjector = Shader.PropertyToID("unity_Projector");
        private static readonly int IdUnityProjectorClip = Shader.PropertyToID("unity_ProjectorClip");
        private readonly Plane[] _cameraPlanes = new Plane[6];
        private readonly Plane[] _projectorPlanes = new Plane[6];
        private readonly HashSet<Renderer> _recordSeen = new HashSet<Renderer>();
        private readonly List<Material> _scratchMaterials = new List<Material>();
        private readonly ILiveProjectionAssets _assets;
        private readonly ILiveProjectionActors _actors;
        private readonly LiveMovieLibrary _movies;
        private readonly LiveBgColor2Evaluator.BlinkColorLookup _blink;
        private static readonly Dictionary<Camera, LiveProjectedLightingSession> Owners = new Dictionary<Camera, LiveProjectedLightingSession>();
        private bool _disposed;
        public bool Enabled { get; set; }
        public int ProjectorCount => _projectors.Count;
        public int LastDrawCount { get; private set; }

        public LiveProjectedLightingSession(ILiveProjectionAssets assets, ILiveProjectionActors actors,
            LiveMovieLibrary movies, bool enabled, LiveBgColor2Evaluator.BlinkColorLookup blink = null)
        { _assets = assets; _actors = actors; _movies = movies; Enabled = enabled; _blink = blink; }

        public void AddRoot(GameObject root, string suffix = "")
        {
            if (_disposed) throw new ObjectDisposedException(nameof(LiveProjectedLightingSession));
            if (root == null) throw new ArgumentNullException(nameof(root));
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (!(component is ILiveProjector projector) || _projectors.Exists(x => ReferenceEquals(x.Projector, projector))) continue;
                int hash = LiveBgColor2Evaluator.NameHash(component.name + (suffix ?? string.Empty));
                var binding = new Binding { Projector = projector, Hash = hash, Position = component.transform.localPosition,
                    Rotation = component.transform.localRotation, Scale = component.transform.localScale,
                    Enabled = component.enabled, Restore = Capture(projector) };
                projector.AcquireRuntimeMaterial(); _projectors.Add(binding);
                if (!_byName.TryGetValue(hash, out var matches)) _byName.Add(hash, matches = new List<Binding>());
                matches.Add(binding);
                component.GetComponent<LightProjection>()?.Initialize();
            }
            foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
                if (!_stageRenderers.Contains(renderer)) _stageRenderers.Add(renderer);
        }
        private static Action Capture(ILiveProjector projector)
        {
            bool ignore = projector.OverrideIgnoreLayer, backside = projector.BacksideOff, characterOnly = projector.CharacterOnly;
            LayerMask mask = projector.OverrideLayerMask;
            Action restore = () => { projector.OverrideIgnoreLayer = ignore; projector.OverrideLayerMask = mask;
                projector.BacksideOff = backside; projector.CharacterOnly = characterOnly; };
            if (projector is CustomProjector p)
            {
                float near = p.NearClipPlane, far = p.FarClipPlane, fov = p.FieldOfView, size = p.OrthoGraphicSize;
                bool ortho = p.OrthoGraphic;
                return () => { restore(); p.NearClipPlane = near; p.FarClipPlane = far; p.FieldOfView = fov;
                    p.OrthoGraphicSize = size; p.OrthoGraphic = ortho; };
            }
            if (projector is MirrorBallProjector m)
            {
                float radius = m.MirrorBallProjectionRadius, falloff = m.MirrorBallFallOffPower, speed = m.MirrorBallLoopRotationSpeed;
                float value = m.MirrorBallLoopRotationValue, feather = m.MirrorBallBacksideFeather, time = m.AppTime;
                bool loop = m.MirrorBallIsLoopRotation, cube = m.MirrorBallUseCubeMap;
                Vector3 axis = m.MirrorBallRotationAxis; Vector2 offset = m.MirrorBallUVOffset, scale = m.MirrorBallUVScale;
                return () => { restore(); m.MirrorBallProjectionRadius = radius; m.MirrorBallFallOffPower = falloff;
                    m.MirrorBallLoopRotationSpeed = speed; m.MirrorBallLoopRotationValue = value; m.MirrorBallBacksideFeather = feather;
                    m.AppTime = time; m.MirrorBallIsLoopRotation = loop; m.MirrorBallUseCubeMap = cube;
                    m.MirrorBallRotationAxis = axis; m.MirrorBallUVOffset = offset; m.MirrorBallUVScale = scale; };
            }
            return restore;
        }
        public void RemoveRoot(GameObject root)
        {
            if (root == null) return;
            for (int i = _projectors.Count - 1; i >= 0; i--)
            {
                var binding = _projectors[i]; var component = binding.Projector.Component;
                if (component != null && !component.transform.IsChildOf(root.transform)) continue;
                Remove(binding); _projectors.RemoveAt(i);
                if (_byName.TryGetValue(binding.Hash, out var matches))
                { matches.Remove(binding); if (matches.Count == 0) _byName.Remove(binding.Hash); }
            }
            _stageRenderers.RemoveAll(renderer => renderer == null || renderer.transform.IsChildOf(root.transform));
        }
        private void Remove(Binding binding)
        {
            var release = new List<(Camera, ILiveProjector, Renderer, int)>();
            foreach (var pair in _drawMaterials) if (ReferenceEquals(pair.Key.Item2, binding.Projector)) release.Add(pair.Key);
            foreach (var key in release) { CoreUtils.Destroy(_drawMaterials[key]); _drawMaterials.Remove(key); }
            if (binding.Projector.Component == null) return;
            var t = binding.Projector.Component.transform;
            t.localPosition = binding.Position; t.localRotation = binding.Rotation; t.localScale = binding.Scale;
            binding.Restore?.Invoke(); binding.Projector.IsActiveAndEnabled = binding.Enabled;
            binding.Projector.ReleaseRuntimeMaterial();
        }
        public void BindCamera(Camera camera)
        {
            if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (Owners.TryGetValue(camera, out var owner) && !ReferenceEquals(owner, this)) throw new InvalidOperationException("Camera already has a projected-light owner.");
            Owners[camera] = this; _cameras.Add(camera);
        }
        public void UnbindCamera(Camera camera)
        {
            if (ReferenceEquals(camera, null)) return;
            if (Owners.TryGetValue(camera, out var owner) && ReferenceEquals(owner, this)) Owners.Remove(camera);
            _cameras.Remove(camera);
            var release = new List<(Camera, ILiveProjector, Renderer, int)>();
            foreach (var pair in _drawMaterials) if (ReferenceEquals(pair.Key.Item1, camera)) release.Add(pair.Key);
            foreach (var key in release) { CoreUtils.Destroy(_drawMaterials[key]); _drawMaterials.Remove(key); }
        }
        public static bool TryGet(Camera camera, out LiveProjectedLightingSession session)
        { session = null; return camera != null && Owners.TryGetValue(camera, out session) && !session._disposed && session.Enabled; }

        public bool Apply(LightProjectionUpdateInfo info)
        {
            if (!_byName.TryGetValue(info.nodeHash, out var matches)) return false;
            bool applied = false;
            foreach (var binding in matches)
            {
                if (binding.Projector.Component == null || binding.Projector.ContentType != info.ProjectionContentType) continue;
                Vector3 position = info.position;
                // Native adds actor root position only; no fabricated locator/rotation/scale inheritance.
                if (info.IsCharacterAttach && _actors != null && _actors.TryGetPosition(info.CharacterAttachPosition, out var actor)) position += actor;
                var texture = _assets?.ResolveTexture(info.ProjectionContentType, info.TextureId);
                NativeProjectionConsumer.Apply(binding.Projector, info, position, texture);
                binding.Time = info.ProgressTime;
                NativeProjectionConsumer.ApplyAnimation(binding.Projector.Component.GetComponent<LightProjection>(), info,
                    id => _assets?.ResolveTexture(ProjectedContentType.Normal, id), _movies);
                applied = true;
            }
            return applied;
        }
        public void Evaluate(IReadOnlyList<LiveTimelineLightProjectionData> groups, int frame, TimelinePlayerMode playMode = TimelinePlayerMode.Default)
        {
            if (groups == null) return;
            foreach (var group in groups)
            {
                if (group == null || !LiveTextureRendererEvaluator.IsEnabled(group.keys, playMode)) continue;
                var found = group.keys.FindKeyCached(frame, true);
                var current = found.key as LiveTimelineKeyLightProjectionData;
                if (current == null) continue;
                var next = group.keys.At(found.index + 1) as LiveTimelineKeyLightProjectionData;
                Apply(LiveLightProjectionEvaluator.Evaluate(group, current, next, frame, Enabled, _blink));
            }
        }
        public void Publish(Camera camera, float time)
        {
            if (!Enabled || camera == null) return;
            foreach (var binding in _projectors)
                if (binding.Projector.Component != null) binding.Projector.PublishProperties(binding.Time);
        }

        public int Record(CommandBuffer command, Camera camera)
        {
            LastDrawCount = 0;
            if (!Enabled || _disposed || camera == null) return 0;
            bool computedCameraPlanes = false;
            IReadOnlyList<Renderer> actorRenderers = null;
            bool fetchedActorRenderers = false;
            for (int i = 0; i < _projectors.Count; i++)
            {
                var binding = _projectors[i];
                var projector = binding.Projector;
                if (projector.Component == null || !projector.IsActiveAndEnabled || projector.MaterialProperty == null) continue;
                if ((camera.cullingMask & (1 << projector.Component.gameObject.layer)) == 0) continue;
                int mask = camera.cullingMask & (projector.OverrideIgnoreLayer ? projector.OverrideLayerMask.value : ~projector.IgnoreLayerProperty.value);
                if (mask == 0) continue;
                if (!computedCameraPlanes)
                {
                    GeometryUtility.CalculateFrustumPlanes(camera, _cameraPlanes);
                    computedCameraPlanes = true;
                }
                projector.PublishProperties(binding.Time);
                NativeProjectorMatrices matrices = projector.Matrices();
                Plane[] projectorPlanes = null;
                if (projector.ContentType == ProjectedContentType.Normal)
                {
                    GeometryUtility.CalculateFrustumPlanes(matrices.Frustum, _projectorPlanes);
                    projectorPlanes = _projectorPlanes;
                }
                projector.OnPreRender?.Invoke();
                try
                {
                    _recordSeen.Clear();
                    if (!projector.CharacterOnly)
                        for (int r = 0; r < _stageRenderers.Count; r++)
                            RecordReceiver(command, camera, _cameraPlanes, projectorPlanes, projector, matrices, _stageRenderers[r], mask, _recordSeen);
                    if (!fetchedActorRenderers)
                    {
                        actorRenderers = _actors?.Renderers;
                        fetchedActorRenderers = true;
                    }
                    if (actorRenderers != null)
                        for (int r = 0; r < actorRenderers.Count; r++)
                            RecordReceiver(command, camera, _cameraPlanes, projectorPlanes, projector, matrices, actorRenderers[r], mask, _recordSeen);
                }
                finally { _recordSeen.Clear(); projector.OnPostRender?.Invoke(); }
            }
            return LastDrawCount;
        }
        private void RecordReceiver(CommandBuffer cmd, Camera camera, Plane[] cameraPlanes, Plane[] projectorPlanes,
            ILiveProjector projector, NativeProjectorMatrices matrices, Renderer renderer, int mask, HashSet<Renderer> seen)
        {
            if (renderer == null || !renderer.enabled || renderer.forceRenderingOff || !renderer.gameObject.activeInHierarchy || !seen.Add(renderer)
                || (mask & (1 << renderer.gameObject.layer)) == 0 || !GeometryUtility.TestPlanesAABB(cameraPlanes, renderer.bounds)
                || (projectorPlanes != null && !GeometryUtility.TestPlanesAABB(projectorPlanes, renderer.bounds))) return;
            _scratchMaterials.Clear();
            renderer.GetSharedMaterials(_scratchMaterials);
            for (int slot = 0; slot < _scratchMaterials.Count; slot++)
            {
                var source = (_actors as ILiveProjectionReceiverMetadata)?.GetNativeMaterial(renderer, slot) ?? _scratchMaterials[slot];
                if (source == null) continue;
                // Native ProjectorManager's receiver lightmode is Projector. Legacy port shaders
                // without that pass are accepted only through explicit character cutoff metadata.
                var metaKey = (source, source.shader);
                if (!_receiverMaterialCache.TryGetValue(metaKey, out var meta))
                {
                    meta = (source.FindPass("Projector") >= 0, source.HasProperty(IdCutoffType) ? source.GetInt(IdCutoffType) : -1);
                    _receiverMaterialCache[metaKey] = meta;
                }
                bool receiverPass = meta.receiverPass;
                int cutoffType = meta.cutoffType;
                bool cutoff = projector.SupportsCutoff && cutoffType >= 1 && cutoffType <= 5;
                if (!receiverPass && !cutoff) continue;
                var key = (camera, projector, renderer, slot);
                if (!_drawMaterials.TryGetValue(key, out var material))
                {
                    material = new Material(projector.MaterialProperty) { name = "Projected receiver " + renderer.name,
                        hideFlags = HideFlags.HideAndDontSave };
                    _drawMaterials.Add(key, material);
                }
                var targetShader = projector.MaterialProperty.shader;
                if (cutoff && projector.ContentType != ProjectedContentType.MirrorBall && targetShader != null)
                {
                    string name = targetShader.name;
                    if (name == "Gallop/3D/MirrorAndShadow/AddProjector") targetShader = NativeProjectedShaderLibrary.Resolve("Gallop/3D/MirrorAndShadow/CutoffAddProjector");
                    else if (name == "Gallop/3D/MirrorAndShadow/MulProjector") targetShader = NativeProjectedShaderLibrary.Resolve("Gallop/3D/MirrorAndShadow/CutoffMulProjector");
                    else if (name == "Gallop/3D/MirrorAndShadow/BlendProjector") targetShader = NativeProjectedShaderLibrary.Resolve("Gallop/3D/MirrorAndShadow/CutoffBlendProjector");
                }
                if (material.shader != targetShader) material.shader = targetShader;
                material.CopyPropertiesFromMaterial(projector.MaterialProperty);
                if (cutoff && cutoffType >= 2)
                {
                    int texturePropertyId = cutoffType == 3 ? IdTripleMaskMap : IdMainTex;
                    if (!source.HasProperty(texturePropertyId) || ((cutoffType == 2 || cutoffType == 3) && !source.HasProperty(IdCutoff))) continue;
                    material.SetTexture(IdCutoffTex, source.GetTexture(texturePropertyId));
                    material.SetInt(IdCutoffType, cutoffType);
                    if (source.HasProperty(IdCutoff)) material.SetFloat(IdCutoff, source.GetFloat(IdCutoff));
                }
                else material.SetInt(IdCutoffType, 0);
                // Shader globals are scoped by queued commands. Per-receiver copied materials live
                // through execution; no deferred draw references a later receiver's color/cutoff.
                cmd.SetGlobalMatrix(IdUnityProjector, matrices.Projection);
                cmd.SetGlobalMatrix(IdUnityProjectorClip, matrices.Clipping);
                for (int pass = 0; pass < material.passCount; pass++) cmd.DrawRenderer(renderer, material, slot, pass);
                LastDrawCount++;
            }
        }
        public void Dispose()
        {
            if (_disposed) return;
            foreach (var camera in new List<Camera>(_cameras)) UnbindCamera(camera);
            foreach (var material in _drawMaterials.Values) CoreUtils.Destroy(material); _drawMaterials.Clear(); _receiverMaterialCache.Clear();
            foreach (var binding in _projectors) Remove(binding);
            _projectors.Clear(); _byName.Clear(); _stageRenderers.Clear(); _disposed = true;
        }
    }
}
