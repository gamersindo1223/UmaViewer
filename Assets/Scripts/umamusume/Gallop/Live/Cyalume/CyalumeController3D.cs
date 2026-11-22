using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Gallop.Cyalume;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live.Cyalume
{
    public class CyalumeController3D : CyalumeControllerBase
    {
        private const string MainTexture = "_MainTex";
        private readonly List<RendererBinding> bindings = new List<RendererBinding>();
        private readonly Dictionary<int, Texture2D> textures = new Dictionary<int, Texture2D>();
        private readonly HashSet<string> warnings = new HashSet<string>();
        private CyalumeChoreography choreography;
        private CyalumeChoreographyPlayback playback;
        private int musicId = -1, boundPattern = -1, boundFrameCount, lastFrame = -1;
        private LiveTimelineDefine.SheetIndex sheet;
        private bool initialized, useRandom;

        private void Awake()
        {
            if (Director.instance != null && Director.instance.NativeRenderingRequested) return;
            InitializeCyalume();
        }

        public void InitializeCyalume()
        {
            if (initialized) return;
            initialized = true;
            var holder = GetComponent<AssetHolder>();
            if (holder != null && holder._assetTable != null && holder._assetTable.list != null)
            {
                // GetOrInstantiateCyalume / InstantiateMob, Windows RVAs 0x4A6C500 / 0x4A6D120.
                foreach (var pair in holder._assetTable.list)
                {
                    if (pair == null || !(pair.Value is GameObject prefab)) continue;
                    if (pair.Key != "default" && pair.Key != "random" && pair.Key != "mob") continue;
                    var instance = Instantiate(prefab, transform);
                    instance.name = prefab.name;
                    if (pair.Key != "mob") Collect(instance, pair.Key == "random");
                }
            }
            else
            {
                // CyalumeDefine.DEFAULT_TOKEN / RANDOM_TOKEN; native no-AssetHolder path, RVA 0x4A6C500.
                foreach (var renderer in GetComponentsInChildren<MeshRenderer>(true))
                {
                    if (renderer.name.Contains("_r")) Collect(renderer, true);
                    else if (renderer.name.Contains("_d")) Collect(renderer, false);
                }
            }
        }

        private void Collect(GameObject root, bool random)
        {
            foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true)) Collect(renderer, random);
        }

        private void Collect(MeshRenderer renderer, bool random)
        {
            var binding = new RendererBinding(renderer, random);
            if (binding.Slots.Count != 0) bindings.Add(binding);
        }

        private void LateUpdate()
        {
            if (Director.instance != null && Director.instance.NativeRenderingRequested) return;
            if (_animationFrameCount <= 0)
            {
                WarnOnce("frame-count", "Missing positive authored _animationFrameCount; animation skipped.");
                RestoreAuthored();
                playback?.Reset();
                return;
            }
            var director = Director.instance;
            if (director == null || director.live == null || UmaViewerMain.Instance == null
                || UmaViewerMain.Instance.AbList == null || UmaAssetManager.instance == null) return;
            var selected = director._liveTimelineControl?.CurrentWorksheet;
            if (selected == null || !selected.enableAtRuntime) return;
            // Native AlterUpdate0x4A4CA50 uses the selected phase and its live clock.
            var currentSheet = selected.SheetType;
            if (musicId != director.live.MusicId || sheet != currentSheet)
            {
                RestoreAuthored();
                musicId = director.live.MusicId;
                sheet = currentSheet;
                textures.Clear();
                choreography = null;
                playback = null;
                LoadChoreography();
            }
            if (playback == null) return;
            if (!playback.TrySample(director._liveCurrentTime, _animationFrameCount, out var sample))
            {
                RestoreAuthored();
                return;
            }
            if (sample.PatternRowIndex < 0)
            {
                RestoreAuthored();
                return;
            }
            var pattern = choreography.Rows[sample.PatternRowIndex];
            if (!choreography.UsesTextureColors || !choreography.HasReliablePatternIds || pattern.PatternId < 0)
            {
                WarnOnce("binding:" + musicId + ":" + sheet,
                    "Mesh-color or unresolved color-identity choreography; authored materials retained.");
                RestoreAuthored();
                return;
            }
            if (boundPattern != pattern.PatternId || boundFrameCount != _animationFrameCount)
            {
                if (!TryBind(pattern.PatternId)) { RestoreAuthored(); return; }
                boundPattern = pattern.PatternId;
                boundFrameCount = _animationFrameCount;
                lastFrame = -1;
            }
            if (lastFrame == sample.Frame) return;
            lastFrame = sample.Frame;
            foreach (var binding in bindings)
                if (binding.Random == useRandom) binding.SetOffset(sample.OffsetY);
        }

        private void LoadChoreography()
        {
            string suffix;
            switch (sheet)
            {
                case LiveTimelineDefine.SheetIndex.PreLiveSkit: suffix = "_op"; break;
                case LiveTimelineDefine.SheetIndex.MainLive: suffix = ""; break;
                case LiveTimelineDefine.SheetIndex.AfterLiveSkit: suffix = "_ed"; break;
                default: WarnOnce("sheet:" + sheet, "Unknown choreography sheet; authored materials retained."); return;
            }
            // stringliterals.json; LoadChoreography RVA 0x4A4D4D0. No substitute song.
            string path = string.Format(CultureInfo.InvariantCulture,
                "Live/MusicScores/m{0:0000}/m{0:0000}_cyalume{1}", musicId, suffix);
            TextAsset csv = LoadAsset<TextAsset>(path);
            if (!CyalumeChoreography.TryParse(csv != null ? csv.text : null, out choreography, out string error))
            { WarnOnce(path, error + " Authored materials retained."); return; }
            playback = new CyalumeChoreographyPlayback(choreography);
            int initialRow = choreography.FindRow(0f);
            useRandom = initialRow >= 0 && choreography.Rows[initialRow].UsesRandomRenderers;
            // RVA 0x4A6C500 selects the family once, and uses random if the default renderer array is empty.
            if (!useRandom && !bindings.Exists(b => !b.Random)) useRandom = true;
        }

        private bool TryBind(int patternId)
        {
            if (!textures.TryGetValue(patternId, out var texture))
            {
                // MakeCyalumeTexturePath / GetCyalumeTexture RVAs 0x4A4D270 / 0x4A4CCB0: PatternId, not renderer suffix.
                string path = string.Format(CultureInfo.InvariantCulture,
                    "Live/Cyalume/m{0:d04}/tex_live_cyalume_m{0}_{1:d03}", musicId, patternId);
                texture = LoadAsset<Texture2D>(path);
                textures.Add(patternId, texture);
            }
            if (texture == null) return false;
            bool found = false;
            foreach (var binding in bindings)
            {
                if (binding.Random != useRandom) continue;
                found = true;
                if (!binding.IsCompatible(_animationFrameCount, texture.height))
                {
                    WarnOnce("atlas:" + musicId + ":" + patternId + ":" + _animationFrameCount,
                        "Atlas or declared mesh UVs do not match authored frame count; authored materials retained.");
                    return false;
                }
            }
            if (!found)
            {
                WarnOnce("renderers", "Selected authored cyalume renderer family is absent; materials retained.");
                return false;
            }
            foreach (var binding in bindings) binding.Apply(binding.Random == useRandom, texture);
            return true;
        }

        private T LoadAsset<T>(string path) where T : UnityEngine.Object
        {
            var assets = UmaViewerMain.Instance != null ? UmaViewerMain.Instance.AbList : null;
            if (!CyalumeChoreography.TryResolveResource(assets, path, out UmaDatabaseEntry entry))
            { WarnOnce(path, "Missing or ambiguous resource " + path + "; authored materials retained."); return null; }
            try
            {
                var bundle = UmaAssetManager.LoadAssetBundle(entry);
                if (bundle == null) return null;
                string wanted = Path.GetFileName(path), found = null;
                foreach (string name in bundle.GetAllAssetNames())
                {
                    if (!string.Equals(Path.GetFileNameWithoutExtension(name), wanted, StringComparison.OrdinalIgnoreCase)) continue;
                    if (found != null) { WarnOnce(path, "Ambiguous asset in " + path); return null; }
                    found = name;
                }
                T asset = found != null ? bundle.LoadAsset<T>(found) : null;
                if (asset == null) WarnOnce(path, "Missing typed asset in " + path + "; authored materials retained.");
                return asset;
            }
            catch (Exception e)
            {
                WarnOnce(path, "Could not load " + path + ": " + e.Message);
                return null;
            }
        }

        private void RestoreAuthored()
        {
            foreach (var binding in bindings) binding.Restore();
            boundPattern = lastFrame = -1;
            boundFrameCount = 0;
        }

        private void WarnOnce(string key, string message)
        {
            if (warnings.Add(key)) Debug.LogWarning("[Cyalume] " + message, this);
        }

        private void OnDestroy()
        {
            foreach (var binding in bindings) binding.Dispose();
        }

        private sealed class MaterialSlot
        {
            public int Index;
            public float MinV, MaxV, ScaleY;
            public bool HasUv, UvReadable;
            public Material Instance;
        }

        private sealed class RendererBinding
        {
            public readonly bool Random;
            public readonly List<MaterialSlot> Slots = new List<MaterialSlot>();
            private readonly MeshRenderer renderer;
            private readonly Material[] authored;
            private readonly bool enabled;
            private Material[] instances;
            private bool applied;

            public RendererBinding(MeshRenderer target, bool random)
            {
                renderer = target;
                Random = random;
                enabled = target.enabled;
                authored = target.sharedMaterials;
                var filter = target.GetComponent<MeshFilter>();
                var mesh = filter != null ? filter.sharedMesh : null;
                bool hasUv = mesh != null && mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0)
                    && mesh.GetVertexAttributeDimension(UnityEngine.Rendering.VertexAttribute.TexCoord0) >= 2;
                bool uvReadable = mesh != null && mesh.isReadable;
                var uv = hasUv && uvReadable ? mesh.uv : null;
                for (int i = 0; i < authored.Length; i++)
                {
                    Material material = authored[i];
                    if (material == null || material.shader == null || !material.HasProperty(MainTexture)) continue;
                    string shader = material.shader.name;
                    // shader_dec.bundle: penlight shaders only; MobShadow is a separate material/channel.
                    if (shader != "Gallop/3D/Live/Cyalume/CyalumeDefault"
                        && shader != "Gallop/3D/Live/Cyalume/CyalumeDefault_hq") continue;
                    var slot = new MaterialSlot { Index = i, ScaleY = material.GetTextureScale(MainTexture).y,
                        HasUv = hasUv && i < mesh.subMeshCount, UvReadable = uvReadable,
                        MinV = float.PositiveInfinity, MaxV = float.NegativeInfinity };
                    if (uv != null && i < mesh.subMeshCount)
                    {
                        var indices = mesh.GetIndices(i);
                        slot.HasUv = indices.Length > 0;
                        foreach (int index in indices)
                        {
                            if (index < 0 || index >= uv.Length || !CyalumeChoreography.IsFinite(uv[index].y))
                            { slot.HasUv = false; break; }
                            slot.MinV = Math.Min(slot.MinV, uv[index].y);
                            slot.MaxV = Math.Max(slot.MaxV, uv[index].y);
                        }
                    }
                    Slots.Add(slot);
                }
            }

            public bool IsCompatible(int frames, int height)
            {
                if (renderer == null) return false;
                foreach (var slot in Slots)
                    if (!CyalumeChoreography.IsAtlasCompatible(frames, height, slot.HasUv, slot.UvReadable,
                        slot.MinV, slot.MaxV, slot.ScaleY)) return false;
                return true;
            }

            public void Apply(bool active, Texture2D texture)
            {
                if (renderer == null) return;
                applied = true;
                renderer.enabled = active;
                if (!active) return;
                if (instances == null)
                {
                    instances = (Material[])authored.Clone();
                    foreach (var slot in Slots)
                    {
                        slot.Instance = new Material(authored[slot.Index]);
                        instances[slot.Index] = slot.Instance;
                    }
                }
                foreach (var slot in Slots) slot.Instance.SetTexture(MainTexture, texture);
                renderer.sharedMaterials = instances;
            }

            public void SetOffset(float y)
            {
                // UpdateAnimation RVA 0x4A6D780 changes offset only; preserve authored texture scale.
                foreach (var slot in Slots)
                    if (slot.Instance != null) slot.Instance.SetTextureOffset(MainTexture, new Vector2(0f, y));
            }

            public void Restore()
            {
                if (!applied || renderer == null) return;
                renderer.sharedMaterials = authored;
                renderer.enabled = enabled;
                applied = false;
            }

            public void Dispose()
            {
                Restore();
                foreach (var slot in Slots)
                    if (slot.Instance != null) UnityEngine.Object.Destroy(slot.Instance);
            }
        }
    }
}
