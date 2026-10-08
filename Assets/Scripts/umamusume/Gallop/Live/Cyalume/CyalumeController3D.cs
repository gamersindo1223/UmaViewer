using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Gallop.Cyalume;

namespace Gallop.Live.Cyalume
{
    public class CyalumeController3D : CyalumeControllerBase
    {
        public float targetFPS = 30.0f;
        float y_offset = -1.0f;   // -1 = not yet applied
        GameObject CyalumeObj;
        private readonly List<Material> CyalumeMaterials = new List<Material>();
        // Parallel to CyalumeMaterials: the owning GameObject name, which encodes the colour index
        // ("cyalume_r018_front" -> 18). The material's own name does not carry it.
        private readonly List<string> CyalumeOwnerNames = new List<string>();
        // Frames in the authored penlight strip. The texture is a square atlas of stacked frames,
        // so one frame is 1/frameCount of the V range (the old code hardcoded 1/32 == 0.03125).
        private int frameCount = 32;

        private void Awake()
        {
            InitializeCyalume();
            gameObject.GetComponent<CyalumeController3D>().enabled = true;
        }

        // The penlight wave is DRIVEN BY LIVE TIME, not by wall-clock deltaTime.
        //
        // Decoded (Gallop.Cyalume.CyalumeControllerBase, GameAssembly_rebased_fresh.dll):
        //     int CalcAnimationFrameNo(float time, float speed, float frameTime)
        // and its caller CyalumeChoreographyWork.GetNowChoreographyCyalumeData (RVA 0x4A6B8C0)
        // picks the LAST authored pattern whose `StartTime` (ChoreographyCyalumeData +0x38) is
        // <= the work's `ChoreographyTime`, then uses `elapsed = ChoreographyTime - StartTime`.
        // So the frame index is a pure function of the show's timeline position.
        //
        // The previous version accumulated `Time.deltaTime` and stepped by 1/32 whenever it
        // passed 1/targetFPS, subtracting only ONE interval per frame. Any editor hitch made the
        // accumulator grow without bound, so a single frame could advance several strip frames at
        // once — the reported "lightsticks teleport up and down". It also kept animating while the
        // timeline was paused, because it never looked at live time.
        private void LateUpdate()
        {
            if (CyalumeMaterials.Count == 0)
                return;

            float t = (Director.instance != null) ? Director.instance._liveCurrentTime : 0f;
            if (t < 0f) t = 0f;

            // Frame index from the timeline position: `targetFPS` strip-frames per second of show.
            int frame = (int)(t * targetFPS);
            frame %= frameCount;
            if (frame < 0) frame += frameCount;

            float newOffset = (float)frame / frameCount;
            if (Mathf.Approximately(newOffset, y_offset))
                return;                       // unchanged this frame -> nothing to push

            y_offset = newOffset;
            for (int i = 0; i < CyalumeMaterials.Count; i++)
            {
                if (CyalumeMaterials[i] != null)
                    CyalumeMaterials[i].SetTextureOffset("_MainTex", new Vector2(0, y_offset));
            }
        }

        public void InitializeCyalume()
        {
            AssetHolder CyalumeAssetHolder = gameObject.GetComponent<AssetHolder>();
            List<StringObjectPair> CyalumeObject = CyalumeAssetHolder._assetTable.list;
            foreach (StringObjectPair obj in CyalumeObject)
            {
                GameObject tempObj = Instantiate((GameObject)obj.Value, transform);
                if (obj.Value.name.Contains("cyalume"))
                {
                    CyalumeObj = tempObj;
                    // Collect EVERY cyalume penlight material (front + back depth layers, all sub-renderers).
                    // The old code captured only the FIRST MeshRenderer's material, so the other layer
                    // (e.g. cyalume_r###_front) kept _MainTex = null and rendered the whole crowd WHITE.
                    foreach (var mr in tempObj.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (mr == null) continue;
                        var mat = mr.material;
                        if (mat != null && mat.shader != null && mat.shader.name.Contains("Cyalume") && mat.HasProperty("_MainTex"))
                        {
                            CyalumeMaterials.Add(mat);
                            CyalumeOwnerNames.Add(mr.gameObject.name);
                        }
                    }
                }
            }

            ApplyCyalumeColor();
        }

