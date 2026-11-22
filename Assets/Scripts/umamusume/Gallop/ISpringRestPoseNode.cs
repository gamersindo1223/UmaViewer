using UnityEngine;

namespace Gallop
{
    /// <summary>
    /// Stable, history-preserving rest-pose binding shared by current CySpring and legacy
    /// DynamicBone. Facial TRS writers change these values, never rebuild/reset the solver.
    /// Bind only after skeleton merging; Transform identity, not a guessed anatomical name,
    /// determines the node. Reading/writing this interface does not advance a physics clock.
    /// </summary>
    public interface ISpringRestPoseNode
    {
        Transform Transform { get; }
        Vector3 RestLocalPosition { get; set; }
        Quaternion RestLocalRotation { get; set; }
        Vector3 RestLocalScale { get; set; }
    }
}
