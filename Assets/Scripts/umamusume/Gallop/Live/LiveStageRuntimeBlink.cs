using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;
using static Gallop.Live.Cutt.LiveTimelineDefine;

namespace Gallop.Live
{
    /// <summary>Ordinary-stage native Blink ownership; no token fallback, implicit clone or gain.</summary>
    public sealed class LiveStageRuntimeBlink : IDisposable
    {
        public sealed class RootLease : IDisposable
        {
            internal LiveStageRuntimeBlink Owner;
            internal GameObject Root;
            internal int Hash;
            internal string Name;
            internal BlinkLightController Controller;
            public void Dispose() { var owner = Owner; Owner = null; owner?.Remove(this); }
        }
        readonly List<RootLease> roots = new List<RootLease>();
        readonly Dictionary<int, List<RootLease>> byHash = new Dictionary<int, List<RootLease>>();
        readonly Action<Material> translate;
        readonly LiveCharacterColor.PaletteLookup palette;
        readonly Func<int, int, float> random;
        bool disposed;

        public LiveStageRuntimeBlink(Action<Material> translate, LiveCharacterColor.PaletteLookup palette = null,
            Func<int, int, float> random = null)
        {
            this.translate = translate ?? throw new ArgumentNullException(nameof(translate));
            this.palette = palette;
            // Stage shares one table across roots. Generate uses the existing Unity random
            // stream, not System.Random(seed0); October RandomRatioTable0x4DA3EE0 never
            // reseeds when seed==0. Director.Start supplies10x64 (0x4D378C6).
            this.random = random ?? new NativeRandomTable().Get;
        }
        public RootLease AddRoot(int prefabIndex, GameObject root, string nativeName, string suffix, bool beam)
        {
            if (disposed) throw new ObjectDisposedException(nameof(LiveStageRuntimeBlink));
            if (root == null) return null;
            string name = (nativeName ?? throw new ArgumentNullException(nameof(nativeName))) + (suffix ?? string.Empty);
            int hash = LiveBgColor2Evaluator.NameHash(name);
            foreach (var item in roots)
                if (item.Root == root && item.Name == name) return item;
            if (byHash.TryGetValue(hash, out var prior) && prior.Count > 0 && prior[0].Name != name)
                throw new InvalidOperationException("Distinct native blink labels have one FNV hash: " + name);
            var controller = new BlinkLightController();
            if (!controller.SetupNative(prefabIndex, root, beam, random, translate)) return null;
            var value = new RootLease { Owner = this, Root = root, Hash = hash, Name = name, Controller = controller };
            roots.Add(value);
            if (prior == null) byHash.Add(hash, prior = new List<RootLease>());
            prior.Add(value); // Both outfits retain their own controller/material history.
            return value;
        }
        void Remove(RootLease value)
        {
            roots.Remove(value);
            if (byHash.TryGetValue(value.Hash, out var group))
            { group.Remove(value); if (group.Count == 0) byHash.Remove(value.Hash); }
            value.Controller.ReleaseNative();
        }
        public void SetupWashLightParams()
        { foreach (var root in roots) root.Controller.SetupNativeWashLightParams(); }
        public bool TryGetColor(int hash, int index, out Color color)
        {
            color = default;
            if (!byHash.TryGetValue(hash, out var group)) return false;
            // Native lookup is first registered label; distinct outfit drivers still update.
            foreach (var root in group) if (root.Root != null) return root.Controller.TryGetCurrentColor(index, out color);
            return false;
        }
        public void Evaluate(IReadOnlyList<LiveTimelineBlinkLightData> groups, int frame, float time, TimelinePlayerMode mode)
        {
            if (disposed || groups == null) return;
            foreach (var group in groups)
            {
                if (group?.name == null || !byHash.TryGetValue(LiveBgColor2Evaluator.NameHash(group.name), out var targets)) continue;
                if (!TryEvaluate(group, frame, time, mode, out var info, palette)) continue;
                foreach (var target in targets) target.Controller.UpdateInfo(ref info);
            }
        }
        public void Publish(float time)
        { if (!disposed) foreach (var root in roots) root.Controller.Update(time); }
        public void Dispose()
        {
            if (disposed) return;
            foreach (var root in roots.ToArray()) root.Dispose();
            byHash.Clear(); roots.Clear(); disposed = true;
        }

