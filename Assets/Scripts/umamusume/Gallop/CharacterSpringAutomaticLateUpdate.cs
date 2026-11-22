using UnityEngine;

namespace Gallop
{
    // Runs after Animator/formation sampling, without forcing Animator.Update or Animation.Sample.
    [DefaultExecutionOrder(10001)]
    public sealed class CharacterSpringAutomaticLateUpdate : MonoBehaviour
    {
        [System.NonSerialized] public CharacterSpringAutomaticDriver Driver;
        private void LateUpdate()
        {
            if (Driver != null && Driver.isActiveAndEnabled) Driver.SolveAutomaticFrame(Time.deltaTime);
        }
    }
}
