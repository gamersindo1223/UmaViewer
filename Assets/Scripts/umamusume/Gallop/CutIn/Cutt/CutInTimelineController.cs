// ============================================================================
//  Gallop.CutIn.Cutt.CutInTimelineController — Phase-1 stub driver.
//  The real driver (register with the gacha cut-in scene, load worksheets,
//  alter-update every channel) is Phase 2. For now it only holds the data ref
//  and exposes the active worksheet so the data model compiles + deserializes.
// ============================================================================
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    [DisallowMultipleComponent]
    public class CutInTimelineController : MonoBehaviour
    {
        public CutInTimelineData _data;
        public bool _isDataLoaded;
        public int _cuttIndex; // Phase-2 stub.

        private void Awake()
        {
            // TODO Phase2: register with GachaCutInScene; load _data worksheets
        }

        public CutInTimelineWorkSheet GetActiveWorkSheet()
        {
            var l = _data != null ? _data.GetWorkSheetList() : null;
            return (l != null && l.Count > 0) ? l[0] : null;
        }
    }
}
