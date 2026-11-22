using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop
{
    /// <summary>October TypeDef1084. Near/far materials are selected by the authored locator's right plane.</summary>
    [ExecuteInEditMode]
    public sealed class BgBeachSeaCompMat : MonoBehaviour
    {
        public enum SeaMaterial { None = 0, Far = 1, Near = 2 }
        [SerializeField] Material _matFarSea = null;
        [SerializeField] Material _matNearSea = null;
        public const string LocatorName = "ChangeMaterialLocator"; // Native metadata literal6709.
        Transform locator;
        PoolWater poolWater;
        PoolWaterMaterialLease materialLease;
        readonly HashSet<PoolWater> boundWaters = new HashSet<PoolWater>();
        public Material Material => materialLease?.Material;
        public SeaMaterial SelectedMaterial { get; private set; }
        public int BoundWaterCount => boundWaters.Count;
        internal void BindWater(PoolWater water)
        {
            if (!boundWaters.Add(water)) return;
            try { Initialize(); }
            catch { boundWaters.Remove(water); throw; }
        }
        internal void UnbindWater(PoolWater water)
        {
            if (boundWaters.Remove(water) && boundWaters.Count == 0) ReleaseResources();
        }

        public void Initialize()
        {
            // OnEnable0x351D520: sibling locator, same-object Renderer and PoolWater.
            locator = transform.parent != null ? transform.parent.Find(LocatorName) : null;
            poolWater = GetComponent<PoolWater>();
            if (materialLease == null) materialLease = PoolWaterMaterialLease.Acquire(GetComponent<Renderer>());
            else materialLease.AssertCurrent();
        }
        void OnEnable()
        {
            if (gameObject.scene.IsValid() && GetComponent<Renderer>()?.sharedMaterial != null) Initialize();
        }
        public static SeaMaterial SelectMaterial(Vector3 camera, Vector3 locatorPosition, Vector3 locatorRight)
            => Vector3.Dot(camera - locatorPosition, locatorRight) > 0 ? SeaMaterial.Near : SeaMaterial.Far;
        public void UpdateMaterial(Camera camera)
        {
            if (materialLease == null) Initialize();
            if (locator == null || camera == null) return; // Native explicit early-outs.
            if (poolWater == null) return;
            materialLease.AssertCurrent();
            SelectedMaterial = SelectMaterial(camera.transform.position, locator.position, locator.right);
            Material source = SelectedMaterial == SeaMaterial.Near ? _matNearSea : _matFarSea;
            if (source == null) throw new InvalidOperationException("BgBeachSeaCompMat is missing its authored " + SelectedMaterial + " material.");
            // 0x351D640 compares material NAME, not object identity; keep that ordering
            // because PoolWater and this component share the same first material clone.
            if (!string.Equals(Material.name, source.name, StringComparison.Ordinal))
                PoolWaterMaterialLease.CopyMaterial(source, Material);
            poolWater.EnableRefractionCharLayer = SelectedMaterial == SeaMaterial.Near;
            poolWater.ApplyMaterial(Material);
        }
        public void ReleaseResources()
        {
            if (boundWaters.Count != 0) return;
            materialLease?.Dispose(); materialLease = null;
            locator = null; poolWater = null; SelectedMaterial = SeaMaterial.None;
        }
        void OnDestroy() { boundWaters.Clear(); ReleaseResources(); }
    }
}
