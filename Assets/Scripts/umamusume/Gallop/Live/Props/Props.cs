using UnityEngine;

namespace Gallop.Live
{
    // Data shim for the game's Gallop.Live.Props MonoBehaviour. UmaViewer does NOT port
    // the game's Props runtime logic (that lives in LiveProp); this class exists purely so
    // Unity's AssetBundle deserialization BINDS the prop prefab's serialized
    // `Gallop.Live.Props` component instead of dropping it as a missing script. Binding is
    // by class identity — assembly `umamusume` (UmaViewer's umamusume.asmdef) + namespace +
    // class name — exactly how Gallop.Live.Cutt.LiveTimelineControl / Gallop.AssetHolder
    // already bind their serialized bundle data. The component was a missing script ONLY
    // because UmaViewer named its port `LiveProp` and never declared `Gallop.Live.Props`.
    //
    // Once bound, LiveProp reads the REAL serialized `_adjustmentDataArray` off the bundle:
    // each AdjustmentData.Transform PPtr resolves to the actual rig node (e.g. the taiko's
    // `adjust`) and the OffsetRange/TargetOffset are the authentic authored values — so no
    // AdjustmentData has to be hardcoded. Field names/types/order mirror the game
    // (dump.cs: Gallop.Live.Props + Props.AdjustmentData) so the bundle's embedded typetree
    // lines up. Keep this class BEHAVIOUR-FREE (no Awake/Update) so it never runs game logic
    // or fights LiveProp — it is only a data carrier.
    public class Props : MonoBehaviour
    {
        // Port of Gallop.Live.Props.AdjustmentData. Must be a [Serializable] reference type
        // (class, NOT struct) for Unity to deserialize the array elements. Nested inside
        // Props to match the game's type identity (Gallop.Live.Props/AdjustmentData).
        [System.Serializable]
        public class AdjustmentData
        {
            public Transform Transform;     // PPtr → the rig node SetScale moves (taiko: `adjust`)
            public Vector3 OffsetRange;
            public Vector3 TransformRate;
            public int TargetNode;          // game enum Props.TargetNode; serialized as int (unused by SetScale)
            public Vector3 TargetOffset;
        }

        // All four fields are consumed by LiveProp: adjustments, scaling, stage blink roots
        // and authored stage-object pointers. No guessed node names substitute for these PPtrs.
        [SerializeField] private AdjustmentData[] _adjustmentDataArray = null;
        [SerializeField] private bool _isInfluenceOfCharaHeight = false;
        [SerializeField] private GameObject[] _blinkLightRootObjectArray = null;
        [SerializeField] private Transform[] _stageObjectTransformArray = null;

        public AdjustmentData[] AdjustmentDataArray => _adjustmentDataArray;
        public bool IsInfluenceOfCharaHeight => _isInfluenceOfCharaHeight;
        public GameObject[] BlinkLightRootObjectArray => _blinkLightRootObjectArray;
        public Transform[] StageObjectTransformArray => _stageObjectTransformArray;
    }
}
