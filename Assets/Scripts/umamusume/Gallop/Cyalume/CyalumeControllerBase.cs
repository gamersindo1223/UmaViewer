using Gallop.Live.Cutt;
using Gallop.Live.Cyalume;
using UnityEngine;

namespace Gallop.Cyalume
{
    [AddComponentMenu("")]
    public abstract class CyalumeControllerBase : MonoBehaviour
    {
        [Tooltip("振り付けアニメーションのコマ数"), SerializeField, Range(1, 64)]
        public int _animationFrameCount;
        // Native .ctor 0x4A6DC20: _useUVAudienceSpread = true.
        [SerializeField]
        public bool _useUVAudienceSpread = true;

        private readonly CrowdGroupMatrices crowdGroupMatrices = new CrowdGroupMatrices();

        // Explicit integration entry points: no Unity lifecycle callbacks here, since
        // CyalumeController3D owns Awake/OnDestroy and the stage owns dispatch/flush.
        // Initialize once per live and Reset on exit, from the single stage owner.
        public void InitializeCrowdGroupMatrices(bool hasMob, bool isCyalumeEnabled)
        {
            crowdGroupMatrices.ResetCrowdGroupMatrices();
            if (hasMob) crowdGroupMatrices.InitializeMobGroupMatrices();
            crowdGroupMatrices.SetCyalumeGroupMatricesEnabled(isCyalumeEnabled);
            crowdGroupMatrices.FlushCrowdGroupMatrices();
        }

        public void SetCyalumeGroupMatricesEnabled(bool isEnabled)
        {
            crowdGroupMatrices.SetCyalumeGroupMatricesEnabled(isEnabled);
        }

        public void ApplyMobControl(ref MobCyalumeUpdateInfo info)
        {
            crowdGroupMatrices.ApplyMobControl(ref info);
        }

        public void ApplyCyalumeControl(ref MobCyalumeUpdateInfo info)
        {
            crowdGroupMatrices.ApplyCyalumeControl(ref info);
        }

        public void SetGroupTRS(int index, ref Vector3 position, ref Quaternion rotation, ref Vector3 scale)
        {
            crowdGroupMatrices.SetGroupTRS(index, ref position, ref rotation, ref scale);
        }

        public void FlushGroupMatrix() { crowdGroupMatrices.FlushGroupMatrix(); }
        public void FlushMobGroupMatrix() { crowdGroupMatrices.FlushMobGroupMatrix(); }
        public void FlushCrowdGroupMatrices() { crowdGroupMatrices.FlushCrowdGroupMatrices(); }
        public void ResetCrowdGroupMatrices() { crowdGroupMatrices.ResetCrowdGroupMatrices(); }
    }
}

