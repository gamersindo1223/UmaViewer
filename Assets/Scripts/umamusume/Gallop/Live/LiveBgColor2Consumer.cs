using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Consumer roles, NOT a second copy of any serialized/native enum.
    public enum LiveBgColor2TargetKind { Wash, Foot, Laser, NeonMain, NeonBack }

    /// <summary>Exact property holder supplied by the stage binding owner; never discovers targets.</summary>
    public interface ILiveBgColor2PropertyHolder
    {
        bool IsAlive { get; }
        bool HasProperty(string name);
        Color GetColor(string name);
        float GetFloat(string name);
        void SetColor(string name, Color value);
        void SetFloat(string name, float value);
    }

    /// <summary>Fresh per-update values. Validity flags are write guards, not authored flags.</summary>
    public struct LiveBgColor2MaterialValues
    {
        public Color FirstColor, SecondColor;
        public float Power, ClampPower, RandomValue;
        public bool HasFirstColor, HasSecondColor, HasPower, HasClampPower, HasRandomValue;
    }

    public static class LiveBgColor2MaterialMath
    {
        // Matching OLD Windows ShaderManager.PropertyId: 148/149=_MulColor0/1,
        // 151=_ColorPower, 152=_ColorClampPower, 154/155=_BrightColor/_BaseColor,
        // 158=_RandomValue. These ordinals are NOT Unity property IDs.
        public const string MulColor0 = "_MulColor0", MulColor1 = "_MulColor1";
        public const string BaseColor = "_BaseColor", BrightColor = "_BrightColor";
        public const string ColorPower = "_ColorPower", ColorClampPower = "_ColorClampPower";
        public const string RandomValue = "_RandomValue";

        public static LiveBgColor2MaterialValues Evaluate(LiveBgColor2TargetKind kind,
            BgColor2UpdateInfo info, bool hasDirector, Func<int, float> randomTable = null)
        {
            var v = new LiveBgColor2MaterialValues
            {
                FirstColor = info.color1, SecondColor = info.color2, Power = info.value,
                HasFirstColor = IsFinite(info.color1), HasPower = IsFinite(info.value),
                HasSecondColor = kind != LiveBgColor2TargetKind.NeonBack && IsFinite(info.color2)
            };
            switch (kind)
            {
                case LiveBgColor2TargetKind.Wash:
                case LiveBgColor2TargetKind.Foot:
                    // UpdateMaterialColor2 0x49C70B0: raw colors + unmodified power, no gamma/brightness.
                    break;
                case LiveBgColor2TargetKind.Laser:
                    // UpdateBgColor2 0x49C4BA0, assembly 0x49C4D67..0x49C4DF0:
                    // saturate(RandomTable<float>[rndValueIdx] + color1.a), NOT power.
                    // Hex-Rays lost the float return/argument; checked in x64 assembly.
                    if (hasDirector)
                    {
                        float random = 0f;
                        // Native get_Item 0x1008840 returns zero for idx<=0. Positive indices
                        // use the owner's CURRENT table stack, never UnityEngine.Random.
                        if (info.rndValueIdx > 0)
                        {
                            if (randomTable == null)
                                throw new InvalidOperationException("BgColor2 laser needs the Director's native random table.");
                            random = randomTable(info.rndValueIdx);
                        }
                        v.HasRandomValue = IsFinite(random) && IsFinite(info.color1.a);
                        if (v.HasRandomValue) v.RandomValue = Mathf.Clamp01(random + info.color1.a);
                    }
                    break;
                case LiveBgColor2TargetKind.NeonMain:
                    // UpdateMaterialColorNeon 0x49C72D0, assembly 0x49C73A9..0x49C7545.
                    // .rdata 0x185C55D78=2, 0x185C55D6C=1. Base=color1, Bright=color2.
                    v.Power = Mathf.Clamp(info.value, 0f, 2f);
                    v.ClampPower = Mathf.Min(1f, v.Power);
                    v.HasClampPower = v.HasPower;
                    break;
                case LiveBgColor2TargetKind.NeonBack:
                    // .rdata 0x185C55D60=.5; back receives ONLY BaseColor + this power.
                    v.Power = Mathf.Clamp(info.value - 0.5f, 0f, 0.5f);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
            return v;
        }

        public static bool IsFinite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);
        private static bool IsFinite(Color v) => IsFinite(v.r) && IsFinite(v.g) && IsFinite(v.b) && IsFinite(v.a);
    }

    /// <summary>Resolved borrowed target. Reset restores only channel properties written by this owner.</summary>
    public sealed class LiveBgColor2Target : IDisposable
    {
        public LiveBgColor2TargetKind Kind { get; }
        public ILiveBgColor2PropertyHolder Holder { get; }
        private readonly string firstName, secondName;
        private readonly Color firstDefault, secondDefault;
        private readonly float powerDefault, clampDefault, randomDefault;
        private readonly bool hasFirst, hasSecond, hasPower, hasClamp, hasRandom;
        private bool wroteFirst, wroteSecond, wrotePower, wroteClamp, wroteRandom, disposed;
        internal bool Seen;

        public LiveBgColor2Target(LiveBgColor2TargetKind kind, ILiveBgColor2PropertyHolder resolvedTarget,
            ILiveBgColor2PropertyHolder originalMaterial)
        {
            if (resolvedTarget == null) throw new ArgumentNullException(nameof(resolvedTarget));
            if (originalMaterial == null) throw new ArgumentNullException(nameof(originalMaterial));
            if (!resolvedTarget.IsAlive || !originalMaterial.IsAlive)
                throw new ArgumentException("BgColor2 requires live target and original material holders.");
            if ((uint)kind > (uint)LiveBgColor2TargetKind.NeonBack) throw new ArgumentOutOfRangeException(nameof(kind));
            Kind = kind;
            Holder = resolvedTarget;
            bool neon = kind == LiveBgColor2TargetKind.NeonMain || kind == LiveBgColor2TargetKind.NeonBack;
            firstName = neon ? LiveBgColor2MaterialMath.BaseColor : LiveBgColor2MaterialMath.MulColor0;
            secondName = neon ? LiveBgColor2MaterialMath.BrightColor : LiveBgColor2MaterialMath.MulColor1;
            hasFirst = Supports(firstName, originalMaterial);
            hasSecond = kind != LiveBgColor2TargetKind.NeonBack && Supports(secondName, originalMaterial);
            hasPower = Supports(LiveBgColor2MaterialMath.ColorPower, originalMaterial);
            hasClamp = kind == LiveBgColor2TargetKind.NeonMain && Supports(LiveBgColor2MaterialMath.ColorClampPower, originalMaterial);
            hasRandom = kind == LiveBgColor2TargetKind.Laser && Supports(LiveBgColor2MaterialMath.RandomValue, originalMaterial);
            if (hasFirst) firstDefault = originalMaterial.GetColor(firstName);
            if (hasSecond) secondDefault = originalMaterial.GetColor(secondName);
            if (hasPower) powerDefault = originalMaterial.GetFloat(LiveBgColor2MaterialMath.ColorPower);
            if (hasClamp) clampDefault = originalMaterial.GetFloat(LiveBgColor2MaterialMath.ColorClampPower);
            if (hasRandom) randomDefault = originalMaterial.GetFloat(LiveBgColor2MaterialMath.RandomValue);
        }

        private bool Supports(string name, ILiveBgColor2PropertyHolder original)
            => Holder.HasProperty(name) && original.HasProperty(name);

        public bool Apply(LiveBgColor2MaterialValues v)
        {
            if (disposed || !Holder.IsAlive) return false;
            ApplyColor(firstName, hasFirst && v.HasFirstColor, v.FirstColor, firstDefault, ref wroteFirst);
            ApplyColor(secondName, hasSecond && v.HasSecondColor, v.SecondColor, secondDefault, ref wroteSecond);
            ApplyFloat(LiveBgColor2MaterialMath.ColorPower, hasPower && v.HasPower, v.Power, powerDefault, ref wrotePower);
            ApplyFloat(LiveBgColor2MaterialMath.ColorClampPower, hasClamp && v.HasClampPower, v.ClampPower, clampDefault, ref wroteClamp);
            ApplyFloat(LiveBgColor2MaterialMath.RandomValue, hasRandom && v.HasRandomValue, v.RandomValue, randomDefault, ref wroteRandom);
            Seen = true;
            return wroteFirst || wroteSecond || wrotePower || wroteClamp || wroteRandom;
        }

        private void ApplyColor(string name, bool valid, Color value, Color original, ref bool wrote)
        {
            if (valid) Holder.SetColor(name, value);
            else if (wrote) Holder.SetColor(name, original);
            wrote = valid;
        }

        private void ApplyFloat(string name, bool valid, float value, float original, ref bool wrote)
        {
            if (valid) Holder.SetFloat(name, value);
            else if (wrote) Holder.SetFloat(name, original);
            wrote = valid;
        }

        public void Reset()
        {
            if (Holder.IsAlive)
            {
                if (wroteFirst) Holder.SetColor(firstName, firstDefault);
                if (wroteSecond) Holder.SetColor(secondName, secondDefault);
                if (wrotePower) Holder.SetFloat(LiveBgColor2MaterialMath.ColorPower, powerDefault);
                if (wroteClamp) Holder.SetFloat(LiveBgColor2MaterialMath.ColorClampPower, clampDefault);
                if (wroteRandom) Holder.SetFloat(LiveBgColor2MaterialMath.RandomValue, randomDefault);
            }
            wroteFirst = wroteSecond = wrotePower = wroteClamp = wroteRandom = Seen = false;
        }

        public void Dispose()
        {
            if (disposed) return;
            Reset();
            disposed = true;
        }

        /// <summary>
        /// Bind caller-owned FIRST renderer material, native MaterialController.Start 0x49A5060
        /// -> 0x345AB70. Caller resolves original StageController array slot and copies its shader/
        /// properties first. No renderer.material access, cloning, shader replacement, or discovery here.
        /// </summary>
        public static LiveBgColor2Target FromMaterial(LiveBgColor2TargetKind kind, Renderer renderer,
            Material runtimeMaterial, Material originalMaterial)
        {
            if (renderer == null || runtimeMaterial == null || originalMaterial == null)
                throw new ArgumentException("BgColor2 requires exact renderer, runtime material, and original material.");
            if (runtimeMaterial == originalMaterial || renderer.sharedMaterial != runtimeMaterial)
                throw new ArgumentException("Bind the resolved first instanced material, not the source asset or another slot.");
            return new LiveBgColor2Target(kind, new MaterialHolder(runtimeMaterial, renderer),
                new MaterialHolder(originalMaterial, null));
        }

        private sealed class MaterialHolder : ILiveBgColor2PropertyHolder
        {
            private readonly Material material;
            private readonly Renderer renderer;
            private readonly bool hasRenderer;
            private readonly Dictionary<string, int> ids = new Dictionary<string, int>(StringComparer.Ordinal);
            public MaterialHolder(Material material, Renderer renderer)
            {
                this.material = material;
                this.renderer = renderer;
                hasRenderer = renderer != null;
            }
            // Replaced material is not this binding even when Renderer survives.
            public bool IsAlive => material != null && (!hasRenderer || (renderer != null && renderer.sharedMaterial == material));
            private int Id(string name)
            {
                if (!ids.TryGetValue(name, out int id)) ids.Add(name, id = Shader.PropertyToID(name));
                return id;
            }
            public bool HasProperty(string name) => material.HasProperty(Id(name));
            public Color GetColor(string name) => material.GetColor(Id(name));
            public float GetFloat(string name) => material.GetFloat(Id(name));
            public void SetColor(string name, Color value) => material.SetColor(Id(name), value);
            public void SetFloat(string name, float value) => material.SetFloat(Id(name), value);
        }
    }

    /// <summary>
    /// Stage-owned session. Register only resolved ORIGINAL array slots, in native order.
    /// BeginFrame -> zero/many Apply -> EndFrame. Disable/absent track/Reset restore ownership.
    /// Restoration is port lifecycle policy: native discards its per-stage material instances.
    /// </summary>
    public sealed class LiveBgColor2Consumer : IDisposable
    {
        private readonly Dictionary<int, List<LiveBgColor2Target>> byHash = new Dictionary<int, List<LiveBgColor2Target>>();
        private readonly List<LiveBgColor2Target> targets = new List<LiveBgColor2Target>();
        private bool enabled = true, frameOpen, disposed;

        public bool Enabled
        {
            get => enabled;
            set
            {
                if (enabled == value) return;
                enabled = value;
                if (!value) Reset();
            }
        }

        public void AddResolvedSlot(int nativeMaterialIndex, LiveBgColor2Target target)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveBgColor2Consumer));
            if (target == null) throw new ArgumentNullException(nameof(target));
            if (frameOpen) throw new InvalidOperationException("Bind BgColor2 before frame dispatch.");
            foreach (var existing in targets)
                if (ReferenceEquals(existing, target) || ReferenceEquals(existing.Holder, target.Holder))
                    throw new InvalidOperationException("A BgColor2 property holder cannot have two owners.");
            int hash = LabelHash(target.Kind, nativeMaterialIndex);
            if (!byHash.TryGetValue(hash, out var group)) byHash.Add(hash, group = new List<LiveBgColor2Target>());
            group.Add(target);
            targets.Add(target);
        }

        public static int LabelHash(LiveBgColor2TargetKind kind, int nativeMaterialIndex)
        {
            // LabelToIDDictionary.ctor 0x49923C0 + StageController constants .cctor 0x517F750:
            // header+'A'..'Z' -> 0..25; exact headers also in artifacts stringliterals.json.
            // Arrays: _washLightMaterials, _footLightMaterials, _neonMaterialInfos, _laserMaterials.
            if ((uint)nativeMaterialIndex >= 26u) throw new ArgumentOutOfRangeException(nameof(nativeMaterialIndex));
            string header;
            switch (kind)
            {
                case LiveBgColor2TargetKind.Wash: header = "BgWash"; break;
                case LiveBgColor2TargetKind.Foot: header = "BgFoot"; break;
                case LiveBgColor2TargetKind.NeonMain:
                case LiveBgColor2TargetKind.NeonBack: header = "BgNeon"; break;
                case LiveBgColor2TargetKind.Laser: header = "Laser"; break;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
            return LiveBgColor2Evaluator.NameHash(header + (char)('A' + nativeMaterialIndex));
        }

        public static bool MatchesNativeMaterial(string firstSharedMaterialName, string originalMaterialName,
            string materialExtensionName = null)
        {
            // 0x345AB70 uses sharedMaterial (singular), then String.Equals 0x1C14860.
            // MaterialExtensionData.MaterialNameArray overrides name, NOT array order.
            // No substring, suffix stripping, shader-name fallback, or GameObject-name lookup.
            string name = string.IsNullOrEmpty(materialExtensionName) ? originalMaterialName : materialExtensionName;
            return name != null && string.Equals(firstSharedMaterialName, name, StringComparison.Ordinal);
        }

        public void BeginFrame()
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveBgColor2Consumer));
            if (frameOpen) throw new InvalidOperationException("End the previous BgColor2 frame first.");
            foreach (var target in targets) target.Seen = false;
            frameOpen = true;
        }

        public bool Apply(BgColor2UpdateInfo info, bool hasDirector, Func<int, float> randomTable = null)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveBgColor2Consumer));
            if (!enabled) return false;
            if (!frameOpen) throw new InvalidOperationException("BeginFrame must precede BgColor2 dispatch.");
            if (!byHash.TryGetValue(info.TimelineNameHash, out var group)) return false;
            bool applied = false;
            foreach (var target in group)
                applied |= target.Apply(LiveBgColor2MaterialMath.Evaluate(target.Kind, info, hasDirector, randomTable));
            return applied;
        }

        public void EndFrame()
        {
            if (disposed || !frameOpen) return;
            foreach (var target in targets) if (!target.Seen) target.Reset();
            frameOpen = false;
        }

        public void Reset()
        {
            foreach (var target in targets) target.Reset();
            frameOpen = false;
        }

        public void Dispose()
        {
            if (disposed) return;
            foreach (var target in targets) target.Dispose();
            targets.Clear();
            byHash.Clear();
            frameOpen = false;
            disposed = true;
        }
    }
}
