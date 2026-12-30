using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using Gallop.RenderPipeline;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Stage-owned native flare bindings, data leases and per-camera late publication.</summary>
    public sealed class LiveFlareSession : IDisposable
    {
        private sealed class ControllerBinding
        {
            public UnityLensFlareController Controller;
            public CustomLensFlare Flare;
            public int ParentHash;
            public bool HqOnly, InitialActive, InitialEnabled, InitialFlareEnabled;
            public Vector3 InitialPosition, TickPosition;
            public bool HasTickPosition;
            public Color InitialColor;
            public float InitialBrightness, InitialFade;
            public UnityLensFlareController.SessionState State;
        }
        private sealed class DataBinding
        {
            public CustomLensFlare Flare;
            public LensFlareData Original;
            public LiveFlareDataLease Lease;
            public bool HqOnly, InitialEnabled;
        }
        private static readonly Dictionary<Camera, LiveFlareSession> CameraOwners = new Dictionary<Camera, LiveFlareSession>();
        private readonly List<ControllerBinding> _controllers = new List<ControllerBinding>();
        private readonly Dictionary<int, List<ControllerBinding>> _groups = new Dictionary<int, List<ControllerBinding>>();
        private readonly HashSet<Camera> _cameras = new HashSet<Camera>();
        private readonly Dictionary<CustomLensFlare, DataBinding> _data = new Dictionary<CustomLensFlare, DataBinding>();
        private readonly ILiveFlareDataResolver _resolver;
        private readonly LiveTimelineLensFlareSetting _settings;
        private readonly Dictionary<Camera, long> _published = new Dictionary<Camera, long>();
        private bool _disposed, _hq;
        private LensFlareManager.Tick _tick;
        public LensFlareManager Manager { get; }
        public LensFlareManager.Tick CurrentTick => _tick;
        public bool Enabled { get; private set; }
        public bool HasPublishedTick { get; private set; }
        public int ControllerCount => _controllers.Count;
        public int DataCount => _data.Count;

        public LiveFlareSession(LiveTimelineLensFlareSetting settings, bool enabled, bool highQuality,
            int systemUiLayerMask, ILiveFlareDataResolver resolver = null)
        {
            _settings = settings; _resolver = resolver ?? new LiveImportedFlareDataResolver(); Enabled = enabled; _hq = highQuality;
            Manager = new LensFlareManager(systemUiLayerMask) { Enabled = enabled };
        }

        // For an ordinary stage prefab. Bind its exact native source to the resolver before this
        // call if Unity lost any Flare reference. Dynamic props use the explicit authored arrays.
        public void AddRoot(GameObject root, string suffix = "", int? objectId = null)
        {
            ThrowIfDisposed();
            if (root == null) throw new ArgumentNullException(nameof(root));
            var added = new List<CustomLensFlare>();
            try
            {
                bool hqOnly = HqOnly(objectId);
                foreach (var flare in root.GetComponentsInChildren<CustomLensFlare>(true))
                    if (Acquire(flare, hqOnly)) added.Add(flare);
                AddControllers(root.GetComponentsInChildren<UnityLensFlareController>(true), suffix, objectId);
            }
            catch { foreach (var flare in added) ReleaseData(flare); throw; }
        }

        // Director's PropsStageObjectWork.LensFlareControllerArray, in authored array order.
        // No scans of prop descendants and no automatic roster/name/suffix substitutions.
        public void AddControllers(IReadOnlyList<UnityLensFlareController> controllers, string suffix = "", int? objectId = null)
        {
            ThrowIfDisposed();
            if (controllers == null) throw new ArgumentNullException(nameof(controllers));
            var added = new List<ControllerBinding>(); var acquired = new List<CustomLensFlare>();
            try
            {
                bool hqOnly = HqOnly(objectId);
                foreach (var controller in controllers)
                {
                    if (controller == null || _controllers.Exists(x => x.Controller == controller)) continue;
                    var flare = controller.GetComponent<CustomLensFlare>();
                    if (flare == null)
                    {
                        // Native Initialize (Windows 0x4A1BA60) disables only the orphan, e.g. on live20007.
                        controller.Initialize(suffix);
                        continue;
                    }
                    if (Acquire(flare, hqOnly)) acquired.Add(flare);
                    var binding = new ControllerBinding
                    {
                        Controller = controller, Flare = flare, HqOnly = hqOnly, State = controller.CaptureSessionState(),
                        InitialPosition = controller.transform.localPosition, InitialActive = controller.gameObject.activeSelf,
                        InitialEnabled = controller.enabled, InitialFlareEnabled = _data[flare].InitialEnabled,
                        InitialColor = flare.Color, InitialBrightness = flare.Brightness, InitialFade = flare.FadeSpeed,
                        // Native dynamic Add0x4DA6970 groups PARENT+suffix; Initialize hashes OBJECT+suffix.
                        ParentHash = LiveBgColor2Evaluator.NameHash((controller.transform.parent != null
                            ? controller.transform.parent.name : string.Empty) + (suffix ?? string.Empty))
                    };
                    added.Add(binding);
                    controller.Initialize(_settings != null ? _settings.lightStandard : UnityLensFlareController.STANDDARD_COLOR_POWER_DEFAULT,
                        _settings != null ? _settings.underLimit : UnityLensFlareController.UNDER_LIMIT_COLOR_POWER_DEFAULT, suffix);
                    controller.SessionOwned = true;
                    controller.UseLensFlare(Enabled && (!hqOnly || _hq));
                    _controllers.Add(binding);
                    if (!_groups.TryGetValue(binding.ParentHash, out var group)) _groups.Add(binding.ParentHash, group = new List<ControllerBinding>());
                    group.Add(binding);
                }
            }
            catch
            {
                for (int i = added.Count - 1; i >= 0; i--) RemoveBinding(added[i]);
                foreach (var flare in acquired) ReleaseData(flare);
                throw;
            }
        }
        private bool HqOnly(int? objectId)
        {
            if (!objectId.HasValue || _settings?.flareDataGroup == null) return false;
            int count = Math.Min(_settings.flareDataGroupCount, _settings.flareDataGroup.Length);
            for (int i = 0; i < count; i++)
                if (_settings.flareDataGroup[i] != null && _settings.flareDataGroup[i].objectId == objectId.Value && _settings.flareDataGroup[i].isHqOnly) return true;
            return false;
        }
        private bool Acquire(CustomLensFlare flare, bool hqOnly)
        {
            if (_data.ContainsKey(flare)) return false;
            if (flare.Manager != null) throw new InvalidOperationException("Flare is already registered with another session: " + flare.name);
            var lease = _resolver.Acquire(flare) ?? throw new InvalidOperationException("Native flare resolver returned no lease: " + flare.name);
            var binding = new DataBinding { Flare = flare, Original = flare.Flare, Lease = lease, HqOnly = hqOnly, InitialEnabled = flare.enabled };
            try
            {
                LiveImportedFlareDataResolver.Validate(lease.Data, flare.name);
                flare.Flare = lease.Data; // must happen BEFORE texture-pool registration.
                if (!Enabled || (hqOnly && !_hq)) flare.enabled = false;
                flare.Bind(Manager); _data.Add(flare, binding); return true;
            }
            catch
            {
                if (ReferenceEquals(flare.Manager, Manager)) flare.Bind(null);
                flare.Flare = binding.Original; flare.enabled = binding.InitialEnabled; lease.Dispose(); throw;
            }
        }
        private void ReleaseData(CustomLensFlare flare)
        {
            if (ReferenceEquals(flare, null) || !_data.TryGetValue(flare, out var binding)) return;
            _data.Remove(flare);
            try
            {
                if (flare != null)
                {
                    if (ReferenceEquals(flare.Manager, Manager)) flare.Bind(null);
                    if (flare.Flare == binding.Lease.Data) flare.Flare = binding.Original;
                    flare.enabled = binding.InitialEnabled;
                }
            }
            finally { binding.Lease.Dispose(); }
        }

        public void SetQuality(bool enabled, bool highQuality)
        {
            ThrowIfDisposed(); Enabled = enabled; _hq = highQuality; Manager.Enabled = enabled;
            foreach (var binding in _data.Values)
                if (binding.Flare != null) binding.Flare.enabled = binding.InitialEnabled && enabled && (!binding.HqOnly || highQuality);
            foreach (var binding in _controllers)
                if (binding.Controller != null) binding.Controller.UseLensFlare(enabled && (!binding.HqOnly || highQuality));
        }
        public bool BindCamera(Camera camera, bool mirror = false)
        {
            ThrowIfDisposed(); if (camera == null) throw new ArgumentNullException(nameof(camera));
            if (CameraOwners.TryGetValue(camera, out var owner) && !ReferenceEquals(owner, this))
                throw new InvalidOperationException("Camera already has another flare session.");
            if (!Manager.AddCamera(camera, mirror)) return false; // native admission needs a real FlareLayer.
            CameraOwners[camera] = this; _cameras.Add(camera); return true;
        }
        public void UnbindCamera(Camera camera)
        {
            if (ReferenceEquals(camera, null)) return;
            if (CameraOwners.TryGetValue(camera, out var owner) && ReferenceEquals(owner, this)) CameraOwners.Remove(camera);
            Manager.RemoveCamera(camera); _cameras.Remove(camera); _published.Remove(camera);
        }
        public static bool TryGet(Camera camera, out LiveFlareSession session)
        { session = null; return camera != null && CameraOwners.TryGetValue(camera, out session) && !session._disposed; }

        public int Apply(ref LensFlareUpdateInfo info)
        {
            if (!Enabled || _disposed) return 0;
            // StageController.UpdateLensFlare0x4DB5F10: group first; individual FIRST match fallback.
            if (_groups.TryGetValue(info.TimelineNameHash, out var group) && group.Count != 0)
            {
                int count = 0;
                foreach (var binding in group)
                    if (binding.Controller != null) { binding.Controller.UpdateInfo(ref info); count++; }
                return count;
            }
            foreach (var binding in _controllers)
                if (binding.Controller != null && binding.Controller.IsCompareNameHash(info.TimelineNameHash))
                { binding.Controller.UpdateInfo(ref info); return 1; }
            return 0;
        }
        public void Evaluate(IReadOnlyList<LiveTimelineLensFlareData> groups, int frame, TimelinePlayerMode playMode = TimelinePlayerMode.Default)
        {
            if (groups == null) return;
            foreach (var group in groups)
            {
                if (group == null || !LiveTextureRendererEvaluator.IsEnabled(group.keys, playMode)) continue;
                var found = group.keys.FindKeyCached(frame, true);
                if (!(found.key is LiveTimelineKeyLensFlareData current)) continue;
                var info = LiveLensFlareEvaluator.Evaluate(group.name, current, group.keys.At(found.index + 1) as LiveTimelineKeyLensFlareData, frame);
                Apply(ref info);
            }
        }
        static bool SamePosition(Vector3 a, Vector3 b) => a.x == b.x && a.y == b.y && a.z == b.z;
        public void PublishTick(long sequence, float deltaTime)
        {
            ThrowIfDisposed(); if (HasPublishedTick && _tick.Sequence == sequence) return;
            _tick = new LensFlareManager.Tick(sequence, deltaTime); HasPublishedTick = true;
            for (int i = 0; i < _controllers.Count; i++)
            {
                var binding = _controllers[i];
                var controller = binding.Controller;
                if (controller != null) { binding.TickPosition = controller.transform.localPosition; binding.HasTickPosition = true; }
                else binding.HasTickPosition = false;
            }
        }
        public void Publish(Camera camera)
        {
            if (_disposed || camera == null || !_cameras.Contains(camera) || !HasPublishedTick) return;
            if (_published.TryGetValue(camera, out long tick) && tick == _tick.Sequence) return;
            Transform cameraTransform = camera.transform;
            try
            {
                for (int i = 0; i < _controllers.Count; i++)
                {
                    var binding = _controllers[i];
                    var controller = binding.Controller;
                    if (controller == null || !controller.gameObject.activeInHierarchy) continue;
                    var tf = controller.transform;
                    if (binding.HasTickPosition && !SamePosition(tf.localPosition, binding.TickPosition))
                        tf.localPosition = binding.TickPosition;
                    controller.AlterUpdate(camera, cameraTransform);
                }
                Manager.StartUpdateFlare(camera, _tick);
                Manager.EndUpdateFlare(camera); // no TempJob retained across manual/disabled-camera requests.
                _published[camera] = _tick.Sequence;
            }
            finally
            {
                for (int i = 0; i < _controllers.Count; i++)
                {
                    var binding = _controllers[i];
                    if (!binding.HasTickPosition) continue;
                    var controller = binding.Controller;
                    if (controller == null) continue;
                    var tf = controller.transform;
                    if (!SamePosition(tf.localPosition, binding.TickPosition))
                        tf.localPosition = binding.TickPosition;
                }
            }
        }
        public void PrepareCamera(Camera camera) => Publish(camera);
        public void RemoveControllers(IReadOnlyList<UnityLensFlareController> controllers)
        {
            if (controllers == null) return;
            foreach (var controller in controllers)
                for (int i = _controllers.Count - 1; i >= 0; i--)
                    if (ReferenceEquals(_controllers[i].Controller, controller))
                    {
                        var flare = _controllers[i].Flare;
                        RemoveBinding(_controllers[i]); ReleaseData(flare);
                    }
        }
        public void RemoveRoot(GameObject root)
        {
            if (root == null) return;
            RemoveControllers(root.GetComponentsInChildren<UnityLensFlareController>(true));
            foreach (var flare in root.GetComponentsInChildren<CustomLensFlare>(true)) ReleaseData(flare);
        }
        private void RemoveBinding(ControllerBinding binding)
        {
            var controller = binding.Controller;
            if (controller != null)
            {
                var flare = controller.GetComponent<CustomLensFlare>();
                controller.RestoreSessionState(binding.State); controller.transform.localPosition = binding.InitialPosition;
                controller.enabled = binding.InitialEnabled; controller.gameObject.SetActive(binding.InitialActive);
                if (flare != null)
                {
                    flare.Color = binding.InitialColor; flare.Brightness = binding.InitialBrightness;
                    flare.FadeSpeed = binding.InitialFade; flare.enabled = binding.InitialFlareEnabled;
                }
                binding.HasTickPosition = false;
            }
            if (_groups.TryGetValue(binding.ParentHash, out var group))
            { group.Remove(binding); if (group.Count == 0) _groups.Remove(binding.ParentHash); }
            _controllers.Remove(binding);
        }
        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(nameof(LiveFlareSession)); }
        public void Dispose()
        {
            if (_disposed) return;
            foreach (var camera in new List<Camera>(_cameras)) UnbindCamera(camera);
            for (int i = _controllers.Count - 1; i >= 0; i--) RemoveBinding(_controllers[i]);
            foreach (var flare in new List<CustomLensFlare>(_data.Keys)) ReleaseData(flare);
            _groups.Clear(); _published.Clear(); Manager.Dispose(); _disposed = true;
        }
    }
}
