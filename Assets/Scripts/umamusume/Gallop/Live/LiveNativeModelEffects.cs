using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gallop.Live
{
    // Per-outfit counterpart of CharaShaderEffectData.Apply0x55243B0/EmissiveScroll.
    // Asset data has NO mutable clock. Jobs bind exact source-material names to owned leases.
    public sealed class LiveNativeModelEffects : IDisposable
    {
        sealed class Job
        {
            public int[] Parameters;
            public AnimationCurve[] Curves;
            public LiveModelMaterialSlot[] Slots;
            public Shader InitialShader;
            public bool Alpha;
            public Material TargetMaterial;
        }
        readonly LiveNativeMaterialBinding materials;
        readonly LiveNativeShaderLibrary shaders;
        readonly List<Job> jobs = new List<Job>();
        bool disposed;
        int activeShaderType;
        public float TotalTime { get; private set; }
        public float Speed { get; set; } = 1;
        public float EnergyScale { get; set; } = 1;
        public bool HasWork => jobs.Count != 0;

        public LiveNativeModelEffects(IEnumerable<CharaShaderEffectData> assets, LiveNativeMaterialBinding materials,
            LiveNativeShaderLibrary shaders, int shaderType = 1)
        {
            if (assets == null) throw new ArgumentNullException(nameof(assets));
            this.materials = materials ?? throw new ArgumentNullException(nameof(materials));
            this.shaders = shaders ?? throw new ArgumentNullException(nameof(shaders));
            foreach (var asset in assets.Where(asset => asset != null).Distinct())
                foreach (var setting in asset.NativeSettings)
                {
                    if (setting == null) throw new InvalidOperationException("Null native shader-effect setting.");
                    // Apply0x5524426 handles only UVScrollEmissive; ReflectionMap metadata
                    // does not create a second procedural effect in the native actor route.
                    if (setting.Type != CharaShaderEffectData.EffectType.UVScrollEmissive) continue;
                    if (setting.TargetMaterial == null || setting.ParamArray == null || setting.ParamArray.Length < 12)
                        throw new InvalidOperationException("Incomplete native emissive job.");
                    var slots = materials.Slots.Where(slot => slot.Source == setting.TargetMaterial
                        || slot.Source.name == setting.TargetMaterial.name).ToArray();
                    if (slots.Length == 0) throw new InvalidOperationException("Missing exact native emissive material: " + setting.TargetMaterial.name);
                    var p = (int[])setting.ParamArray.Clone();
                    var curves = (setting.ParamCurveArray ?? Array.Empty<AnimationCurve>()).Select(CloneCurve).ToArray();
                    foreach (int index in new[] { 0, 2, 4 })
                        if (p[index] == 5 && (p[index / 2 + 6] < 0 || p[index / 2 + 6] >= curves.Length || curves[p[index / 2 + 6]] == null))
                            throw new InvalidOperationException("Missing authored emissive curve.");
                    var initial = materials.MaterialFor(slots[0]);
                    jobs.Add(new Job { Parameters = p, Curves = curves, Slots = slots, InitialShader = initial.shader,
                        TargetMaterial = setting.TargetMaterial,
                        // Native0x5088CC1..8CDC deliberately checks MATERIAL.name.
                        Alpha = initial.name.IndexOf("TSERA", StringComparison.Ordinal) >= 0 });
                }
            // Prepare all shader jobs before mutating any lease. Missing source-family
            // diagnostics must not leave the earlier jobs partially rebound.
            SetShader(shaderType);
            ApplyBodyTextures();
            materials.TexturesRebound += ApplyBodyTextures;
        }
        public void RefreshSlots()
        {
            RequireAlive();
            foreach (var job in jobs)
                job.Slots = materials.Slots.Where(slot => slot.Source == job.TargetMaterial
                    || slot.Source.name == job.TargetMaterial.name).ToArray();
            SetShader(activeShaderType); ApplyBodyTextures(); Sample();
        }
        void ApplyBodyTextures()
        {
            RequireAlive();
            var body = materials.Slots.FirstOrDefault(item => item.Role == LiveModelMaterialRole.Body && item.NativeMaterialIndex == 0);
            if (body == null) return;
            var primary = materials.MaterialFor(body);
            foreach (var job in jobs)
                foreach (var slot in job.Slots)
                {
                    var material = materials.MaterialFor(slot);
                    if (job.Parameters[9] == 1)
                        foreach (string property in new[] { "_MainTex", "_TripleMaskMap", "_OptionMaskMap", "_ToonMap" })
                            if (primary.HasProperty(property) && material.HasProperty(property)) material.SetTexture(property, primary.GetTexture(property));
                    if (job.Parameters[11] != 0 && primary.HasProperty("_DirtTex") && primary.GetTexture("_DirtTex") != null && material.HasProperty("_DirtTex"))
                        material.SetTexture("_DirtTex", primary.GetTexture("_DirtTex"));
                }
        }
        static AnimationCurve CloneCurve(AnimationCurve curve)
            => curve == null ? null : new AnimationCurve(curve.keys) { preWrapMode = curve.preWrapMode, postWrapMode = curve.postWrapMode };
        public void SetShader(int shaderType)
        {
            RequireAlive();
            if (shaderType < 0 || shaderType > 10) throw new ArgumentOutOfRangeException(nameof(shaderType));
            var changes = new List<KeyValuePair<Job, Shader>>();
            foreach (var job in jobs)
            {
                if (job.Parameters[10] == 0) continue;
                Shader shader = null;
                // EmissiveScroll.SetShader0x5089440: 1/6 restores initial, 2/7 chooses
                // NolineEm by alpha flag, 3/4 DitherToonEm; other modes do not override.
                if (shaderType == 1 || shaderType == 6) shader = job.InitialShader;
                else if (shaderType == 2 || shaderType == 7)
                    shader = shaders.Require("Gallop/3D/Chara/NolineToon/" + (job.Alpha ? "TSERAEm" : "TSEREm"));
                else if (shaderType == 3 || shaderType == 4) shader = shaders.Require("Gallop/3D/Chara/DitherToon/TSEREm");
                if (shader != null) changes.Add(new KeyValuePair<Job, Shader>(job, shader));
            }
            foreach (var change in changes)
                foreach (var slot in change.Key.Slots)
                {
                    var material = materials.MaterialFor(slot); int queue = material.renderQueue;
                    material.shader = change.Value; material.renderQueue = queue;
                }
            activeShaderType = shaderType;
        }
        public void Advance(float deltaTime, float componentTimeScale = 1)
        {
            RequireAlive();
            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || float.IsNaN(componentTimeScale) || float.IsInfinity(componentTimeScale)
                || float.IsNaN(Speed) || float.IsInfinity(Speed) || float.IsNaN(EnergyScale) || float.IsInfinity(EnergyScale))
                throw new ArgumentOutOfRangeException(nameof(deltaTime));
            // AfterLateUpdate0x508857E: modelDelta * componentTimeScale * Speed, then add.
            TotalTime += deltaTime * componentTimeScale * Speed;
            SampleValidated();
        }
        public void SeekEffectTime(float effectTime)
        {
            RequireAlive();
            if (float.IsNaN(effectTime) || float.IsInfinity(effectTime)) throw new ArgumentOutOfRangeException(nameof(effectTime));
            TotalTime = effectTime; SampleValidated();
        }
        public void Sample()
        {
            RequireAlive();
            SampleValidated();
        }
        void SampleValidated()
        {
            foreach (var job in jobs)
            {
                var p = job.Parameters;
                AnimationCurve Curve(int index) => index >= 0 && index < job.Curves.Length ? job.Curves[index] : null;
                float x = Value(p[0], p[1], TotalTime, Curve(p[6]));
                float y = Value(p[2], p[3], TotalTime, Curve(p[7]));
                float power = Value(p[4], p[5], TotalTime, Curve(p[8]), true) * EnergyScale;
                foreach (var slot in job.Slots)
                {
                    var material = materials.MaterialFor(slot);
                    material.SetVector("_UVEmissiveScroll", new Vector4(x, y, 0, 0));
                    material.SetFloat("_UVEmissivePower", power);
                }
            }
        }
        public static float Value(int type, int authoredValue, float time, AnimationCurve curve, bool clampWave = false)
        {
            float value = authoredValue * 0.001f; // native EmissiveScroll0x50896D0 float32 literal.
            switch (type)
            {
                case 1: return value * time;
                case 2:
                    float phase = value * time % 2f;
                    return phase < 1 ? phase : 2 - phase; // triangle, NOT sawtooth/Mathf.Repeat.
                case 3: value = Mathf.Sin(value * time); return clampWave ? (value + 1) * 0.5f : value;
                case 4: value = Mathf.Cos(value * time); return clampWave ? (value + 1) * 0.5f : value;
                case 5:
                    if (curve == null) throw new InvalidOperationException("Missing native emissive curve.");
                    return curve.Evaluate(value * time % 1f);
                default: return value;
            }
        }
        void RequireAlive()
        { if (disposed || !materials.IsAlive) throw new InvalidOperationException("Native model effect leases are not alive."); }
        public void Dispose()
        { if (disposed) return; disposed = true; materials.TexturesRebound -= ApplyBodyTextures; jobs.Clear(); }
    }
}
