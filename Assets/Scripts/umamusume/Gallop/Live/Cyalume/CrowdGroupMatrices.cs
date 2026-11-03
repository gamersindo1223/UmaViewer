using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live.Cyalume
{
    /// <summary>
    /// Native crowd TRS state and shader upload only. The owner controls initialization,
    /// visibility and dispatch. No renderer instantiation, color/mask writes or offsets.
    /// </summary>
    public sealed class CrowdGroupMatrices
    {
        // CyalumeDefine.MOB_GROUP_MATRIX_NUM / CYALUME_GROUP_MATRIX_NUM in metadata;
        // Windows allocations independently confirm 0xB (0x4A703E0 / 0x4A6DC20).
        public const int MobGroupMatrixCount = 11;
        public const int CyalumeGroupMatrixCount = 11;
        public const string MobShaderProperty = "_MobGroupMatrix";
        public const string CyalumeShaderProperty = "_CyalumeGroupMatrix";

        private readonly Matrix4x4[] mobMatrices = new Matrix4x4[MobGroupMatrixCount];
        private readonly Matrix4x4[] cyalumeMatrices = new Matrix4x4[CyalumeGroupMatrixCount];
        private bool mobInitialized;
        private bool cyalumeEnabled;
        private bool mobDirty;
        private bool cyalumeDirty;

        public bool IsMobInitialized => mobInitialized;
        public bool IsCyalumeEnabled => cyalumeEnabled;
        public bool IsMobDirty => mobDirty;
        public bool IsCyalumeDirty => cyalumeDirty;

        public CrowdGroupMatrices()
        {
            // CyalumeControllerBase .ctor 0x4A6DC20 initializes all eleven to identity.
            // Mob .ctor allocates zeros; Initialize (0x4A70090) supplies identities later.
            for (int i = 0; i < cyalumeMatrices.Length; i++) cyalumeMatrices[i] = Matrix4x4.identity;
        }

        public void InitializeMobGroupMatrices()
        {
            // 0x4A70090 copies MathUtil.MATRIX4X4_IDENTITY to every slot and sets both flags.
            for (int i = 0; i < mobMatrices.Length; i++) mobMatrices[i] = Matrix4x4.identity;
            mobDirty = true;
            mobInitialized = true;
        }

        public void SetCyalumeGroupMatricesEnabled(bool enabled)
        {
            // Caller supplies the material/visibility state maintained by native
            // InitializeCyalumeMaterial 0x4A6CC60 / SetVisibleCyalume 0x4A6D590.
            cyalumeEnabled = enabled;
        }

        public void ApplyMobControl(ref MobCyalumeUpdateInfo info)
        {
            // StageController 0x49C8040 -> MobShadowController.SetGroupTRS 0x4A70240.
            // Uninitialized mob ignores the update, including its index, as native does.
            if (!mobInitialized) return;
            mobMatrices[info.GroupIndex].SetTRS(info.Position, info.Rotation, info.Scale);
            mobDirty = true;
        }

        public void ApplyCyalumeControl(ref MobCyalumeUpdateInfo info)
        {
            SetGroupTRS(info.GroupIndex, ref info.Position, ref info.Rotation, ref info.Scale);
        }

        public void SetGroupTRS(int index, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
        {
            // StageController 0x49C5D10 -> CyalumeControllerBase 0x4A6D460 ->
            // Matrix4x4.SetTRS 0x5845E80. Raw index 0..10, never index-1 or an all-groups token.
            // Replace the matrix; do not premultiply object transforms or add a ground offset.
            cyalumeMatrices[index].SetTRS(position, rotation, scale);
            cyalumeDirty = true;
        }

        public Matrix4x4 GetMobMatrix(int index) { return mobMatrices[index]; }
        public Matrix4x4 GetCyalumeMatrix(int index) { return cyalumeMatrices[index]; }

        public void FlushMobGroupMatrix()
        {
            // 0x4A70010: initialized && dirty; ShaderManager property 287 -> global array.
            if (!mobInitialized || !mobDirty) return;
            mobDirty = false;
            Shader.SetGlobalMatrixArray(MobShaderProperty, mobMatrices);
        }

        public void FlushGroupMatrix()
        {
            // 0x4A6C490: dirty && _isEnabledCyalume; property 288. Retain dirty while disabled.
            if (!cyalumeDirty || !cyalumeEnabled) return;
            cyalumeDirty = false;
            Shader.SetGlobalMatrixArray(CyalumeShaderProperty, cyalumeMatrices);
        }

        public void ResetCrowdGroupMatrices()
        {
            // Port lifecycle guard, not an extra native transform: shader globals survive
            // destroyed controllers between viewer lives. The single stage owner calls this
            // at init/exit; do not reset from individual renderer destruction callbacks.
            for (int i = 0; i < mobMatrices.Length; i++) mobMatrices[i] = Matrix4x4.identity;
            for (int i = 0; i < cyalumeMatrices.Length; i++) cyalumeMatrices[i] = Matrix4x4.identity;
            Shader.SetGlobalMatrixArray(MobShaderProperty, mobMatrices);
            Shader.SetGlobalMatrixArray(CyalumeShaderProperty, cyalumeMatrices);
            mobInitialized = cyalumeEnabled = mobDirty = cyalumeDirty = false;
        }

        public void FlushCrowdGroupMatrices()
        {
            FlushMobGroupMatrix();
            FlushGroupMatrix();
        }
    }
}
