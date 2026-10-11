using System.Collections.Generic;
using UnityEngine;
using Gallop.Live.Cutt;

namespace Gallop.Live
{
    // Port of the game's UVScrollLightController (decoded Live/UVScrollLightController.cs, TypeDefIndex
    // 26479). Drives the scrolling additive stage-light panels (shader Gallop/3D/Live/Stage/
    // LightAdd1_UVAlphaMask, material mtl_env_live10129_uv_light000 — the truss neon + neon floor shapes)
    // from the timeline's UVScrollLight channel. Decoded magic shader-property indices resolve to:
    //   #148 -> _MulColor0   #149 -> _MulColor1   #68/#151 -> _ColorPower
    //   #259 -> _UVScrollX (speedX)  #260 -> _UVScrollY (speedY)
    //   #257 -> _UVScrollOffsetX     #258 -> _UVScrollOffsetY   #42 -> _MainTex   (_AppTime = time)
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
        private Material[] _materialArray;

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

        // Per-frame apply — VERBATIM game mapping (raw-disassembly of Update RVA 0x4A1AE50,
        // 2026-10-11: the six movss loads map controller fields to property ids in call order):
        //   _ColorPower(151)        <- _colorPower       (controller +0x3C)
        //   _UVScrollX(259)         <- _scrollOffsetX    (+0x40)   — RAW values; the SHADER accumulates
        //   _UVScrollY(260)         <- _scrollOffsetY    (+0x44)     the uv itself (v1 + X×(Y,Z) + W…),
        //   _UVScrollOffsetX(257)   <- _scrollSpeedX     (+0x48)     so these are NOT pre-computed
        //   _UVScrollOffsetY(258)   <- _scrollSpeedY     (+0x4C)
        //   _ColorPowerMultiply(68) <- _elapsedTime      (+0x50)   — the ring FADES IN over the key:
        //   no _AppTime write (the port's progressTime-into-_AppTime was injecting uv.y drift — the
        //   ring-hue cycler).
        // The old port scheme (speed into _UVScrollX/Y, accumulated offset into _UVScrollOffset*/,
        // multiply left at authored 1.0, progressTime into _AppTime) put every value in the wrong
        // property and lost the fade-in.
        private static readonly int IdColorPowerMultiply = Shader.PropertyToID("_ColorPowerMultiply");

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
                mat.SetFloat(IdUVScrollX, _scrollOffsetX);
                mat.SetFloat(IdUVScrollY, _scrollOffsetY);
                mat.SetFloat(IdUVScrollOffsetX, _scrollSpeedX);
                mat.SetFloat(IdUVScrollOffsetY, _scrollSpeedY);
                if (mat.HasProperty(IdColorPowerMultiply))
                {
                    mat.SetFloat(IdColorPowerMultiply, _elapsedTime);
                }
                if (_isEnabledTexture && _texture != null)
                {
                    mat.SetTexture(IdMainTex, _texture);
                }
            }
        }

        public void Release()
        {
            if (_materialArray != null)
            {
                for (int i = 0; i < _materialArray.Length; i++)
                {
                    if (_materialArray[i] != null)
                    {
                        Object.Destroy(_materialArray[i]); // instanced copies — clean up
                    }
                }
                _materialArray = null;
            }
            _isInitialized = false;
        }
    }
}
