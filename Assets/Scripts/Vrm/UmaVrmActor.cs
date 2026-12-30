using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Gallop.RenderPipeline;
using UnityEngine;
using UnityEngine.Rendering;
using ViewerVrm;

namespace Gallop.Live
{
    /// <summary>
    /// Sibling VRM 1.0 guest attached to a live actor slot. Retains the hidden native actor as
    /// motion/formation/facial/lip/voice driver and owns VRM visibility, layer/shadow mirroring,
    /// stage tinting, expression evaluation, spring-bone ticking, and deterministic disposal.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UmaVrmActor : MonoBehaviour, IDisposable
    {
        struct MaterialColors
        {
            public Material Material;
            public bool HasColor, HasShade, HasOutline;
            public Color Color, Shade, Outline;
        }

        static readonly int IdColor = Shader.PropertyToID("_Color");
        static readonly int IdShadeColor = Shader.PropertyToID("_ShadeColor");
        static readonly int IdOutlineColor = Shader.PropertyToID("_OutlineColor");

        readonly Dictionary<UmaContainerCharacter, UmaVrmPose> _poses = new Dictionary<UmaContainerCharacter, UmaVrmPose>();
        readonly List<Renderer> _hiddenLegacy = new List<Renderer>();
        readonly List<MaterialColors> _materials = new List<MaterialColors>();
        readonly List<(LiveProp prop, SkinnedMeshRenderer skin, Transform[] bones, Transform root, Transform grip)> _heldProps = new();
        readonly HashSet<long> _mouthStates = new HashSet<long>();

        VrmAvatar _avatar;
        LiveActiveOutfitOwner _owner;
        UmaContainerCharacter _legacyDriver;
        UmaContainerCharacter _lastContainer;
        int _lastPropOutfit = -1;
        Renderer[] _renderers = Array.Empty<Renderer>();
        Color _lastTint = new Color(-1f, -1f, -1f, -1f);
        Vector3 _previousHip;
        float _lastTime = float.NaN;
        bool _wasVisible;
        bool _disposed;
        bool _monitor;
        int _startSteps, _startResets, _samples, _faceSamples;
        float _maxStretch, _maxMove, _worstStretch, _worstMove;
        float _maxA, _maxI, _maxU, _maxE, _maxO;
        float _maxBlinkL, _maxBlinkR;
        float _maxHappy, _maxAngry, _maxSad, _maxSurprised;
        float _minYaw = float.PositiveInfinity, _maxYaw = float.NegativeInfinity;
        float _minPitch = float.PositiveInfinity, _maxPitch = float.NegativeInfinity;
        bool _reported;
        bool _springsPassed = true, _skirtPassed = true;
        int _reportedSteps, _reportedResets;

        public int Slot { get; private set; }
        public UmaVrmSelection Selection { get; private set; }
        public VrmAvatar Avatar => _avatar;
        public IReadOnlyList<Renderer> Renderers => _renderers;
        public bool IsDisposed => _disposed;

        public static UmaVrmActor Attach(Transform actorSlotRoot, int slot, UmaVrmSelection selection,
            VrmAvatar avatar, LiveActiveOutfitOwner owner, UmaContainerCharacter legacyDriver)
        {
            if (actorSlotRoot == null) throw new ArgumentNullException(nameof(actorSlotRoot));
            if (selection == null) throw new ArgumentNullException(nameof(selection));
            if (avatar == null) throw new ArgumentNullException(nameof(avatar));
            if (owner == null && legacyDriver == null)
                throw new InvalidOperationException("VRM actor requires a native outfit owner or legacy character driver.");

            var holder = new GameObject($"VrmActor_{slot}");
            holder.transform.SetParent(actorSlotRoot, false);
            var component = holder.AddComponent<UmaVrmActor>();
            try
            {
                component.Initialize(slot, selection, avatar, owner, legacyDriver);
                return component;
            }
            catch
            {
                component.Dispose();
                if (!avatar.Root || !avatar.Root.transform.IsChildOf(holder.transform)) avatar.Dispose();
                if (Application.isPlaying) Destroy(holder); else DestroyImmediate(holder);
                throw;
            }
        }

        void Initialize(int slot, UmaVrmSelection selection, VrmAvatar avatar,
            LiveActiveOutfitOwner owner, UmaContainerCharacter legacyDriver)
        {
            Slot = slot;
            Selection = selection;
            _avatar = avatar;
            _owner = owner;
            _legacyDriver = legacyDriver;

            var root = _avatar.Root.transform;
            root.SetParent(transform, false);
            root.localPosition = Vector3.zero;
            root.localRotation = Quaternion.identity;
            root.localScale = Vector3.one;
            _avatar.Root.SetActive(true);

            // Bind every reserved native outfit while each skeleton is still in rest pose.
            var containers = _owner != null
                ? _owner.AllContainers.Where(c => c != null).ToArray()
                : new[] { _legacyDriver };
            if (containers.Length == 0)
                throw new InvalidDataException("No native character driver available for VRM slot " + slot + ".");

            for (int i = containers.Length - 1; i >= 0; i--)
            {
                root.localPosition = Vector3.zero;
                root.localRotation = Quaternion.identity;
                root.localScale = Vector3.one;
                _poses[containers[i]] = UmaVrmPose.Bind(containers[i], _avatar);
            }

            _renderers = _avatar.Root.GetComponentsInChildren<Renderer>(true);
            if (_renderers.Length == 0)
                throw new InvalidDataException("VRM model contains no renderers.");

            var seenMaterials = new HashSet<Material>();
            foreach (var r in _renderers)
            {
                if (r == null) continue;
                if (r is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
                r.renderingLayerMask = LiveNativeCharacterRenderFeature.NativeDefaultRenderingLayerMask;
                var mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    var m = mats[i];
                    if (m == null || !seenMaterials.Add(m)) continue;
                    bool hc = m.HasProperty(IdColor), hs = m.HasProperty(IdShadeColor), ho = m.HasProperty(IdOutlineColor);
                    if (hc || hs || ho)
                    {
                        _materials.Add(new MaterialColors
                        {
                            Material = m,
                            HasColor = hc, Color = hc ? m.GetColor(IdColor) : Color.white,
                            HasShade = hs, Shade = hs ? m.GetColor(IdShadeColor) : Color.white,
                            HasOutline = ho, Outline = ho ? m.GetColor(IdOutlineColor) : Color.black
                        });
                    }
                }
            }

            _avatar.Show();

            if (_owner != null)
            {
                var offline = _owner.GetComponent<OfflineLiveVisual>();
                if (offline) offline.Release();
                _owner.SetNativeVisualsSuppressed(true);
            }
            else if (_legacyDriver != null)
            {
                foreach (var r in _legacyDriver.GetComponentsInChildren<Renderer>(true))
                {
                    if (r == null || !r.enabled || r.transform.IsChildOf(transform)) continue;
                    _hiddenLegacy.Add(r);
                    r.enabled = false;
                }
            }

            SyncRenderState();
            var active = ActiveContainer();
            if (active != null && _poses.TryGetValue(active, out var pose))
            {
                pose.Apply(_owner != null ? _owner.ScaleFactor : 1f);
                _previousHip = pose.SourceHip.position;
                _lastContainer = active;
            }
            _avatar.Process(0f, true);
            ApplyStageTint(Color.white, force: true);
            Debug.Log($"[UmaVrm] Bound slot={slot} reason={selection.Reason} file={Path.GetFileName(selection.ResolvedPath)} " +
                      $"joints={(_lastContainer != null ? _poses[_lastContainer].JointCount : 0)} {_avatar.Describe()}");
        }

        UmaContainerCharacter ActiveContainer() => _owner != null ? _owner.CurrentContainer : _legacyDriver;

        public void SyncRenderState()
        {
            if (_disposed || _avatar == null) return;
            var active = ActiveContainer();
            bool visible = _owner != null ? _owner.Visible : (active != null && active.gameObject.activeInHierarchy);

            int layer = -1;
            ShadowCastingMode? shadow = null;
            if (_owner != null && _owner.CurrentModel != null && !_owner.CurrentModel.IsDisposed)
            {
                var model = _owner.CurrentModel;
                if (model.RenderState != null)
                {
                    try { layer = model.RenderState.ResolveLayer(false); }
                    catch (InvalidOperationException) { /* Layers not configured yet prior to InitializeTimeline. */ }
                }
                var nativeRenderers = model.AllRenderers;
                for (int i = 0; i < nativeRenderers.Count; i++)
                {
                    var nr = nativeRenderers[i];
                    if (nr == null) continue;
                    if (layer < 0) layer = nr.gameObject.layer;
                    if (!shadow.HasValue && nr.shadowCastingMode == ShadowCastingMode.On) shadow = ShadowCastingMode.On;
                }
                if (!shadow.HasValue) shadow = ShadowCastingMode.Off;
            }
            else if (active != null)
            {
                layer = active.gameObject.layer;
            }

            for (int i = 0; i < _renderers.Length; i++)
            {
                var r = _renderers[i];
                if (r == null) continue;
                bool off = !visible;
                if (r.forceRenderingOff != off) r.forceRenderingOff = off;
                if (layer >= 0 && r.gameObject.layer != layer) r.gameObject.layer = layer;
                if (shadow.HasValue && r.shadowCastingMode != shadow.Value) r.shadowCastingMode = shadow.Value;
                if (r.renderingLayerMask != LiveNativeCharacterRenderFeature.NativeDefaultRenderingLayerMask)
                    r.renderingLayerMask = LiveNativeCharacterRenderFeature.NativeDefaultRenderingLayerMask;
            }
        }

        public void ApplyStageTint(Color tint, bool force = false)
        {
            if (_disposed) return;
            // MToon10 sums direct directional light + GI on top of base albedo; in UmaViewer's
            // Gamma color space, uncapped HDR stage tints push mid-tone cloth (e.g. blazers) into
            // bloom white. Normalize peak <= 1.0, blend 50% of stage color cast (matching
            // OfflineLiveVisual.StageTint), and apply calibrated MToon base exposure (0.85).
            const float BaseExposure = 0.85f;
            const float StageTintBlend = 0.50f;
            float tr = Mathf.Max(0f, tint.r);
            float tg = Mathf.Max(0f, tint.g);
            float tb = Mathf.Max(0f, tint.b);
            float peak = Mathf.Max(tr, Mathf.Max(tg, tb));
            Color normalized = peak > 1f
                ? new Color(tr / peak, tg / peak, tb / peak, 1f)
                : new Color(tr, tg, tb, 1f);
            float luma = Mathf.Clamp01(peak);
            var neutral = new Color(luma, luma, luma, 1f);
            var blended = Color.Lerp(neutral, normalized, StageTintBlend);
            float r = blended.r * BaseExposure;
            float g = blended.g * BaseExposure;
            float b = blended.b * BaseExposure;
            var clamped = new Color(r, g, b, 1f);
            if (!force && clamped == _lastTint) return;
            _lastTint = clamped;

            for (int i = 0; i < _materials.Count; i++)
            {
                var entry = _materials[i];
                if (entry.Material == null) continue;
                if (entry.HasColor)
                {
                    float alpha = entry.Material.GetColor(IdColor).a;
                    entry.Material.SetColor(IdColor, new Color(entry.Color.r * r, entry.Color.g * g, entry.Color.b * b, alpha));
                }
                if (entry.HasShade)
                    entry.Material.SetColor(IdShadeColor, new Color(entry.Shade.r * r, entry.Shade.g * g, entry.Shade.b * b, entry.Shade.a));
                if (entry.HasOutline)
                    entry.Material.SetColor(IdOutlineColor, new Color(entry.Outline.r * r, entry.Outline.g * g, entry.Outline.b * b, entry.Outline.a));
            }
        }

        public void Sample(float liveTime, float delta, bool springReset, bool paused,
            PropCharacterMaterialState? stageState = null, Director director = null)
        {
            if (_disposed || _avatar == null) return;
            var active = ActiveContainer();
            if (active == null) return;

            bool visible = _owner != null ? _owner.Visible : active.gameObject.activeInHierarchy;
            SyncRenderState();

            if (!_poses.TryGetValue(active, out var pose)) return;
            bool containerChanged = !ReferenceEquals(active, _lastContainer);
            _lastContainer = active;

            pose.Apply(_owner != null ? _owner.ScaleFactor : 1f);
            FollowHands(director, pose);
            var facePose = UmaVrmFace.Read(active.FaceDrivenKeyTarget);
            UmaVrmFace.Apply(facePose, _avatar);
            RecordFaceTelemetry(facePose);

            var hipPos = pose.SourceHip.position;
            bool timeChanged = float.IsNaN(_lastTime) || Mathf.Abs(liveTime - _lastTime) > 1e-4f;
            bool teleported = !float.IsNaN(_lastTime) && (hipPos - _previousHip).sqrMagnitude > 1f;
            bool reset = springReset || containerChanged || (visible && !_wasVisible)
                || float.IsNaN(_lastTime) || !float.IsFinite(delta) || delta < 0f || delta > 0.15f
                || (paused && timeChanged) || teleported;

            float step = (reset || paused) ? 0f : delta;
            _avatar.Process(step, reset);
            // Apply stage tint AFTER _avatar.Process() so VRM materialColorBinds (e.g. jacketOff)
            // cannot reset bound material _Color values back to un-tinted white each frame.
            ApplyStageTint(stageState.HasValue ? stageState.Value.Color : Color.white, force: true);

            if (_monitor && !reset && step > 0f)
            {
                _samples++;
                _avatar.CheckSkirt(liveTime);
                var (stretch, movement) = _avatar.SpringError();
                if (stretch > _maxStretch) { _maxStretch = stretch; _worstStretch = liveTime; }
                if (movement > _maxMove) { _maxMove = movement; _worstMove = liveTime; }
            }

            _previousHip = hipPos;
            _lastTime = liveTime;
            _wasVisible = visible;
        }

        void FollowHands(Director director, UmaVrmPose pose)
        {
            if (director == null || director.propsManager == null || _owner == null) return;
            if (_lastPropOutfit != _owner.ActiveModelIndex)
            {
                RestoreHands();
                _lastPropOutfit = _owner.ActiveModelIndex;
                if (director.propsManager.TryGetPropsStageObjectWorkList(Slot, out var props))
                {
                    foreach (var item in props)
                    {
                        if (item.DressIndex != _owner.ActiveModelIndex || !item.Prop) continue;
                        foreach (var renderer in item.Prop.Renderers)
                        {
                            if (!(renderer is SkinnedMeshRenderer skin) || !skin.sharedMesh || skin.sharedMesh.bindposeCount != 1) continue;
                            var bones = skin.bones;
                            if (bones.Length != 1 || !bones[0] || !bones[0].IsChildOf(item.Prop.transform)) continue;
                            var grip = new GameObject("VrmPropGrip").transform;
                            grip.SetParent(bones[0], false);
                            _heldProps.Add((item.Prop, skin, bones, skin.rootBone, grip));
                            skin.bones = new[] { grip };
                            skin.rootBone = grip;
                        }
                    }
                }
            }
            for (int i = 0; i < _heldProps.Count; i++)
            {
                var item = _heldProps[i];
                if (item.grip && item.prop)
                    item.grip.position = item.bones[0].position + pose.HandOffset(item.prop.transform.parent);
            }
        }

        void RestoreHands()
        {
            for (int i = 0; i < _heldProps.Count; i++)
            {
                var item = _heldProps[i];
                if (item.skin) { item.skin.bones = item.bones; item.skin.rootBone = item.root; }
                if (item.grip) Destroy(item.grip.gameObject);
            }
            _heldProps.Clear();
            _lastPropOutfit = -1;
        }

        void RecordFaceTelemetry(in UmaVrmFacePose p)
        {
            _faceSamples++;
            if (p.A > _maxA) _maxA = p.A;
            if (p.I > _maxI) _maxI = p.I;
            if (p.U > _maxU) _maxU = p.U;
            if (p.E > _maxE) _maxE = p.E;
            if (p.O > _maxO) _maxO = p.O;
            if (p.BlinkL > _maxBlinkL) _maxBlinkL = p.BlinkL;
            if (p.BlinkR > _maxBlinkR) _maxBlinkR = p.BlinkR;
            if (p.Happy > _maxHappy) _maxHappy = p.Happy;
            if (p.Angry > _maxAngry) _maxAngry = p.Angry;
            if (p.Sad > _maxSad) _maxSad = p.Sad;
            if (p.Surprised > _maxSurprised) _maxSurprised = p.Surprised;
            if (p.Yaw < _minYaw) _minYaw = p.Yaw;
            if (p.Yaw > _maxYaw) _maxYaw = p.Yaw;
            if (p.Pitch < _minPitch) _minPitch = p.Pitch;
            if (p.Pitch > _maxPitch) _maxPitch = p.Pitch;
            long q = ((long)Mathf.RoundToInt(p.A * 20f))
                   | ((long)Mathf.RoundToInt(p.I * 20f) << 6)
                   | ((long)Mathf.RoundToInt(p.U * 20f) << 12)
                   | ((long)Mathf.RoundToInt(p.E * 20f) << 18)
                   | ((long)Mathf.RoundToInt(p.O * 20f) << 24);
            _mouthStates.Add(q);
        }

        public void MonitorSprings(bool checkSkirt = false)
        {
            if (_disposed || _avatar == null) return;
            if (checkSkirt && _avatar.HasSkirtClearance) _avatar.StartSkirtCheck();
            _monitor = true;
            _reported = false;
            _startSteps = _avatar.Steps;
            _startResets = _avatar.Resets;
            _maxStretch = _maxMove = _worstStretch = _worstMove = 0f;
            _samples = 0;
        }

        public bool ReportSprings(int expectedTransport = 6)
        {
            if (!_monitor || _avatar == null) return true;
            _monitor = false;
            _reported = true;
            _reportedSteps = _avatar.Steps - _startSteps;
            _reportedResets = _avatar.Resets - _startResets;
            _springsPassed = _reportedSteps > 0 && _reportedSteps == _samples && _maxStretch < 0.01f && _maxMove > 0f && _maxMove < 1f;
            Debug.Log($"[UmaVrm] Springs slot={Slot} passed={_springsPassed} steps={_reportedSteps}/{_samples} " +
                      $"resets={_reportedResets} maxStretch={_maxStretch:F6}@{_worstStretch:F3} " +
                      $"maxDeltaM={_maxMove:F5}@{_worstMove:F3}");
            _skirtPassed = _avatar.EndSkirtCheck(_samples, expectedTransport);
            return _skirtPassed && _springsPassed;
        }

        public string BuildTelemetryJson()
        {
            static string Esc(string s) => (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
            static string F(float v) => float.IsFinite(v) ? v.ToString("F4", CultureInfo.InvariantCulture) : "0";
            int steps = _reported ? _reportedSteps : (_avatar != null ? _avatar.Steps - _startSteps : 0);
            int resets = _reported ? _reportedResets : (_avatar != null ? _avatar.Resets - _startResets : 0);
            var skirt = _avatar?.SkirtStats;
            string skirtJson = skirt.HasValue
                ? $"{{\"passed\":{(_skirtPassed ? "true" : "false")},\"frames\":{skirt.Value.frames},\"intersected\":{skirt.Value.intersected},\"penetrationMm\":{F(skirt.Value.penetrationMm)},\"worstTime\":{F(skirt.Value.worstTime)}}}"
                : "null";
            return "{" +
                $"\"slot\":{Slot}," +
                $"\"file\":\"{Esc(Path.GetFileName(Selection?.ResolvedPath))}\"," +
                $"\"displayName\":\"{Esc(Selection?.DisplayName)}\"," +
                $"\"reason\":\"{Esc(Selection?.Reason)}\"," +
                $"\"describe\":\"{Esc(_avatar?.Describe())}\"," +
                $"\"faceSamples\":{_faceSamples}," +
                $"\"distinctMouthStates\":{_mouthStates.Count}," +
                $"\"vowels\":{{\"a\":{F(_maxA)},\"i\":{F(_maxI)},\"u\":{F(_maxU)},\"e\":{F(_maxE)},\"o\":{F(_maxO)}}}," +
                $"\"blink\":{{\"left\":{F(_maxBlinkL)},\"right\":{F(_maxBlinkR)}}}," +
                $"\"moods\":{{\"happy\":{F(_maxHappy)},\"angry\":{F(_maxAngry)},\"sad\":{F(_maxSad)},\"surprised\":{F(_maxSurprised)}}}," +
                $"\"gaze\":{{\"minYaw\":{F(_minYaw)},\"maxYaw\":{F(_maxYaw)},\"minPitch\":{F(_minPitch)},\"maxPitch\":{F(_maxPitch)}}}," +
                $"\"springs\":{{\"passed\":{(_springsPassed ? "true" : "false")},\"steps\":{steps},\"samples\":{_samples},\"resets\":{resets},\"maxStretch\":{F(_maxStretch)},\"worstStretchTime\":{F(_worstStretch)},\"maxDeltaM\":{F(_maxMove)},\"worstDeltaTime\":{F(_worstMove)}}}," +
                $"\"skirt\":{skirtJson}" +
                "}";
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            RestoreHands();
            try
            {
                if (_owner != null) _owner.SetNativeVisualsSuppressed(false);
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }

            for (int i = 0; i < _hiddenLegacy.Count; i++)
                if (_hiddenLegacy[i] != null) _hiddenLegacy[i].enabled = true;
            _hiddenLegacy.Clear();
            _poses.Clear();
            _materials.Clear();
            _renderers = Array.Empty<Renderer>();
            _avatar?.Dispose();
            _avatar = null;
        }

        void OnDestroy() => Dispose();
    }
}
