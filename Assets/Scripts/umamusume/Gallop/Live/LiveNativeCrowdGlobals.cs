using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Native Stage crowd globals with conditional ownership/restoration.</summary>
    public sealed class LiveNativeCrowdGlobals : IDisposable
    {
        public const string MobColorProperty = "_MobColor";
        public const string MobMatrixProperty = "_MobGroupMatrix";
        public const string CyalumeMatrixProperty = "_CyalumeGroupMatrix";
        public const string MobMaskProperty = "_MobMaskPosArray";
        public const string CyalumeMaskProperty = "_CyalumeMaskPosArray";
        readonly Matrix4x4[] mobMatrices, cyalumeMatrices;
        readonly ArrayLease<Matrix4x4> mobMatrixLease, cyalumeMatrixLease;
        readonly ArrayLease<Vector4> mobMaskLease, cyalumeMaskLease;
        Color baselineColor, lastColor, mobColor, ambient;
        Vector4[] mask;
        Renderer[] mobRenderers;
        bool cyalumeEnabled, mobInitialized, mobDirty, cyalumeDirty, disposed, wroteColor;
        public bool MobInitialized => mobInitialized;
        public bool CyalumeEnabled => cyalumeEnabled;
        public bool MobDirty => mobDirty;
        public bool CyalumeDirty => cyalumeDirty;
        public Color PublishedMobColor => mobColor * ambient;
        // Unity has no API to clear/shrink a global array allocation. This reports that
        // limitation without pretending a padded value restore removed its allocation.
        public bool ArrayAllocationRestorationLimited => mobMatrixLease.AllocationRetained || cyalumeMatrixLease.AllocationRetained
            || mobMaskLease.AllocationRetained || cyalumeMaskLease.AllocationRetained;
        public LiveNativeCrowdGlobals(LiveNativeCrowdProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            mobMatrices = new Matrix4x4[profile.GroupCount]; cyalumeMatrices = new Matrix4x4[profile.GroupCount];
            // CyalumeControllerBase ctor0x4E44270 supplies identities. Mob ctor allocates
            // zeros; only Initialize(target)0x4E44C00 changes them to identities.
            for (int i = 0; i < cyalumeMatrices.Length; i++) cyalumeMatrices[i] = Matrix4x4.identity;
            mobColor = ambient = profile.DefaultColor.InColor;
            mobMatrixLease = Matrices(MobMatrixProperty); cyalumeMatrixLease = Matrices(CyalumeMatrixProperty);
            mobMaskLease = Vectors(MobMaskProperty); cyalumeMaskLease = Vectors(CyalumeMaskProperty);
        }
        static ArrayLease<Matrix4x4> Matrices(string name) => new ArrayLease<Matrix4x4>(
            () => Shader.GetGlobalMatrixArray(name), values => Shader.SetGlobalMatrixArray(name, values));
        static ArrayLease<Vector4> Vectors(string name) => new ArrayLease<Vector4>(
            () => Shader.GetGlobalVectorArray(name), values => Shader.SetGlobalVectorArray(name, values));
        public void InitializeMob(GameObject target, Color color)
        {
            Check(); if (target == null) return;
            mobRenderers = target.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < mobMatrices.Length; i++) mobMatrices[i] = Matrix4x4.identity;
            mobInitialized = mobDirty = true; SetMobColor(color);
        }
        public void ClearMob() { Check(); mobRenderers = null; mobInitialized = mobDirty = false; }
        public void InitializeCyalume(bool enabled) { Check(); cyalumeEnabled = enabled; cyalumeDirty = true; }
        public void SetCyalumeEnabled(bool enabled) { Check(); cyalumeEnabled = enabled; }
        public void SetAmbientColor(Color value) { Check(); ambient = value; PublishColor(); }
        public void SetMobColor(Color value) { Check(); mobColor = value; PublishColor(); }
        void PublishColor()
        {
            // MobShadowController0x4E44E85: non-null renderer array (including empty)
            // gates publication. MaskPosArray setter stores; colour publication uploads it.
            if (mobRenderers == null) return;
            Color before = Shader.GetGlobalColor(MobColorProperty);
            if (!wroteColor || !before.Equals(lastColor)) baselineColor = before;
            Shader.SetGlobalColor(MobColorProperty, mobColor * ambient);
            lastColor = Shader.GetGlobalColor(MobColorProperty); wroteColor = true;
            if (mask != null) mobMaskLease.Publish(mask);
        }
        public void SetAudienceWorldPositionArray(Vector4[] positions, bool initialized)
        {
            Check();
            //0x4E43A2C: initialized && cyalumeEnabled && nonempty, not mob visibility.
            if (!initialized || !cyalumeEnabled || positions == null || positions.Length == 0) return;
            if (positions.Length > 10) throw new ArgumentException("Native crowd shader exposes ten mask entries; do not silently truncate.", nameof(positions));
            cyalumeMaskLease.Publish(positions);
            mask = positions; // Native stores SAME live array; ArrayLease snapshots actual GPU publication separately.
        }
        public void ApplyMobControl(ref MobCyalumeUpdateInfo info)
        {
            Check(); if (!mobInitialized) return;
            mobMatrices[info.GroupIndex].SetTRS(info.Position, info.Rotation, info.Scale); mobDirty = true;
        }
        public void ApplyCyalumeControl(ref MobCyalumeUpdateInfo info)
        { Check(); cyalumeMatrices[info.GroupIndex].SetTRS(info.Position, info.Rotation, info.Scale); cyalumeDirty = true; }
        public Matrix4x4 MobMatrix(int index) => mobMatrices[index];
        public Matrix4x4 CyalumeMatrix(int index) => cyalumeMatrices[index];
        public void Flush()
        {
            Check();
            if (mobInitialized && mobDirty) { mobMatrixLease.Publish(mobMatrices); mobDirty = false; }
            if (cyalumeEnabled && cyalumeDirty) { cyalumeMatrixLease.Publish(cyalumeMatrices); cyalumeDirty = false; }
        }
        void Check() { if (disposed) throw new ObjectDisposedException(nameof(LiveNativeCrowdGlobals)); }
        public void Dispose()
        {
            if (disposed) return; disposed = true;
            if (wroteColor && Shader.GetGlobalColor(MobColorProperty).Equals(lastColor)) Shader.SetGlobalColor(MobColorProperty, baselineColor);
            mobMatrixLease.Dispose(); cyalumeMatrixLease.Dispose(); mobMaskLease.Dispose(); cyalumeMaskLease.Dispose();
            mobRenderers = null; mask = null;
        }
        sealed class ArrayLease<T> : IDisposable
        {
            readonly Func<T[]> read;
            readonly Action<T[]> write;
            T[] baseline, last;
            bool wrote, disposed;
            public bool AllocationRetained { get; private set; }
            public ArrayLease(Func<T[]> read, Action<T[]> write) { this.read = read; this.write = write; }
            static T[] Copy(T[] value) => value == null ? Array.Empty<T>() : (T[])value.Clone();
            static bool Equal(T[] a, T[] b)
            {
                int na = a?.Length ?? 0, nb = b?.Length ?? 0;
                if (na != nb) return false;
                for (int i = 0; i < na; i++) if (!EqualityComparer<T>.Default.Equals(a[i], b[i])) return false;
                return true;
            }
            public void Publish(T[] value)
            {
                var current = read();
                // Rebase if a foreign owner wrote between our samples. Retain our original
                // baseline only while the last ACTUAL published state is still current.
                if (!wrote || !Equal(current, last)) baseline = Copy(current);
                write(value); last = Copy(read()); wrote = true;
                if (last.Length != value.Length) AllocationRetained = true;
                if (last.Length < value.Length)
                    throw new InvalidOperationException("An existing Unity global array allocation is shorter than the native crowd publication; Unity cannot resize it. Isolate the live before retrying.");
            }
            public void Dispose()
            {
                if (disposed) return; disposed = true;
                if (!wrote) return;
                var current = read();
                if (!Equal(current, last)) return; // Never zero/reset over a foreign publication.
                int size = current?.Length ?? 0;
                if (baseline.Length == size) { if (size > 0) write(baseline); return; }
                AllocationRetained = true;
                if (size == 0) return;
                var padded = new T[size]; Array.Copy(baseline, padded, Math.Min(size, baseline.Length));
                write(padded); // Value restoration only; allocation length cannot shrink.
            }
        }
    }
}