        // October Timeline.AlterUpdate_BlinkLight0x4DC3DA0. All10 palette entries are
        // resolved at BOTH endpoints; interpolation uses the next key and preserves overshoot.
        public static bool TryEvaluate(LiveTimelineBlinkLightData group, int frame, float time, TimelinePlayerMode mode,
            out BlinkLightUpdateInfo info, LiveCharacterColor.PaletteLookup palette = null)
        {
            info = default;
            if (group == null || !LiveTextureRendererEvaluator.IsEnabled(group.keys, mode)) return false;
            var found = group.keys.FindKeyCached(frame, true);
            if (!(found.key is LiveTimelineKeyBlinkLightData current)) return false;
            var next = group.keys.At(found.index + 1) as LiveTimelineKeyBlinkLightData;
            bool lerp = next != null && next.interpolateType != LiveCameraInterpolateType.None;
            RequireKey(current); if (lerp) RequireKey(next);
            float ratio = lerp ? LiveTimelineControl.CalculateInterpolationValue(current, next, frame) : 0f;
            float Sample(float a, float b) => a + (b - a) * ratio;
            info = new BlinkLightUpdateInfo { progressTime = Mathf.Max(0f, time - current.frame / LiveTimelineControl.kTargetFpsF),
                keyIndex = found.index, LightBlendMode = current.LightBlendMode, pattern = current.pattern,
                colorType = current.colorType, loopCount = current.loopCount, UseWashLightBlendMode = group.UseWashLightBlendMode,
                color0Array = new Color[10], color1Array = new Color[10], powerArray = new float[10],
                isReverseHueArray = (bool[])current.isReverseHueArray.Clone(),
                powerMin = current.powerMin, powerMax = current.powerMax, waitTime = current.waitTime,
                turnOnTime = current.turnOnTime, turnOffTime = current.turnOffTime,
                keepTime = current.keepTime, intervalTime = current.intervalTime };
            for (int i = 0; i < 10; i++)
            {
                Color first = ColorAt(current, false, i, palette), second = ColorAt(current, true, i, palette);
                info.color0Array[i] = lerp ? Color.LerpUnclamped(first, ColorAt(next, false, i, palette), ratio) : first;
                info.color1Array[i] = lerp ? Color.LerpUnclamped(second, ColorAt(next, true, i, palette), ratio) : second;
                info.powerArray[i] = lerp ? Sample(current.powerArray[i], next.powerArray[i]) : current.powerArray[i];
            }
            if (lerp)
            {
                info.powerMin = Sample(current.powerMin, next.powerMin); info.powerMax = Sample(current.powerMax, next.powerMax);
                info.waitTime = Sample(current.waitTime, next.waitTime); info.turnOnTime = Sample(current.turnOnTime, next.turnOnTime);
                info.turnOffTime = Sample(current.turnOffTime, next.turnOffTime); info.keepTime = Sample(current.keepTime, next.keepTime);
                info.intervalTime = Sample(current.intervalTime, next.intervalTime);
            }
            return true;
        }
        static void RequireKey(LiveTimelineKeyBlinkLightData key)
        {
            RequireTen(key.color0Array, "color0Array"); RequireTen(key.color1Array, "color1Array");
            RequireTen(key.powerArray, "powerArray"); RequireTen(key.isReverseHueArray, "isReverseHueArray");
            RequireTen(key.CmnColorType0Array, "CmnColorType0Array"); RequireTen(key.CmnColorType1Array, "CmnColorType1Array");
            RequireTen(key.CharacterIndex0Array, "CharacterIndex0Array"); RequireTen(key.CharacterIndex1Array, "CharacterIndex1Array");
            RequireTen(key.IsColorBlend0Array, "IsColorBlend0Array"); RequireTen(key.IsColorBlend1Array, "IsColorBlend1Array");
            RequireTen(key.ColorBlendRate0Array, "ColorBlendRate0Array"); RequireTen(key.ColorBlendRate1Array, "ColorBlendRate1Array");
            RequireTen(key.AltCharaColor0Array, "AltCharaColor0Array"); RequireTen(key.AltCharaColor1Array, "AltCharaColor1Array");
        }
        static void RequireTen(Array value, string field)
        {
            if (value == null || value.Length != 10)
                throw new InvalidOperationException("Native blink " + field + " must preserve the authored ten-cell array.");
        }
        static Color ColorAt(LiveTimelineKeyBlinkLightData key, bool second, int i, LiveCharacterColor.PaletteLookup lookup)
        {
            return ResolveColor((second ? key.color1Array : key.color0Array)[i],
                (second ? key.CmnColorType1Array : key.CmnColorType0Array)[i],
                (second ? key.CharacterIndex1Array : key.CharacterIndex0Array)[i],
                (second ? key.IsColorBlend1Array : key.IsColorBlend0Array)[i],
                (second ? key.AltCharaColor1Array : key.AltCharaColor0Array)[i],
                (second ? key.ColorBlendRate1Array : key.ColorBlendRate0Array)[i], lookup);
        }
        public static Color ResolveColor(Color key, ColorType type, int actor, bool blend, Color alternate, float rate,
            LiveCharacterColor.PaletteLookup lookup)
        {
            // GetColor0x4DEB720: non-blended fallback=key; blended fallback=alternate,
            // then Lerp(extra,key,clamp01(rate)). Direct never queries a character palette.
            if (type == ColorType.Direct) return key;
            if (lookup == null) throw new InvalidOperationException("Native blink character-color lookup was not supplied.");
            Color source = blend ? alternate : key;
            if (lookup(type, actor, out var value)) source = value;
            return blend ? Color.LerpUnclamped(source, key, Mathf.Clamp01(rate)) : source;
        }

