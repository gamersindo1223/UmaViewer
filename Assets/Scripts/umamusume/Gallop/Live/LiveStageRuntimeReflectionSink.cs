using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>
    /// Scene renderer boundary. Stage supplies exact admitted roots; this owner performs
    /// native reflection/water/FOV initialization, quality and initial-state admission.
    /// Binding after Stage.Attach replays existing roots in original registration order.
    /// </summary>
    public interface ILiveStageRuntimeReflectionSink
    {
        void AddRoot(GameObject instance, LiveResourceLocation exactPrefabSource);
        void RemoveRoot(GameObject instance);
        void ApplyEnvironmentMirror(ref EnvironmentMirrorUpdateInfo info);
        void ApplyEnvironmentWater(ref EnvironmentWaterReflectionUpdateInfo info);
        void ApplyEnvironmentFovShift(ref EnvironmentStageFovShiftUpdateInfo info);
    }
}
