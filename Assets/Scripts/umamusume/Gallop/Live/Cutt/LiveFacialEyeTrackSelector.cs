namespace Gallop.Live.Cutt
{
    /// <summary>
    /// Native non-center eye-track fallback. Fallback selection is a raw key/Nop decision before
    /// the chosen list's Disable/play-mode gate; it is not a search for any enabled track.
    /// </summary>
    public static class LiveFacialEyeTrackSelector
    {
        // LiveTimelineKeyFacialEyeTrackData.IsNop 0x4E03150; dump.cs line 1100157.
        public const int NativeNopAttribute = 0x10000;

        public static void Apply(ref FacialDataUpdateInfo info, LiveTimelineFacialData facial,
            LiveTimelineKeyFacialEyeTrackDataList globalKeys, int actorSlot,
            int selectedFrame, int currentFrame, TimelinePlayerMode playMode = TimelinePlayerMode.Default)
        {
            info.eyeTrackPrev = info.eyeTrackCur = info.eyeTrackNext = null;
            info.eyeTrackKeyIndex = -1;
            if (actorSlot < 0 || actorSlot >= LiveCharaSlots.Count || facial == null) return;
            var chosen = facial.eyeTrackKeys;
            int frame = selectedFrame;
            if (actorSlot != 0)
            {
                // AlterUpdate_FacialData 0x4DCC18F..0x4DCC413: a raw current key at the
                // NOISE frame is checked for IsNop. Its list attributes are not checked here.
                int index = LiveTimelineAdapterUtility.FindIndex(chosen?.thisList, selectedFrame);
                var current = index >= 0 ? chosen.thisList[index] : null;
                if (current == null || ((int)current.attribute & NativeNopAttribute) != 0)
                {
                    chosen = globalKeys;
                    frame = currentFrame; // Global fallback intentionally uses UNNOISED time.
                }
            }
            // SetupFacialUpdateInfo_EyeTrack 0x4DF1F40 gates only the finally chosen list.
            if (!LiveTimelineAdapterUtility.CanPlay(chosen, playMode)) return;
            int selected = LiveTimelineAdapterUtility.FindIndex(chosen.thisList, frame);
            if (selected < 0) return;
            info.eyeTrackKeyIndex = selected;
            info.eyeTrackCur = chosen.thisList[selected];
            info.eyeTrackPrev = selected > 0 ? chosen.thisList[selected - 1] : null;
            info.eyeTrackNext = selected + 1 < chosen.thisList.Count ? chosen.thisList[selected + 1] : null;
        }
    }
}
