using System;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop
{
    /// <summary>Current controller wind state. Owned by the rig, not by temporary clock leases.</summary>
    public sealed class NativeSpringWindState
    {
        private readonly CySpringWindParam _explicit = new CySpringWindParam();
        private readonly CySpringWindParam _movement = new CySpringWindParam();
        private readonly CySpringWindParam _additive = new CySpringWindParam();
        private Vector3 _previousPosition, _previousHip;
        private Quaternion _previousRotation = Quaternion.identity;
        private bool _hasPosture;
        public bool HasExplicitWind { get; private set; }
        public bool HasWind { get; set; } = true;
        public float WindTime { get; private set; }
        public float WindPowerRate { get; set; }
        public float AdditionalWindTimeScale { get; set; } = 1f;
        public float PowerScale { get; set; } = 1f;
        public bool DummyWindEnabled { get; set; }
        public Vector3 DummyWindDirection { get; set; }
        public float HipMoveDistance { get; private set; }
        private Vector3 _runDirection;

        public void Apply(LiveCharaWindSample sample, CharacterSpringWindPart part)
        {
            if (sample == null || sample.Command == LiveCharaWindCommand.None) return;
            if (sample.Command == LiveCharaWindCommand.EndWind) { HasExplicitWind = false; return; }
            _explicit.CopyFrom(sample.NativePayload);
            // ModelController.ApplyWindData0x5196D50 sets HasWind from PartsMask
            // BEFORE BeginWind. EndWind switches back to movement blending, not off.
            HasWind = (_explicit.PartsMask & (1 << (int)part)) != 0;
            HasExplicitWind = true;
        }

        public void EndTimeline() { HasExplicitWind = false; }
        public void ResetTimeline() { HasExplicitWind = false; WindTime = 0f; _hasPosture = false; }

        public void RebasePosture(Transform root, Transform hip)
        {
            _previousPosition = root.position;
            _previousRotation = root.rotation;
            _previousHip = hip != null ? hip.position : root.position;
            _hasPosture = true;
            _runDirection = Vector3.zero;
            HipMoveDistance = 0f;
        }

        public void Gather(Transform root, Transform hip, bool reset)
        {
            if (!_hasPosture || reset) RebasePosture(root, hip);
            // BeginSimulation0x495F07A: previousRotation * InverseTransformDirection
            // (currentPosition-previousPosition), then normalize. Magnitude is NOT wind power.
            _runDirection = (_previousRotation * root.InverseTransformDirection(root.position - _previousPosition)).normalized;
            if (DummyWindEnabled) _runDirection = DummyWindDirection.normalized;
            Vector3 hipPosition = hip != null ? hip.position : root.position;
            HipMoveDistance = Vector3.Distance(hipPosition, _previousHip);
            _previousPosition = root.position;
            _previousRotation = root.rotation;
            _previousHip = hipPosition;
        }

        public Vector3 Evaluate(CySpringDataContainer source, CySpringDataContainer main,
            CharacterSpringWindPart part, Quaternion localRotation, float phase, bool additive)
        {
            if (!HasWind) return Vector3.zero;
            main = main != null ? main : source;
            //0x496AABC selects add-data wind only when it authors an enabled axis.
            bool useAdd = additive && (source.enableVerticalWind || source.enableHorizontalWind);
            CySpringWindParam payload;
            float centerAngle = 0f;
            if (HasExplicitWind)
            {
                // BeginWind only copies the MAIN parameter. Existing add-wind payload is
                // held until EndWind resumes CaluculateWindParam (0x495F046..0x495F1CA).
                payload = useAdd ? _additive : _explicit;
                if (useAdd) centerAngle = 0f;
            }
            else
            {
                payload = useAdd ? _additive : _movement;
                var data = useAdd ? source : main;
                centerAngle = ConfigureMovement(payload, data, part, _runDirection, WindPowerRate, PowerScale);
            }
            return CharacterSpringWindInput.EvaluateNative(payload, part, localRotation, WindTime, phase,
                main.enableVerticalWind, main.enableHorizontalWind, centerAngle);
        }

        private static float ConfigureMovement(CySpringWindParam payload, CySpringDataContainer data,
            CharacterSpringWindPart part, Vector3 runDirection, float strength, float powerScale)
        {
            // CaluculateWindParam0x495F6E0 calls ResetParam0x49AD010 first (both axes
            // true, unit part scales), then replaces cycles/widths with authored slow/fast.
            payload.IsEnableVertical = true;
            payload.IsEnableHorizontal = true;
            payload.IsLocalDirection = false;
            payload.PartsMask = int.MaxValue;
            payload.Direction = -runDirection;
            payload.VerticalCycle = Mathf.Lerp(data.verticalCycleSlow, data.verticalCycleFast, strength);
            payload.HorizontalCycle = Mathf.Lerp(data.horizontalCycleSlow, data.horizontalCycleFast, strength);
            payload.VerticalAngleWidth = Mathf.Lerp(data.verticalAngleWidthSlow, data.verticalAngleWidthFast, strength);
            payload.HorizontalAngleWidth = Mathf.Lerp(data.horizontalAngleWidthSlow, data.horizontalAngleWidthFast, strength);
            for (int i = 0; i < payload.PowerScaleArray.Length; ++i) payload.PowerScaleArray[i] = i == (int)part ? powerScale : 1f;
            return Mathf.Lerp(data.centerWindAngleSlow, data.centerWindAngleFast, strength);
        }

        public void Advance(float deltaTime) { WindTime += deltaTime * AdditionalWindTimeScale; }
    }
}
