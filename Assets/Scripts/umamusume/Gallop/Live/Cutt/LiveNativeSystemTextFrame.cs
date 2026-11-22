using System;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    /// <summary>
    /// Accepted system-text sample, shared by all reserved models of an actor. DirectorTime
    /// is the live clock used by StartSystemTextFacial0x4D8DE00; SelectedSetTime is the
    /// unwrapped selected-set clock, not a Start/Loop/End clip's local sampling time.
    /// The motion owner computes secondary activation (including its authored end delay).
    /// </summary>
    public readonly struct LiveNativeSystemTextFrame
    {
        public readonly object SequenceToken;
        public readonly LiveNativeSystemText Text;
        public readonly LiveNativeMotionSet Primary, Selected;
        public readonly bool IsSecond, UseOverrideFacialMotion, EyeTraceSmoothness;
        public readonly int MotionHeadFrame, MotionCharacterId;
        public readonly float DirectorTime, MotionTime, SelectedSetTime;

        public LiveNativeSystemTextFrame(object sequenceToken, LiveNativeSystemText text,
            LiveNativeMotionSet primary, LiveNativeMotionSet selected, bool isSecond,
            bool useOverrideFacialMotion, int motionHeadFrame, bool eyeTraceSmoothness,
            int motionCharacterId, float directorTime, float motionTime, float selectedSetTime)
        {
            SequenceToken = sequenceToken ?? throw new ArgumentNullException(nameof(sequenceToken));
            Text = text ?? throw new ArgumentNullException(nameof(text));
            Primary = primary ?? throw new ArgumentNullException(nameof(primary));
            Selected = selected ?? throw new ArgumentNullException(nameof(selected));
            LiveNativeMotionClock.Finite(directorTime, nameof(directorTime));
            LiveNativeMotionClock.Finite(motionTime, nameof(motionTime));
            LiveNativeMotionClock.Finite(selectedSetTime, nameof(selectedSetTime));
            IsSecond = isSecond; UseOverrideFacialMotion = useOverrideFacialMotion;
            MotionHeadFrame = motionHeadFrame; EyeTraceSmoothness = eyeTraceSmoothness;
            MotionCharacterId = motionCharacterId; DirectorTime = directorTime;
            MotionTime = motionTime; SelectedSetTime = selectedSetTime;
        }

        public float SecondaryStartTime => MotionTime - SelectedSetTime;
        public float FacialBlendDuration => IsSecond ? .2f : 0f; //0x4D8DEFC/0x5657854.
        public bool EyeDefault => Selected.EyeDefault == 1; //0x4D8E16E -> shared0x3631430.
        public bool CheekVisible => Selected.Cheek == 1; //0x4D8E201.
        // ClearDurationTime only for head<=0 AND smooth; otherwise SetDurationTimeZero.
        public bool ClearEyeTraceDuration => MotionHeadFrame <= 0 && EyeTraceSmoothness;

        public LiveNativeSystemTextFrame PrimaryAt(float motionTime)
        {
            return new LiveNativeSystemTextFrame(SequenceToken, Text, Primary, Primary, false,
                UseOverrideFacialMotion, MotionHeadFrame, EyeTraceSmoothness, MotionCharacterId,
                DirectorTime, motionTime, motionTime);
        }
    }
}
