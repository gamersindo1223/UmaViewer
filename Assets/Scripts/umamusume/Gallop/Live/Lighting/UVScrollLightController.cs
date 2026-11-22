using System.Collections.Generic;
using UnityEngine;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    // Port of the game's UVScrollLightController (decoded Live/UVScrollLightController.cs, TypeDefIndex
    // 26479). Drives the scrolling additive stage-light panels (shader Gallop/3D/Live/Stage/
    // LightAdd1_UVAlphaMask, material mtl_env_live10129_uv_light000 — the truss neon + neon floor shapes)
    // from the timeline's UVScrollLight channel. ShaderManager.GetPropertyName confirms:
    //   #148 -> _MulColor0   #149 -> _MulColor1   #151 -> _ColorPower   #68 -> _AppTime
    //   #257/#258 -> _UVScrollX/Y (speed)   #259/#260 -> _UVScrollOffsetX/Y   #42 -> _MainTex
    //
    //   * Setup() walks a root's renderers, instances + caches the materials whose shader name contains
    //     "LightAdd1_UVAlphaMask" (or whose material name contains "uv_light").
    //   * UpdateInfo() takes the timeline's per-frame UVScrollLightUpdateInfo.
    //   * Update(time) is the APPLY: writes mulColor0/1, colorPower, the scrolling UV (offset + speed*time)
    //     and _AppTime onto every cached material.
    public sealed class UVScrollLightController
    {
        private static readonly int IdMulColor0       = Shader.PropertyToID("_MulColor0");
        private static readonly int IdMulColor1       = Shader.PropertyToID("_MulColor1");
        private static readonly int IdColorPower      = Shader.PropertyToID("_ColorPower");
        private static readonly int IdUVScrollX       = Shader.PropertyToID("_UVScrollX");
        private static readonly int IdUVScrollY       = Shader.PropertyToID("_UVScrollY");
        private static readonly int IdUVScrollOffsetX = Shader.PropertyToID("_UVScrollOffsetX");
        private static readonly int IdUVScrollOffsetY = Shader.PropertyToID("_UVScrollOffsetY");
        private static readonly int IdMainTex         = Shader.PropertyToID("_MainTex");
        private static readonly int IdAppTime         = Shader.PropertyToID("_AppTime");

        private const string ShaderToken   = "LightAdd1_UVAlphaMask";
        private const string MaterialToken = "uv_light";

        private bool _isInitialized;
        private bool _ownsMaterials;
        private Material[] _materialArray;

        public UVScrollLightController() { }

        // October0x699E40: StageController supplies already-instanced exact material
        // groups. Their lifetime belongs to the stage, not this update-only controller.
        public UVScrollLightController(Material[] materials)
        {
            _materialArray = materials ?? throw new System.ArgumentNullException(nameof(materials));
            _isInitialized = materials.Length > 0;
        }

        // ---- timeline state (from UVScrollLightUpdateInfo) ----
        private Color _mulColor0  = Color.white;
        private Color _mulColor1  = Color.white;
        private float _colorPower;
        private float _scrollOffsetX;
        private float _scrollOffsetY;
        private float _scrollSpeedX;
        private float _scrollSpeedY;
        private float _elapsedTime;
        private Texture2D _texture;
        private bool _isEnabledTexture;

        public bool IsInitialized => _isInitialized;
        public int MaterialCount => _materialArray != null ? _materialArray.Length : 0;

        // Walk the root's renderers, instance + cache every UVScroll-light material. Returns false
        // (stays uninitialised) if the root has no matching renderer. Mirrors BlinkLightController.Setup.
        public bool Setup(GameObject root)
        {
            if (root == null)
            {
                return false;
            }

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var list = new List<Material>();
            foreach (var r in renderers)
            {
                if (r == null || r is ParticleSystemRenderer)
                {
                    continue;
                }
                var shared = r.sharedMaterial;
                if (shared == null || shared.shader == null)
                {
                    continue;
                }
                bool shaderMatch = shared.shader.name.Contains(ShaderToken);
                bool nameMatch = shared.name.Contains(MaterialToken);
                if (!shaderMatch && !nameMatch)
                {
                    continue;
                }
                var mat = r.material; // instanced copy — never touch the shared bundle material
                if (mat != null)
                {
                    list.Add(mat);
                }
            }

            if (list.Count == 0)
            {
                return false;
            }
            _materialArray = list.ToArray();
            _ownsMaterials = true;
            _isInitialized = true;
            return true;
        }

        // Store the timeline's per-frame state (decoded UpdateInfo, RVA 0x4A1ADE0).
        public void UpdateInfo(ref UVScrollLightUpdateInfo info)
        {
            if (!_isInitialized)
            {
                return;
            }
            _mulColor0        = info.color0;
            _mulColor1        = info.color1;
            _colorPower       = info.colorPower;
            _scrollOffsetX    = info.scrollOffsetX;
            _scrollOffsetY    = info.scrollOffsetY;
            _scrollSpeedX     = info.scrollSpeedX;
            _scrollSpeedY     = info.scrollSpeedY;
            _elapsedTime      = info.progressTime;
            _texture          = info.texture;
            _isEnabledTexture = info.isEnabledTexture;
        }

        // Native Update RVA 0x4A1AE50: movss +0x3C -> property 151, +0x40/+0x44 ->
        // 259/260, +0x48/+0x4C -> 257/258, +0x50 -> 68. Names verified against the
        // running game's ShaderManager.GetPropertyName, not inferred from declaration order.
        // _AppTime is key-relative elapsed time; _ColorPowerMultiply stays authored.

        public void Update(float time)
        {
            if (!_isInitialized || _materialArray == null)
            {
                return;
            }

            for (int i = 0; i < _materialArray.Length; i++)
            {
                var mat = _materialArray[i];
                if (mat == null)
                {
                    continue;
                }
                mat.SetColor(IdMulColor0, _mulColor0);
                mat.SetColor(IdMulColor1, _mulColor1);
                mat.SetFloat(IdColorPower, _colorPower);
                mat.SetFloat(IdUVScrollOffsetX, _scrollOffsetX);
                mat.SetFloat(IdUVScrollOffsetY, _scrollOffsetY);
                mat.SetFloat(IdUVScrollX, _scrollSpeedX);
                mat.SetFloat(IdUVScrollY, _scrollSpeedY);
                mat.SetFloat(IdAppTime, _elapsedTime);
                if (_isEnabledTexture && _texture != null)
                {
                    mat.SetTexture(IdMainTex, _texture);
                }
            }
        }

        public void Release()
        {
            // October0x4E0D6F0 releases only renderer-constructor-owned instances.
            if (_ownsMaterials && _materialArray != null)
            {
                foreach (var material in _materialArray)
                {
                    if (material == null) continue;
                    if (Application.isPlaying) Object.Destroy(material);
                    else Object.DestroyImmediate(material);
                }
            }
            _materialArray = null;
            _ownsMaterials = false;
            _isInitialized = false;
        }
    }
}