        // Compiled-shader truth (Gallop/3D/Live/Cyalume/CyalumeDefault ps_4_0):
        //     color = tex2D(_MainTex, uv) * vertexColor          // ONE property: _MainTex
        // The penlight colour comes ENTIRELY from the per-colour-index atlas slice
        //     live/cyalume/m{music:d04}/tex_live_cyalume_m{music}_{index:000}
        // plus the per-vertex colours. Object names encode the index: "_r018" = random-pattern
        // index 18, "_d" = default. The old code assigned whichever texture it found first (and
        // fell back to a 1x64 gradient), so indices that need a different slice rendered wrong —
        // the reported "broken cyalume_r018_front".
        private void ApplyCyalumeColor()
        {
            if (CyalumeMaterials.Count == 0) return;
            int musicId = (Director.instance != null && Director.instance.live != null) ? Director.instance.live.MusicId : 0;

            // Collect the authored slices for this song, keyed by index.
            var slices = LoadCyalumeSlices(musicId);

            int assigned = 0, missing = 0;
            for (int mi = 0; mi < CyalumeMaterials.Count; mi++)
            {
                var mat = CyalumeMaterials[mi];
                if (mat == null) continue;
                string owner = (mi < CyalumeOwnerNames.Count) ? CyalumeOwnerNames[mi] : mat.name;
                int index = ParseCyalumeIndex(owner);
                Texture2D tex = null;
                if (index >= 0 && slices.TryGetValue(index, out var t)) tex = t;
                if (tex == null && slices.Count > 0) tex = slices[0];           // fall back to slice 0
                if (tex == null) tex = BuildFallbackColorStrip();
                if (tex == null) continue;
                mat.SetTexture("_MainTex", tex);
                assigned++;
                if (index >= 0 && !slices.ContainsKey(index)) missing++;
            }
            Debug.Log($"[Cyalume] music {musicId}: {assigned} material(s) textured from {slices.Count} authored slice(s)"
                      + (missing > 0 ? $" ({missing} fell back — index not authored for this song)" : "")
                      + (slices.Count == 0 ? " — NONE authored, used synthesized gradient" : ""));
        }

        // The index encoded in a cyalume object/material name: "..._r018..." -> 18, "..._d..." -> 0.
        private static int ParseCyalumeIndex(string name)
        {
            if (string.IsNullOrEmpty(name)) return -1;
            int i = name.LastIndexOf("_r", System.StringComparison.OrdinalIgnoreCase);
            if (i >= 0)
            {
                int j = i + 2, val = 0, digits = 0;
                while (j < name.Length && char.IsDigit(name[j])) { val = val * 10 + (name[j] - '0'); j++; digits++; }
                if (digits > 0) return val;
            }
            if (name.IndexOf("_d", System.StringComparison.OrdinalIgnoreCase) >= 0) return 0;
            return -1;
        }

        // Load every authored slice for the song: live/cyalume/m{music}/tex_live_cyalume_m{music}_{index}.
        private static Dictionary<int, Texture2D> LoadCyalumeSlices(int musicId)
        {
            var result = new Dictionary<int, Texture2D>();
            var main = UmaViewerMain.Instance;
            if (main == null || main.AbList == null || musicId <= 0) return result;
            string prefix = $"live/cyalume/m{musicId}/tex_live_cyalume_m{musicId}_";
            foreach (var kv in main.AbList)
            {
                string key = kv.Key;
                if (string.IsNullOrEmpty(key) || !key.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase)) continue;
                string tail = key.Substring(prefix.Length);
                int idx;
                if (!int.TryParse(tail, out idx)) continue;
                try
                {
                    var bundle = UmaAssetManager.LoadAssetBundle(kv.Value, true);
                    if (bundle == null) continue;
                    foreach (var an in bundle.GetAllAssetNames())
                    {
                        var t = bundle.LoadAsset<Texture2D>(an);
                        if (t != null) { result[idx] = t; break; }
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[Cyalume] slice {idx} load failed: {e.Message}");
                }
            }
            return result;
        }

        private static Texture2D BuildFallbackColorStrip()
        {
            const int h = 64;
            var tex = new Texture2D(1, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                name = "cyalume_fallback_strip"
            };
            var cols = new Color[h];
            Color blue = new Color(0.20f, 0.45f, 1f);
            Color purple = new Color(0.65f, 0.30f, 1f);
            Color pink = new Color(1f, 0.35f, 0.80f);
            for (int i = 0; i < h; i++)
            {
                float t = (float)i / (h - 1);
                cols[i] = (t < 0.5f) ? Color.Lerp(blue, purple, t * 2f) : Color.Lerp(purple, pink, (t - 0.5f) * 2f);
            }
            tex.SetPixels(cols);
            tex.Apply();
            return tex;
        }
    }
}