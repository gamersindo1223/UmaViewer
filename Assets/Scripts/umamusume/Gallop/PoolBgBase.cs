using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    /// <summary>October TypeDef1086, 0x3523930/0x3523DE0/0x3523EC0.</summary>
    [ExecuteInEditMode]
    public sealed class PoolBgBase : MonoBehaviour
    {
        public float waterPlaneY = -0.3f; // .ctor0x3523FB0; retained data, not the side-test owner.
        public Material outsideWaterMaterial;
        public Material insideWaterMaterial;
        PoolWaterMaterialLease materialLease;
        readonly HashSet<PoolWater> boundWaters = new HashSet<PoolWater>();
        bool underWater;
        public Material Material => materialLease?.Material;
        public bool IsUnderWater => underWater;
        public int BoundWaterCount => boundWaters.Count;

        internal void BindWater(PoolWater water)
        {
            if (!boundWaters.Add(water)) return;
            try
            {
                bool cold = materialLease == null;
                if (!Initialize()) { boundWaters.Remove(water); return; }
                // Renderer-feature rebind does not send Unity OnEnable. Reconstruct
                // its native outside-material initialization only for a cold lease;
                // another water's retained material/side state must remain untouched.
                if (cold && outsideWaterMaterial != null) CopyKeepingTextures(outsideWaterMaterial);
            }
            catch { boundWaters.Remove(water); throw; }
        }
        internal void UnbindWater(PoolWater water)
        {
            if (boundWaters.Remove(water) && boundWaters.Count == 0) ReleaseResources();
        }

        public bool Initialize()
        {
            if (materialLease != null) { materialLease.AssertCurrent(); return true; }
            var renderer = GetComponent<Renderer>();
            if (renderer == null) return false;
            materialLease = PoolWaterMaterialLease.Acquire(renderer);
            return true;
        }
        void Awake() { if (gameObject.scene.IsValid() && GetComponent<Renderer>()?.sharedMaterial != null) Initialize(); }
        void OnEnable()
        {
            if (!gameObject.scene.IsValid() || GetComponent<Renderer>()?.sharedMaterial == null || !Initialize()) return;
            if (outsideWaterMaterial != null) CopyKeepingTextures(outsideWaterMaterial);
        }
        public void SetUnderWater(bool isUnderWater)
        {
            if (underWater == isUnderWater || !Initialize()) return;
            underWater = isUnderWater;
            CopyKeepingTextures(underWater ? insideWaterMaterial : outsideWaterMaterial);
        }
        void CopyKeepingTextures(Material source)
        {
            materialLease.AssertCurrent();
            if (source == null) throw new InvalidOperationException("PoolBgBase is missing its authored " + (underWater ? "inside" : "outside") + " material.");
            // KeepTexture0x3523AC0 / CopyMaterialWithoutTexture0x50D4F00.
            // Native preserves texture references ONLY; template scale/offset, shader,
            // keywords and other properties are copied, not a cloned 'approximate' palette.
            var material = materialLease.Material;
            var names = material.GetTexturePropertyNames();
            var textures = new Texture[names.Length];
            for (int i = 0; i < names.Length; i++) textures[i] = material.GetTexture(names[i]);
            PoolWaterMaterialLease.CopyMaterial(source, material);
            for (int i = 0; i < names.Length; i++) material.SetTexture(names[i], textures[i]);
        }
        public void ReleaseResources()
        {
            // A single feature/water removal must not invalidate a retained sibling.
            if (boundWaters.Count != 0) return;
            materialLease?.Dispose(); materialLease = null;
            underWater = false;
        }
        void OnDestroy() { boundWaters.Clear(); ReleaseResources(); }
    }
}
