namespace Gallop.Live.Cutt
{
    /// <summary>
    /// Selects original authored facial objects for an actor slot. No scene ownership, animation
    /// sampling, spring stepping or interpolation arithmetic. Each sample is a fresh value so an
    /// absent channel cannot borrow another actor's keys. Tail animation time is supplied separately.
    /// </summary>
    public static class LiveTimelineFacialRouting
    {
        public static int ResolveFacialIndex(LiveTimelineData data, int actorSlot)
        {
            if (data == null || actorSlot < 0 || actorSlot >= LiveCharaSlots.Count) return -1;
            // Matching October GetFacialData 0x4DEBD20: FacialLineType at data+0x90.
            // Motion -> characterSettings.motionSequenceIndices[actor], Character -> actor.
            // 0 maps to facial1Set; native accepts nonzero motion indices 1..19 only.
            int index;
            switch (data.FacialLineType)
            {
                case LiveTimelineData.FacialTimelineType.Motion:
                    var indices = data.characterSettings?.motionSequenceIndices;
                    if (indices == null || actorSlot >= indices.Length) return -1;
                    index = indices[actorSlot];
                    break;
                case LiveTimelineData.FacialTimelineType.Character:
                    index = actorSlot;
                    break;
                default:
                    return -1;
            }
            return index >= 0 && index < LiveCharaSlots.Count ? index : -1;
        }

        public static LiveTimelineFacialData Resolve(LiveTimelineData data,
            LiveTimelineWorkSheet sheet, int actorSlot)
        {
            if (sheet == null) return null;
            int index = ResolveFacialIndex(data, actorSlot);
            if (index == 0) return sheet.facial1Set;
            return index > 0 && sheet.other4FacialArray != null && index <= sheet.other4FacialArray.Length
                ? sheet.other4FacialArray[index - 1] : null;
        }

        public static FacialDataUpdateInfo Sample(LiveTimelineFacialData facial,
            int selectionFrame, TimelinePlayerMode playMode = TimelinePlayerMode.Default)
        {
            var info = new FacialDataUpdateInfo
            {
                faceKeyIndex = -1, mouthKeyIndex = -1, eyeKeyIndex = -1,
                eyebrowKeyIndex = -1, eyeTrackKeyIndex = -1, earKeyIndex = -1,
                effectKeyIndex = -1, tailKeyIndex = -1
            };
            if (facial == null) return info;
            // SetupFacialUpdateInfo_*: Mouth 0x4DF27B0, Face 0x4DF2540, Eye 0x4DF2100,
            // Ear 0x4DF1BC0, Effect 0x4DF1D80. Disabled/play-mode-ineligible lists clear their
            // channel pointer. Common per-key flags are not a second selection filter.
            // Prev/Next are the port's existing interpolation inputs; preserve object identity.
            info.faceKeyIndex = Select(facial.faceKeys, selectionFrame, playMode,
                out info.facePrev, out info.faceCur, out info.faceNext);
            info.mouthKeyIndex = Select(facial.mouthKeys, selectionFrame, playMode,
                out info.mouthPrev, out info.mouthCur, out info.mouthNext);
            info.eyeKeyIndex = Select(facial.eyeKeys, selectionFrame, playMode,
                out info.eyePrev, out info.eyeCur, out info.eyeNext);
            info.eyebrowKeyIndex = Select(facial.eyebrowKeys, selectionFrame, playMode,
                out info.eyebrowPrev, out info.eyebrowCur, out info.eyebrowNext);
            info.earKeyIndex = Select(facial.earKeys, selectionFrame, playMode,
                out info.earPrev, out info.earCur, out info.earNext);
            info.eyeTrackKeyIndex = Select(facial.eyeTrackKeys, selectionFrame, playMode,
                out info.eyeTrackPrev, out info.eyeTrackCur, out info.eyeTrackNext);
            info.effectKeyIndex = Select(facial.effectKeys, selectionFrame, playMode,
                out _, out info.effect, out _);
            // Native AlterUpdate_FacialData+0x392 reads selected facial.tailMotionKeys, NOT
            // worksheet.tailMotionDataList. Main owns a tail evaluator per actor and attaches its
            // sample after this selection; this helper does not pretend a clip/solver is bound.
            return info;
        }

        public static void ApplyTailSample(ref FacialDataUpdateInfo info, LiveTailMotionSample sample)
        {
            // SetupFacialUpdateInfo_Tail 0x4DF2970 uses selectionFrame for the key, but
            // currentLiveTime for GetAnimationTime. Do not derive this clock from facial noise.
            info.tail = sample?.Key;
            info.tailKeyIndex = sample?.KeyIndex ?? -1;
            info.tailMotionSec = sample?.AnimationTime ?? 0f;
        }

        private static int Select<T>(LiveTimelineKeyDataListTemplate<T> keys, int frame,
            TimelinePlayerMode playMode, out T previous, out T current, out T next)
            where T : LiveTimelineKey
        {
            previous = current = next = null;
            if (!LiveTimelineAdapterUtility.CanPlay(keys, playMode)) return -1;
            int index = LiveTimelineAdapterUtility.FindIndex(keys.thisList, frame);
            if (index < 0) return -1;
            current = keys.thisList[index];
            previous = index > 0 ? keys.thisList[index - 1] : null;
            next = index + 1 < keys.thisList.Count ? keys.thisList[index + 1] : null;
            return index;
        }
    }
}
