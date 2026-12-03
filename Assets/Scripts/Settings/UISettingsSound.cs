#if !UNITY_ANDROID || UNITY_EDITOR
using SFB;
#endif
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UmaMusumeAudio;
using UnityEngine;
using UnityEngine.UI;

public class UISettingsSound : MonoBehaviour
{
    static UmaViewerBuilder Builder => UmaViewerBuilder.Instance;

    public TextMeshProUGUI TitleText;
    public TextMeshProUGUI ProgressText;
    public Slider ProgressSlider;
    public Button PlayButton;
    public Text LyricsText;

    // Last values written to the player labels; UpdateTrack runs every frame.
    string lastTitle;
    string lastLyrics;
    int lastProgressSecond = int.MinValue;
    float lastProgressLength;
    float lastProgressValue = float.NaN;

    internal void UpdateTrack(AudioSource mianSource)
    {
        // The player UI is usually hidden while a live scene plays, and every TMP assignment
        // re-parses the string and rebuilds the mesh. Skip the work when it cannot be seen.
        if (!isActiveAndEnabled) return;

        var clip = mianSource.clip;
        if (clip == null) return;

        if (TitleText != null && lastTitle != clip.name)
        {
            lastTitle = clip.name;
            TitleText.text = lastTitle;
        }

        if (ProgressSlider != null && clip.length > 0f)
        {
            // A paused track holds the same value; SetValueWithoutNotify still dirties the canvas.
            float progress = mianSource.time / clip.length;
            if (progress != lastProgressValue)
            {
                lastProgressValue = progress;
                ProgressSlider.SetValueWithoutNotify(progress);
            }
        }

        // The label only changes once per second; formatting it every frame was pure allocation.
        int second = (int)mianSource.time;
        if (ProgressText != null && (second != lastProgressSecond || clip.length != lastProgressLength))
        {
            lastProgressSecond = second;
            lastProgressLength = clip.length;
            ProgressText.text = string.Format("{0} / {1}", ToTimeFormat(mianSource.time), ToTimeFormat(clip.length));
        }

        if (LyricsText != null)
        {
            string lyrics = UmaUtility.GetCurrentLyrics(mianSource.time, UmaViewerBuilder.Instance.CurrentLyrics);
            if (lyrics != lastLyrics)
            {
                lastLyrics = lyrics;
                LyricsText.text = lyrics;
            }
        }
    }

    public void PauseAudio()
    {
        var sources = Builder.CurrentAudioSources;
        if (sources.Count > 0)
        {
            AudioSource MainSource = sources[0];
            var state = MainSource.isPlaying;
            foreach (AudioSource source in sources)
            {
                if (state)
                {
                    source.Pause();
                }
                else if (source.clip)
                {
                    source.Play();
                }
                else
                {
                    source.Stop();
                }
            }
        }
    }

    public void StopAudio()
    {
        var sources = Builder.CurrentAudioSources;
        foreach (AudioSource source in sources)
        {
            source.Stop();
        }
    }

    public void ResetPlayer()
    {
        TitleText.text = "No Audio";
        ProgressText.text = "00:00:00 / 00:00:00";
        ProgressSlider.SetValueWithoutNotify(0);
        LyricsText.text = "";
    }

    public void ExportAudio()
    {
#if !UNITY_ANDROID || UNITY_EDITOR
        var LiveSources = Builder.CurrentLiveSoundAWB;
        if (LiveSources.Count > 0)
        {
            var lists = new List<UmaWaveStream>();
            foreach (var source in LiveSources) {
                var z = Builder.LoadAudioStreams(source);
                foreach (var item in z)
                {
                    lists.Add(item);
                }
            }

            var path = StandaloneFileBrowser.SaveFilePanel("Save Music MP3 File", Config.Instance.MainPath, $"{TitleText.text}", "mp3");
            if (!string.IsNullOrEmpty(path))
            {
                StartCoroutine(AudioExporter.ExportAudio(lists, path, Builder.CurrentLiveSoundAWBIndex));
            }

        }
#else
        UmaViewerUI.Instance.ShowMessage("Not supported on this platform", UIMessageType.Warning);
#endif
    }

    public void AudioProgressChange(float val)
    {
        if (Builder.CurrentAudioSources.Count > 0)
        {
            var time = Builder.CurrentAudioSources[0].clip.length * val;
            foreach (AudioSource source in Builder.CurrentAudioSources)
            {
                if (source.clip)
                {
                    source.time = Mathf.Clamp(time, 0, source.clip.length);
                }
            }
        }
    }

    public static string ToTimeFormat(float time)
    {
        int seconds = (int)time;
        int hour = seconds / 3600;
        int minute = seconds % 3600 / 60;
        seconds = seconds % 3600 % 60;
        return string.Format("{0:D2}:{1:D2}:{2:D2}", hour, minute, seconds);
    }
}