        sealed class NativeRandomTable
        {
            readonly float[,] values = new float[10, 64];
            public NativeRandomTable()
            {
                // 0x4DA3EE0 / RandomNumber.GetRand0x1FFED90 -> UnityEngine.Random.Range.
                for (int i = 0; i < 10; i++) for (int j = 0; j < 64; j++) values[i, j] = UnityEngine.Random.Range(0f, 1f);
            }
            public float Get(int major, int minor)
            {
                if (major < 0 || minor < 0) return values[UnityEngine.Random.Range(0, 10), UnityEngine.Random.Range(0, 64)];
                return values[major % 10, minor % 64];
            }
        }

        public sealed class ControllerState : IDisposable
        {
            sealed class Target
            {
                public Renderer Renderer;
                public RendererMaterialLease Lease;
                public int ColorIndex;
                public WashLightController Wash;
                public UnityLensFlareController Flare;
                public bool ShaderColor, IsWash, IsProjection;
                public Color FlareColor;
            }
            static readonly System.Text.RegularExpressions.Regex LightIndex = new System.Text.RegularExpressions.Regex(@"light(?<index>\d\d\d)_");
            static readonly Dictionary<string, int> QueueOffsets = new Dictionary<string, int>(StringComparer.Ordinal) {
                { "LightBlend", 0 }, { "LightBlink", 10 }, { "LightBlinkSimple", 11 }, { "LightBlinkBlend", 12 },
                { "StageLightBlinkCutoff", 13 }, { "StageLightBlinkFadeout", 14 },
                { "StageBeamLight", 20 }, { "StageBeamLightCutoff", 21 }, { "StageBeamLightFadeout", 22 } };
            readonly List<Target> targets = new List<Target>();
            readonly Cell[] cells = new Cell[10];
            readonly Color[] color0 = new Color[10], color1 = new Color[10], colors = new Color[10];
            readonly bool[] reverse = new bool[10];
            readonly bool beam;
            BlinkLightPattern pattern;
            BlinkLightColorType colorType;
            LightBlendMode blend;
            bool washBlend, disposed;
            public int GroupCount { get; private set; }
            public bool IsInitialized => !disposed && targets.Count != 0;

