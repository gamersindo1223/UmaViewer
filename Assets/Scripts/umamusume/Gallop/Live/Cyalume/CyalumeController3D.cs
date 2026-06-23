using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Gallop.Cyalume;

namespace Gallop.Live.Cyalume
{
    public class CyalumeController3D : CyalumeControllerBase
    {
        public float targetFPS = 30.0f;
        float passedtime = 0.0f;
        float y_offset = 0.0f;
        GameObject CyalumeObj;
        private readonly List<Material> CyalumeMaterials = new List<Material>();

        private void Awake()
        {
            InitializeCyalume();
            gameObject.GetComponent<CyalumeController3D>().enabled = true;
        }

        private void LateUpdate()
        {
            if (CyalumeMaterials.Count == 0)
                return;

            float intervaltime = 1.0f / targetFPS;
            passedtime += Time.deltaTime;

            if (passedtime >= intervaltime)
            {
                y_offset += (float)0.03125;
                if (y_offset >= 1.0f)
                {
                    y_offset = 0.0f;
                }
                for (int i = 0; i < CyalumeMaterials.Count; i++)
                {
                    if (CyalumeMaterials[i] != null)
                        CyalumeMaterials[i].SetTextureOffset("_MainTex", new Vector2(0, y_offset));
                }
                passedtime -= intervaltime;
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
                        }
                    }
                }
            }

            ApplyCyalumeColor();
        }

        // The cyalume penlights render uniform WHITE because the controller only scrolls the
        // _MainTex Y offset (a frame selector) but never assigns a colour strip — _MainTex stays
        // blank (LIGHTING_PORT_BODIES.md §B). Assign a real per-song colour texture if one exists
        // in the asset list, else a synthesized blue->purple->pink gradient so the crowd reads
        // coloured. The existing Y-scroll then steps through the strip over time.
        private void ApplyCyalumeColor()
        {
            if (CyalumeMaterials.Count == 0) return;
            int musicId = (Director.instance != null && Director.instance.live != null) ? Director.instance.live.MusicId : 0;
            Texture2D colorTex = LoadCyalumeColorTexture(musicId);
            string source = "authored";
            if (colorTex == null) { colorTex = BuildFallbackColorStrip(); source = "synthesized gradient"; }
            if (colorTex != null)
            {
                foreach (var mat in CyalumeMaterials)
                {
                    if (mat != null) mat.SetTexture("_MainTex", colorTex);
                }
                Debug.Log($"[Cyalume] assigned colour strip ({source}) to {CyalumeMaterials.Count} cyalume material(s) (music {musicId}).");
            }
        }

        // Look for a cyalume colour texture in the loaded asset list. Prefer a per-song match,
        // then any common cyalume texture. Mirrors UmaAssetManager texture loading
        // (AbList entry -> LoadAssetBundle -> LoadAsset<Texture2D>).
        private static Texture2D LoadCyalumeColorTexture(int musicId)
        {
            var main = UmaViewerMain.Instance;
            if (main == null || main.AbList == null) return null;
            UmaDatabaseEntry best = null;
            foreach (var kv in main.AbList)
            {
                string key = kv.Key;
                if (string.IsNullOrEmpty(key)) continue;
                if (key.IndexOf("cyalume", System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (key.IndexOf("tex", System.StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (key.Contains("pfb_") || key.Contains("mtl_")) continue; // skip prefab/material
                if (musicId > 0 && key.Contains(musicId.ToString())) { best = kv.Value; break; }
                if (best == null) best = kv.Value;
            }
            if (best == null) return null;
            try
            {
                var bundle = UmaAssetManager.LoadAssetBundle(best, true);
                if (bundle == null) return null;
                foreach (var name in bundle.GetAllAssetNames())
                {
                    var t = bundle.LoadAsset<Texture2D>(name);
                    if (t != null) return t;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[Cyalume] colour texture load failed: {e.Message}");
            }
            return null;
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