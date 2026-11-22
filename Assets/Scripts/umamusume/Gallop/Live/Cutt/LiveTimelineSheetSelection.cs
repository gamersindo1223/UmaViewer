using System;
using System.Collections.Generic;
using System.Linq;

namespace Gallop.Live.Cutt
{
    // Native InitSheetTable0x49FCA80 / TrySetupSheetIndexTable0x4A03260 (WindowsApp).
    // A variation replaces a whole phase; no reordering or mutation of the authored list.
    public sealed class LiveTimelineSheetSelection
    {
        private readonly IReadOnlyList<LiveTimelineWorkSheet> sheets;
        private readonly int[] phaseIndices = new int[(int)LiveTimelineDefine.SheetIndex.Max];
        public bool IsSequential { get; }
        public bool MatchedVariation { get; }
        public int VariationId { get; }
        public int CurrentIndex { get; private set; } = -1;
        public LiveTimelineWorkSheet Current => CurrentIndex >= 0 ? sheets[CurrentIndex] : null;

        public LiveTimelineSheetSelection(IReadOnlyList<LiveTimelineWorkSheet> sheets, int variationId)
        {
            this.sheets = sheets ?? throw new ArgumentNullException(nameof(sheets));
            VariationId = variationId;
            for (int i = 0; i < phaseIndices.Length; i++) phaseIndices[i] = -1;
            for (int i = 0; i < sheets.Count; i++)
            {
                if (sheets[i] == null) continue;
                int phase = (int)sheets[i].SheetType;
                if (phase < 0 || phase >= phaseIndices.Length) throw new InvalidOperationException("Invalid native live phase.");
                phaseIndices[phase] = i;
            }
            IsSequential = phaseIndices.Count(index => index >= 0) >= 2;
            for (int i = 0; i < sheets.Count; i++)
            {
                if (sheets[i] == null || sheets[i].SheetVariationId != variationId) continue;
                phaseIndices[(int)sheets[i].SheetType] = i;
                MatchedVariation = true;
            }
            // Native SetFirstSheetToCurrentSheetNo scans phases, not raw worksheet order.
            foreach (int index in phaseIndices) if (index >= 0) { CurrentIndex = index; break; }
        }

        public LiveTimelineWorkSheet Get(LiveTimelineDefine.SheetIndex phase)
        {
            int index = (int)phase;
            if (index < 0 || index >= phaseIndices.Length) return null;
            return phaseIndices[index] >= 0 ? sheets[phaseIndices[index]] : null;
        }

        public void Select(LiveTimelineDefine.SheetIndex phase)
        {
            if (Get(phase) == null) throw new InvalidOperationException("Missing authored live phase: " + phase);
            CurrentIndex = phaseIndices[(int)phase];
        }

        public bool SelectStartup(bool skipSkit)
        {
            var phase = !skipSkit && Get(LiveTimelineDefine.SheetIndex.PreLiveSkit) != null
                ? LiveTimelineDefine.SheetIndex.PreLiveSkit : LiveTimelineDefine.SheetIndex.MainLive;
            Select(phase);
            return phase == LiveTimelineDefine.SheetIndex.PreLiveSkit;
        }

        public bool HasNext => Current != null && Get((LiveTimelineDefine.SheetIndex)((int)Current.SheetType + 1)) != null;
        public bool MoveNext()
        {
            if (!HasNext) return false;
            Select((LiveTimelineDefine.SheetIndex)((int)Current.SheetType + 1));
            return true;
        }
    }
}
