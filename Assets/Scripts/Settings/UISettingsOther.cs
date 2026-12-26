#if !UNITY_ANDROID || UNITY_EDITOR
using SFB;
#endif

using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UISettingsOther : MonoBehaviour
{
    public Button UpdateDBButton;
    public TMP_Dropdown RegionDropdown;
    public TMP_Dropdown WorkModeDropdown;
    public TMP_Dropdown LanguageDropdown;
    public TMP_Dropdown LiveSubtitleDropdown;
    private IEnumerator _updateResVerCoroutine = null;
    bool liveSubtitleRowBuilt;

    void Awake()
    {
        EnsureLiveSubtitleRow();
    }

    public void ApplySettings()
    {
        WorkModeDropdown.SetValueWithoutNotify((int)Config.Instance.WorkMode);
        RegionDropdown.SetValueWithoutNotify((int)Config.Instance.Region);
        LanguageDropdown.SetValueWithoutNotify((int)Config.Instance.Language);
        EnsureLiveSubtitleRow();
        if (LiveSubtitleDropdown != null)
            LiveSubtitleDropdown.SetValueWithoutNotify((int)Config.Instance.LiveSubtitleLanguage);
        UpdateDBButton.interactable = (Config.Instance.WorkMode == WorkMode.Standalone);
    }

    /// <summary>
    /// The scene predates the subtitle option, so build its row by cloning the Language row;
    /// the section's VerticalLayoutGroup places it and pushes the rows below it down.
    /// </summary>
    void EnsureLiveSubtitleRow()
    {
        if (liveSubtitleRowBuilt || LanguageDropdown == null) return;
        liveSubtitleRowBuilt = true;

        Transform languageRow = LanguageDropdown.transform.parent;
        GameObject row = Instantiate(languageRow.gameObject, languageRow.parent);
        row.name = "LiveSubtitles";
        row.transform.SetSiblingIndex(languageRow.GetSiblingIndex() + 1);

        // The section is a fixed-height block whose layout group only places its rows, so one
        // more row would hang past the bottom edge and clip the last button; grow it by a row.
        var section = languageRow.parent as RectTransform;
        if (section != null)
            section.sizeDelta = new Vector2(section.sizeDelta.x,
                section.sizeDelta.y + Mathf.Max(((RectTransform)languageRow).rect.height, 1f));

        var label = row.transform.Find("Text (TMP)")?.GetComponent<TMP_Text>();
        if (label != null) label.text = "Live subtitles";

        LiveSubtitleDropdown = row.GetComponentInChildren<TMP_Dropdown>(true);
        if (LiveSubtitleDropdown == null) return;

        // The clone carries the Language dropdown's persistent ChangeLanguage call; replace it.
        LiveSubtitleDropdown.onValueChanged = new TMP_Dropdown.DropdownEvent();
        LiveSubtitleDropdown.ClearOptions();
        LiveSubtitleDropdown.AddOptions(new List<string> { "English", "Japanese" });
        LiveSubtitleDropdown.SetValueWithoutNotify((int)Config.Instance.LiveSubtitleLanguage);
        LiveSubtitleDropdown.onValueChanged.AddListener(ChangeLiveSubtitle);
    }

    public void ChangeLiveSubtitle(int lang)
    {
        if ((int)Config.Instance.LiveSubtitleLanguage == lang) return;

        Config.Instance.LiveSubtitleLanguage = (Language)lang;
        Config.Instance.UpdateConfig(false);
        if (Config.Instance.LiveSubtitleLanguage == Language.En)
            LiveLyricsTranslation.ResetNetworkLatch();
    }

    public void ChangeLanguage(int lang)
    {
        if ((int)Config.Instance.Language != lang)
        {
            Config.Instance.Language = (Language)lang;
            Config.Instance.UpdateConfig(true);
        }
    }

    public void ChangeRegion(int region)
    {
        if ((int)Config.Instance.Region != region)
        {
            Config.Instance.Region = (Region)region;
            Config.Instance.UpdateConfig(false);
            StartCoroutine(UmaViewerUI.Instance.ApplyGraphicsSettings());
        }
    }

    public void ChangeWorkMode(int mode)
    {
        if ((int)Config.Instance.WorkMode != mode)
        {
            Config.Instance.WorkMode = (WorkMode)mode;
            Config.Instance.UpdateConfig(true);
        }
    }

    public void UpdateGameDB()
    {
        if (_updateResVerCoroutine != null && Config.Instance.WorkMode != WorkMode.Standalone) return;
        Popup.Create($"Automatic database update is no longer supported until all issues with new files are resolved. Please run the game to obtain required files.", -1, 200,
            "Ok", null, "Ok");
    }

    public void ChangeDataPath()
    {
#if !UNITY_ANDROID || UNITY_EDITOR
        var path = StandaloneFileBrowser.OpenFolderPanel("Select Folder", Config.Instance.MainPath, false);
        if (path != null && path.Length > 0 && !string.IsNullOrEmpty(path[0]))
        {
            if (Config.Instance.WorkMode == WorkMode.Default && (!Directory.Exists(Path.Combine(path[0], "dat"))
                || !File.Exists(Path.Combine(path[0], "meta")) || !File.Exists(Path.Combine(path[0], "master", "master.mdb"))))
            {
                UmaViewerUI.Instance.ShowMessage("Choose the game data folder containing dat, meta and master/master.mdb. Your previous path was kept.", UIMessageType.Warning);
                return;
            }
            if (path[0] != Config.Instance.MainPath)
            {
                Config.Instance.MainPath = path[0];
                Config.Instance.UpdateConfig(true);
            }
        }
#else
        UmaViewerUI.Instance.ShowMessage("Not supported on this platform", UIMessageType.Warning);
#endif
    }

    public void OpenConfig()
    {
#if !UNITY_ANDROID || UNITY_EDITOR
        if (!File.Exists(Config.configPath)) return;
        try
        {
            var open = new ProcessStartInfo(Config.configPath) { UseShellExecute = true };
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            try { Process.Start(open); }
            catch (System.ComponentModel.Win32Exception error) when (error.NativeErrorCode == 1155 || error.NativeErrorCode == 31)
            {
                Process.Start(new ProcessStartInfo(Path.Combine(System.Environment.SystemDirectory, "notepad.exe"),
                    "\"" + Path.GetFullPath(Config.configPath) + "\"") { UseShellExecute = false });
            }
#else
            Process.Start(open);
#endif
        }
        catch (System.ComponentModel.Win32Exception)
        {
            UmaViewerUI.Instance.ShowMessage("Cannot open Config.json. Open it in a text editor or use Change DataPath.", UIMessageType.Warning);
        }
#else
        UmaViewerUI.Instance.ShowMessage("Not supported on this platform", UIMessageType.Warning);
#endif
    }

    public void UnloadAllBundle() => UmaAssetManager.UnloadAllBundle(true);
}