            public ControllerState(GameObject root, bool beam, Func<int, int, float> random, Action<Material> translate)
            {
                if (root == null || random == null || translate == null) throw new ArgumentNullException();
                this.beam = beam;
                try
                {
                    var groups = new HashSet<int>();
                    // October Initialize0x4D60CA0: GetComponentsInChildren<Transform>(),
                    // filter root out (closure0x4D85E90), regex, GetComponent<Renderer>.
                    // A Unity Light component is NOT required; that was an old decompiler error.
                    foreach (var node in root.GetComponentsInChildren<Transform>())
                    {
                        if (node == root.transform) continue;
                        var match = LightIndex.Match(node.name);
                        if (!match.Success || !int.TryParse(match.Groups["index"].Value, out int index)) continue;
                        var renderer = node.GetComponent<Renderer>();
                        if (renderer == null || renderer.sharedMaterial == null) continue;
                        if ((uint)index >= 10u) throw new InvalidOperationException("Native blink renderer index exceeds ten-cell pool: " + node.name);
                        var lease = RendererMaterialLease.Acquire(renderer, 0);
                        var target = new Target { Renderer = renderer, ColorIndex = index, Lease = lease,
                            Flare = node.GetComponent<UnityLensFlareController>(), Wash = node.GetComponent<WashLightController>() };
                        targets.Add(target);
                        if (target.Flare != null)
                        { target.ShaderColor = target.Flare.IsEnabledShaderColor; target.FlareColor = target.Flare.Color; target.Flare.IsEnabledShaderColor = false; }
                        string shaderName = lease.Material.shader != null ? lease.Material.shader.name : string.Empty;
                        string kind = shaderName.Substring(shaderName.LastIndexOf('/') + 1);
                        if (lease.IsFirstLease) translate(lease.Material);
                        // Static cctor0x5773CB0 dictionary, not parsing a fabricated numeric suffix.
                        if (QueueOffsets.TryGetValue(kind, out int offset)) lease.Material.renderQueue = 3100 + offset;
                        groups.Add(index);
                    }
                    GroupCount = Math.Min(10, groups.Count);
                    for (int i = 0; i < cells.Length; i++) cells[i] = new Cell(i, random);
                }
                catch { Dispose(); throw; }
            }
            public void SetupWashLightParams()
            {
                var projections = new HashSet<Renderer>();
                foreach (var target in targets)
                    if (target.Wash != null && target.Wash.IsInitialized)
                    {
                        target.IsWash = true;
                        if (target.Wash.TryGetProjectionMeshRenderer(out var projection)) projections.Add(projection);
                    }
                foreach (var target in targets) target.IsProjection = projections.Contains(target.Renderer);
            }
            public bool TryGetColor(int index, out Color value)
            { value = default; if (!IsInitialized || (uint)index >= 10u) return false; value = colors[index]; return true; }
            public void SetInfo(ref BlinkLightUpdateInfo info)
            {
                if (!IsInitialized) return;
                RequireTen(info.color0Array, "color0Array"); RequireTen(info.color1Array, "color1Array");
                RequireTen(info.powerArray, "powerArray"); RequireTen(info.isReverseHueArray, "isReverseHueArray");
                Array.Copy(info.color0Array, color0, 10); Array.Copy(info.color1Array, color1, 10); Array.Copy(info.isReverseHueArray, reverse, 10);
                pattern = info.pattern; colorType = info.colorType; blend = info.LightBlendMode; washBlend = info.UseWashLightBlendMode;
                for (int i = 0; i < 10; i++) cells[i].SetInfo(info, GroupCount);
            }
            public void Publish(float time)
            {
                if (!IsInitialized) return;
                for (int i = 0; i < 10; i++)
                {
                    var cell = cells[i]; Color color;
                    if (pattern == BlinkLightPattern.None) color = color0[i];
                    else switch (colorType)
                    {
                        // October0x4D61B60: Ascend cycles backwards; Descend forwards.
                        case BlinkLightColorType.Ascend: color = color0[Mod(i + GroupCount - cell.Loop % GroupCount, GroupCount)]; break;
                        case BlinkLightColorType.Descend: color = color0[Mod(i + cell.Loop, GroupCount)]; break;
                        case BlinkLightColorType.Switch: color = (cell.Loop & 1) != 0 ? color1[i] : color0[i]; break;
                        default: color = BlendHsv(color0[i], color1[i], cell.H, cell.S, cell.V, reverse[i]); break;
                    }
                    color *= cell.Power; color.a = 0f; colors[i] = color;
                }
                foreach (var target in targets)
                {
                    if (!target.Lease.IsAlive) continue;
                    var material = target.Lease.Material;
                    string property = beam || target.IsProjection ? "_MulColor0" : "_BlinkLightColor";
                    if (material.HasProperty(property)) material.SetColor(property, colors[target.ColorIndex]);
                    if (beam && material.HasProperty("_AppTime")) material.SetFloat("_AppTime", time);
                    if (target.Flare != null) target.Flare.Color = colors[target.ColorIndex];
                    var mode = washBlend && target.IsProjection ? LightBlendMode.Multiply
                        : washBlend && target.IsWash ? LightBlendMode.Addition : blend;
                    NativeProjectionConsumer.ApplyBlend(material, mode);
                }
            }
            public void Dispose()
            {
                if (disposed) return; disposed = true;
                foreach (var target in targets)
                {
                    if (target.Flare != null) { target.Flare.IsEnabledShaderColor = target.ShaderColor; target.Flare.Color = target.FlareColor; }
                    target.Lease.Dispose();
                }
                targets.Clear(); GroupCount = 0;
            }
        }

