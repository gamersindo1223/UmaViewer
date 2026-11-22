using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live
{
    /// <summary>Native explicit note-off is distinct from pause/seek and immediate owner
    /// disposal. Uses decoded per-note release envelope on continuing source samples.</summary>
    public sealed class LiveNativeRosterNoteOff
    {
        readonly LiveNativeRosterCueProgram program;
        readonly double[] releasedAtMilliseconds;
        public bool IsRequested { get; private set; }
        public LiveNativeRosterNoteOff(LiveNativeRosterCueProgram program)
        {
            this.program=program??throw new ArgumentNullException(nameof(program));
            releasedAtMilliseconds=new double[program.Notes.Count];
        }
        public void Request(IReadOnlyList<double> sourceMilliseconds)
        {
            if(IsRequested)return;
            if(sourceMilliseconds==null||sourceMilliseconds.Count!=releasedAtMilliseconds.Length)throw new ArgumentException("One native source time per authored note is required.");
            for(int i=0;i<sourceMilliseconds.Count;i++)releasedAtMilliseconds[i]=sourceMilliseconds[i];
            IsRequested=true;
        }
        public float Gain(int noteIndex,double milliseconds)
        {
            if(!IsRequested)return 1;
            var release=program.Notes[noteIndex].Release;
            return release==null?0:release.ReleaseAt((float)(milliseconds-releasedAtMilliseconds[noteIndex]));
        }
        public bool Complete(IReadOnlyList<AudioSource> sources)
        {
            if(!IsRequested)return false;
            for(int i=0;i<sources.Count;i++)
            {
                var source=sources[i];
                if(!source||!source.clip)continue;
                double time=source.timeSamples*1000d/source.clip.frequency;
                if(!source.isPlaying && source.timeSamples==0 && releasedAtMilliseconds[i]>0)continue;
                if(Gain(i,time)>0)return false;
            }
            return true;
        }
    }
}
