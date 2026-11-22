using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Gallop.Live
{
    /// <summary>Live commentary schedule owner. Mirrors October AlterUpdate_Voice0x4DE3BE0:
    /// current key only (not catch-up autoplay), successful-frame latch, first override,
    /// sample offset=currentTime-frame/60. Absent list does nothing; no current key stops.
    /// Runtime voice handles are independent from song part tracks and released per owner.</summary>
    public sealed class LiveNativeRosterCommentarySession : IDisposable
    {
        public interface IPlayback : IDisposable
        {
            bool IsComplete { get; }
            void Pause();
            void Resume();
        }
        public interface IReceiver
        {
            bool TryPlay(LiveNativeRosterSoundBank cue, float offsetSeconds, out IPlayback playback);
        }
        readonly LiveNativeRosterCommentaryPlan plan;
        readonly IReceiver receiver;
        readonly List<IPlayback> active = new List<IPlayback>();
        int successfulFrame=-1;
        bool disposed, paused;
        public int SuccessfulFrame => successfulFrame;
        public int ActiveVoiceCount => active.Count;
        public LiveNativeRosterCommentarySession(LiveNativeRosterCommentaryPlan plan)
            :this(plan,new UnityReceiver()) { }
        public LiveNativeRosterCommentarySession(LiveNativeRosterCommentaryPlan plan,IReceiver receiver)
        {
            this.plan=plan??throw new ArgumentNullException(nameof(plan));this.receiver=receiver??throw new ArgumentNullException(nameof(receiver));
            plan.RequireReady();
        }
        public void Evaluate(LiveNativeRosterCommentaryTrack track,int currentFrame,float currentTime)
        {
            if(disposed)throw new ObjectDisposedException(nameof(LiveNativeRosterCommentarySession));
            if(track==null)throw new ArgumentNullException(nameof(track));
            if(!plan.Tracks.Contains(track))throw new InvalidOperationException("The commentary track is not from the bound immutable schedule.");
            if(float.IsNaN(currentTime)||float.IsInfinity(currentTime))throw new ArgumentOutOfRangeException(nameof(currentTime));
            Reap();
            if(!track.HasVoiceKeys)return;
            var key=track.Current(currentFrame);
            if(key==null){StopAll();return;}
            if(paused || !plan.HasVoiceBank || key.Frame==successfulFrame)return;
            if(!plan.Cues.TryGetValue(key.CueId,out var cue))throw new InvalidDataException("Scheduled commentary CueId is not preflighted: "+key.CueId);
            float offset=currentTime-key.Frame/60f;
            if(offset<0)throw new InvalidOperationException("Voice lookup frame/time disagree; native start offset is negative.");
            if(!receiver.TryPlay(cue,offset,out var playback))
            {
                playback?.Dispose(); // Failed receiver attempts must not leak partial handles.
                return; // Native retries until success, not a consumed error.
            }
            if(playback==null)throw new InvalidOperationException("Successful voice playback must return an owned handle.");
            successfulFrame=key.Frame;active.Add(playback);
        }
        public void Pause(){if(disposed||paused)return;paused=true;foreach(var item in active)item.Pause();}
        public void Resume(){if(disposed||!paused)return;paused=false;foreach(var item in active)item.Resume();}
        public void Reset(){if(disposed)return;StopAll();}
        public void StopAll()
        {
            var releasing=active.ToArray();active.Clear();successfulFrame=-1;
            var failures=new List<Exception>();
            foreach(var playback in releasing)
                try{playback.Dispose();}catch(Exception failure){failures.Add(failure);}
            if(failures.Count!=0)throw new AggregateException("Native commentary handle cleanup failed.",failures);
        }
        void Reap()
        {
            for(int i=active.Count-1;i>=0;i--)
                if(active[i].IsComplete){var playback=active[i];active.RemoveAt(i);playback.Dispose();}
        }
        public void Dispose(){if(disposed)return;disposed=true;StopAll();}
        sealed class UnityReceiver:IReceiver
        {
            public bool TryPlay(LiveNativeRosterSoundBank cue,float offsetSeconds,out IPlayback playback)
            {
                var sound=UmaViewerAudio.ApplySound(cue,-1);
                try
                {
                    UmaViewerAudio.SetTime(sound,offsetSeconds);
                    UmaViewerAudio.Play(sound);
                    playback=new UnityPlayback(sound);return true;
                }
                catch{UmaViewerAudio.Release(sound);throw;}
            }
        }
        sealed class UnityPlayback:IPlayback
        {
            UmaViewerAudio.CuteAudioSource sound;
            bool paused;
            public UnityPlayback(UmaViewerAudio.CuteAudioSource sound){this.sound=sound;}
            public bool IsComplete=>sound==null||(!paused&&UmaViewerAudio.IsNativeComplete(sound));
            public void Pause(){if(sound==null||paused)return;paused=true;UmaViewerAudio.PauseNative(sound);}
            public void Resume(){if(sound==null||!paused)return;paused=false;UmaViewerAudio.ResumeNative(sound);}
            public void Dispose(){if(sound==null)return;UmaViewerAudio.Release(sound);sound=null;}
        }
    }
}