        sealed class Cell
        {
            readonly int index;
            readonly Func<int, int, float> random;
            public float Power, H, S, V;
            public int Loop;
            public Cell(int index, Func<int, int, float> random) { this.index = index; this.random = random; }
            public void SetInfo(BlinkLightUpdateInfo info, int groups)
            {
                // LightContainer.SetUpdateInfo0x4D7F0E0/Update0x4D7F2A0.
                float min = info.powerMin, max = info.powerMax, diff = Mathf.Max(max - min, 0f);
                float wait = Mathf.Max(info.waitTime, 0f), on = Mathf.Max(info.turnOnTime, .05f), off = Mathf.Max(info.turnOffTime, .05f);
                float keep = Mathf.Max(info.keepTime, 0f), interval = Mathf.Max(info.intervalTime, 0f);
                switch (info.pattern)
                {
                    case BlinkLightPattern.None: wait = 0f; break;
                    case BlinkLightPattern.Random: interval *= random(index, info.keyIndex); wait = interval; break;
                    case BlinkLightPattern.Ascend: wait = index * info.waitTime; break;
                    case BlinkLightPattern.Descend: wait = (groups - index - 1) * info.waitTime; break;
                }
                if (info.pattern == BlinkLightPattern.None || (uint)((int)info.pattern - 1) > 2)
                { Power = info.powerArray[index]; H = S = V = 0f; return; }
                if (wait > 0f && info.progressTime < wait) { Power = 0; Loop = 0; return; }
                float period = ((off + on) + keep) + interval;
                Loop = (int)((info.progressTime - wait) / period);
                bool finished = false, last = false;
                if (info.loopCount > 0)
                {
                    if (Loop >= info.loopCount) { Loop = info.loopCount - 1; finished = true; }
                    else last = Loop == info.loopCount - 1;
                }
                int key = unchecked(info.keyIndex + 3 * Loop);
                H = random(index, key); S = random(index, unchecked(key + 1)); V = random(index, unchecked(key + 2));
                if (finished) { Power = 0; return; }
                float local = (info.progressTime - wait) - period * Loop;
                if (local < on) Power = Loop == 0 ? local / on * max : local / on * diff + min;
                else if (local < on + keep) Power = max;
                else if (local < (keep + on) + off) Power = (1f - (local - (keep + on)) / off) * (last ? max : diff) + (last ? 0f : min);
                else Power = last ? 0f : min;
            }
        }
        static int Mod(int value, int count) => (value % count + count) % count;
        public static Color BlendHsv(Color first, Color second, float hRatio, float sRatio, float vRatio, bool reverse)
        {
            // Blink.GetColor0x4D60990: includes alpha in white/equality distance,
            // borrows the other hue at white, follows reverse hue and preserves HDR.
            const float epsilon = 9.9999994e-11f; // October.rdata0x6150E24.
            float Distance(Color a, Color b) { var d = (Vector4)(a - b); return d.sqrMagnitude; }
            if (Distance(first, second) < epsilon && (Distance(first, Color.white) < epsilon || !reverse)) return first;
            Color.RGBToHSV(first, out float h0, out float s0, out float v0);
            Color.RGBToHSV(second, out float h1, out float s1, out float v1);
            if (Distance(first, Color.white) < epsilon) h0 = h1;
            if (Distance(second, Color.white) < epsilon) h1 = h0;
            if (reverse) h1 -= 1f;
            float hue = (h1 - h0) * Mathf.Clamp01(hRatio) + h0;
            if (hue < 0f) hue += 1f;
            return Color.HSVToRGB(hue, s0 + (s1 - s0) * Mathf.Clamp01(sRatio), v0 + (v1 - v0) * Mathf.Clamp01(vRatio), true);
        }
    }
}
