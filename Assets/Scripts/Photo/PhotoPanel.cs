using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Runtime Photo tab. Subject, pose, face, camera and output controls all drive the viewer's
/// existing character, animation, facial and orbit-camera systems; the capture path is the
/// viewer's screenshot renderer, so the photo matches what the viewport shows.
/// </summary>
public sealed class PhotoPanel : MonoBehaviour
{
    const int SectionSubject = 0;
    const int SectionPose = 1;
    const int SectionFace = 2;
    const int SectionCamera = 3;
    const int SectionOutput = 4;

    UmaViewerUI ui;
    PhotoSession session;
    Font font;
    bool initialized;
    int section = -1;
    int loadToken;

    readonly GameObject[] sectionRoots = new GameObject[5];
    readonly Button[] sectionButtons = new Button[5];
    readonly List<GameObject> costumeRows = new List<GameObject>();
    readonly List<GameObject> poseRows = new List<GameObject>();
    readonly List<GameObject> faceRows = new List<GameObject>();

    InputField customWidth, customHeight;
    RectTransform costumeContent, poseContent, faceContent;
    Text status, subjectStatus, costumeStatus, poseStatus, faceStatus, sizeLabel, lastPath;
    Text transparentLabel;
    Button transparentButton;
    PhotoSizePreset sizePreset;
    bool transparent = true;
    PhotoBackgroundKind background = PhotoBackgroundKind.Scene;
    Color backgroundColor = new Color(0.13f, 0.14f, 0.17f, 1f);
    CharaEntry character;
    string costumeId;

    public static PhotoPanel Attach(UmaViewerUI owner)
    {
        if (!owner) return null;
        if (owner.Photo)
        {
            owner.Photo.Initialize(owner);
            return owner.Photo;
        }

        Transform canvas = owner.canvasScaler ? owner.canvasScaler.transform : owner.transform;
        Transform panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        Transform tabs = Find(canvas, "UI/TopBar/Scroll View/Viewport/Content");
        if (!panels || !tabs)
        {
            Debug.LogError("[Photo] Missing Canvas/UI/Panels or the top-bar tab content.");
            return null;
        }

        Transform existing = panels.Find("Photo");
        if (existing)
        {
            var adopted = existing.GetComponent<PhotoPanel>() ?? existing.gameObject.AddComponent<PhotoPanel>();
            adopted.Initialize(owner);
            owner.Photo = adopted;
            if (!owner.TogglablePanels.Contains(existing.gameObject)) owner.TogglablePanels.Add(existing.gameObject);
            return adopted;
        }

        var root = new GameObject("Photo", typeof(RectTransform), typeof(Image));
        root.transform.SetParent(panels, false);
        Stretch((RectTransform)root.transform);
        var backdrop = root.GetComponent<Image>();
        backdrop.color = new Color(0f, 0f, 0f, 0f);
        backdrop.raycastTarget = false;
        var panel = root.AddComponent<PhotoPanel>();
        panel.Initialize(owner);
        owner.Photo = panel;
        owner.TogglablePanels.Add(root);
        root.SetActive(false);
        JukeboxPanel.InjectTab(owner, tabs, root, "Photo", "Pose");
        return panel;
    }

    public void Initialize(UmaViewerUI owner)
    {
        if (initialized) return;
        ui = owner;
        var prefab = ui.UmaContainerLivePrefab ? ui.UmaContainerLivePrefab.GetComponent<UmaUIContainer>() : null;
        if (prefab && prefab.Text) font = prefab.Text.font;
        if (!font) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!font) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        session = new PhotoSession(Camera.main, ui.CameraSettings);
        Build();
        initialized = true;
    }

    void OnEnable()
    {
        if (!initialized && ui) Initialize(ui);
        if (!initialized) return;
        if (session == null || !session.Camera)
            session = new PhotoSession(Camera.main, ui.CameraSettings);
        session.Begin();
        if (character == null)
        {
            var current = UmaViewerBuilder.Instance ? UmaViewerBuilder.Instance.CurrentUMAContainer : null;
            if (current && current.CharaEntry != null)
            {
                character = current.CharaEntry;
                costumeId = current.VarCostumeIdLong;
            }
        }
        SetSection(section < 0 ? SectionSubject : section);
        ApplyBackground();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        loadToken++;
        session?.Restore();
    }

    void OnDestroy()
    {
        session?.Restore();
    }

    void Build()
    {
        var left = Rect("Photo", transform);
        left.anchorMin = new Vector2(0, 0);
        left.anchorMax = new Vector2(0, 1);
        left.pivot = new Vector2(0, 0.5f);
        left.offsetMin = new Vector2(18, 18);
        left.offsetMax = new Vector2(438, -64);
        var panel = left.gameObject.AddComponent<Image>();
        GachaViewerTheme.Panel(panel);

        // The panel covers the whole canvas, so a header here would sit on top of the top bar
        // and eat its clicks; the status line belongs inside the column instead.
        status = Label("Status", left, "Compose a shot, then save a PNG.", 12, TextAnchor.MiddleLeft);
        status.rectTransform.anchorMin = new Vector2(0, 0);
        status.rectTransform.anchorMax = new Vector2(1, 0);
        status.rectTransform.pivot = new Vector2(0.5f, 0);
        status.rectTransform.offsetMin = new Vector2(10, 8);
        status.rectTransform.offsetMax = new Vector2(-10, 28);

        var modes = Rect("Sections", left);
        modes.anchorMin = new Vector2(0, 1);
        modes.anchorMax = new Vector2(1, 1);
        modes.pivot = new Vector2(0.5f, 1);
        modes.sizeDelta = new Vector2(0, 44);
        modes.anchoredPosition = Vector2.zero;
        string[] names = { "Subject", "Pose", "Face", "Camera", "Output" };
        for (int i = 0; i < names.Length; i++)
        {
            int index = i;
            var button = MakeButton("Section " + names[i], modes, names[i], () => SetSection(index));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(76, 24);
            rect.anchoredPosition = new Vector2(i * 79, -10);
            sectionButtons[i] = button;
        }

        var content = Rect("Content", left);
        Stretch(content, 10, 52, 10, 36);

        BuildSubject(content);
        BuildPose(content);
        BuildFace(content);
        BuildCamera(content);
        BuildOutput(content);
    }

    void BuildSubject(Transform parent)
    {
        var root = Rect("Subject", parent);
        Stretch(root);
        sectionRoots[SectionSubject] = root.gameObject;

        // The Characters tab owns character selection; duplicating its catalog here only made a
        // second, slower copy of the same list. Photo shows the subject that is already loaded.
        subjectStatus = Label("SubjectStatus", root, "No character in the scene", 15, TextAnchor.UpperLeft);
        Top(subjectStatus.rectTransform, 0, 22);

        var change = MakeButton("ChangeSubject", root, "Change character", OpenCharacters);
        var changeRect = (RectTransform)change.transform;
        changeRect.anchorMin = new Vector2(0, 1);
        changeRect.anchorMax = new Vector2(0, 1);
        changeRect.pivot = new Vector2(0, 1);
        changeRect.sizeDelta = new Vector2(170, 30);
        changeRect.anchoredPosition = new Vector2(0, -28);

        var hint = Label("SubjectHint", root,
            "Photo uses the character loaded in the scene. Pick one in the Characters tab.", 13, TextAnchor.UpperLeft);
        hint.rectTransform.anchorMin = new Vector2(0, 1);
        hint.rectTransform.anchorMax = new Vector2(1, 1);
        hint.rectTransform.pivot = new Vector2(0.5f, 1);
        hint.rectTransform.offsetMin = new Vector2(0, -102);
        hint.rectTransform.offsetMax = new Vector2(0, -64);
        hint.color = new Color(1, 1, 1, 0.72f);

        costumeStatus = Label("Outfits", root, "Outfits", 13, TextAnchor.MiddleLeft);
        Top(costumeStatus.rectTransform, 108, 18);

        var costumeViewport = Rect("CostumeList", root);
        costumeViewport.anchorMin = Vector2.zero;
        costumeViewport.anchorMax = Vector2.one;
        costumeViewport.offsetMin = Vector2.zero;
        costumeViewport.offsetMax = new Vector2(0, -132);
        costumeContent = SetupScroll(costumeViewport);
    }

    void BuildPose(Transform parent)
    {
        var root = Rect("Pose", parent);
        Stretch(root);
        sectionRoots[SectionPose] = root.gameObject;

        poseStatus = Label("PoseStatus", root, "Poses", 13, TextAnchor.MiddleLeft);
        Top(poseStatus.rectTransform, 0, 20);
        var reset = MakeButton("ResetPose", root, "Neutral pose", ResetPose);
        var resetRect = (RectTransform)reset.transform;
        resetRect.anchorMin = new Vector2(1, 1);
        resetRect.anchorMax = new Vector2(1, 1);
        resetRect.pivot = new Vector2(1, 1);
        resetRect.sizeDelta = new Vector2(110, 24);
        resetRect.anchoredPosition = new Vector2(0, 0);

        var viewport = Rect("PoseList", root);
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = Vector2.zero;
        viewport.offsetMax = new Vector2(0, -30);
        poseContent = SetupScroll(viewport);
    }

    void BuildFace(Transform parent)
    {
        var root = Rect("Face", parent);
        Stretch(root);
        sectionRoots[SectionFace] = root.gameObject;

        faceStatus = Label("FaceStatus", root, "Face presets", 13, TextAnchor.MiddleLeft);
        Top(faceStatus.rectTransform, 0, 20);
        var neutral = MakeButton("NeutralFace", root, "Neutral", ResetFace);
        var neutralRect = (RectTransform)neutral.transform;
        neutralRect.anchorMin = new Vector2(1, 1);
        neutralRect.anchorMax = new Vector2(1, 1);
        neutralRect.pivot = new Vector2(1, 1);
        neutralRect.sizeDelta = new Vector2(90, 24);
        neutralRect.anchoredPosition = Vector2.zero;

        var viewport = Rect("FaceList", root);
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = Vector2.zero;
        viewport.offsetMax = new Vector2(0, -30);
        faceContent = SetupScroll(viewport);
    }

    void BuildCamera(Transform parent)
    {
        var root = Rect("Camera", parent);
        Stretch(root);
        sectionRoots[SectionCamera] = root.gameObject;

        var heading = Label("CameraHeading", root, "Camera presets", 13, TextAnchor.MiddleLeft);
        Top(heading.rectTransform, 0, 20);
        for (int i = 0; i < PhotoCatalog.CameraPresets.Length; i++)
        {
            var preset = PhotoCatalog.CameraPresets[i];
            var button = MakeButton("Preset " + preset.Label, root, preset.Label, () => ApplyPreset(preset));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(180, 30);
            rect.anchoredPosition = new Vector2((i % 2) * 188, -28 - (i / 2) * 36);
        }

        var help = Label("CameraHelp", root,
            "The camera is live in the viewport. Drag to orbit and scroll to zoom; presets also set the camera sliders.",
            12, TextAnchor.UpperLeft);
        help.rectTransform.anchorMin = new Vector2(0, 0);
        help.rectTransform.anchorMax = new Vector2(1, 0);
        help.rectTransform.pivot = new Vector2(0.5f, 0);
        help.rectTransform.offsetMin = new Vector2(0, 0);
        help.rectTransform.offsetMax = new Vector2(0, 82);
        help.color = new Color(1, 1, 1, 0.72f);
    }

    void BuildOutput(Transform parent)
    {
        var root = Rect("Output", parent);
        Stretch(root);
        sectionRoots[SectionOutput] = root.gameObject;

        var heading = Label("SizeHeading", root, "Resolution", 13, TextAnchor.MiddleLeft);
        Top(heading.rectTransform, 0, 20);
        for (int i = 0; i < PhotoCatalog.SizePresets.Length; i++)
        {
            var preset = PhotoCatalog.SizePresets[i];
            var button = MakeButton("Size " + preset.Label, root, preset.Label, () => SelectSize(preset));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(118, 26);
            rect.anchoredPosition = new Vector2(i * 124, -26);
        }

        sizeLabel = Label("SizeValue", root, "", 12, TextAnchor.MiddleLeft);
        Top(sizeLabel.rectTransform, 58, 18);
        var customLabel = Label("CustomLabel", root, "Custom width / height", 12, TextAnchor.MiddleLeft);
        Top(customLabel.rectTransform, 82, 18);

        customWidth = MakeInput("Width", root, 90);
        var widthRect = (RectTransform)customWidth.transform;
        widthRect.anchorMin = new Vector2(0, 1);
        widthRect.anchorMax = new Vector2(0, 1);
        widthRect.pivot = new Vector2(0, 1);
        widthRect.sizeDelta = new Vector2(84, 26);
        widthRect.anchoredPosition = new Vector2(0, -102);

        customHeight = MakeInput("Height", root, 90);
        var heightRect = (RectTransform)customHeight.transform;
        heightRect.anchorMin = new Vector2(0, 1);
        heightRect.anchorMax = new Vector2(0, 1);
        heightRect.pivot = new Vector2(0, 1);
        heightRect.sizeDelta = new Vector2(84, 26);
        heightRect.anchoredPosition = new Vector2(92, -102);

        var use = MakeButton("UseCustom", root, "Use", UseCustomSize);
        var useRect = (RectTransform)use.transform;
        useRect.anchorMin = new Vector2(0, 1);
        useRect.anchorMax = new Vector2(0, 1);
        useRect.pivot = new Vector2(0, 1);
        useRect.sizeDelta = new Vector2(54, 26);
        useRect.anchoredPosition = new Vector2(184, -102);

        transparentButton = MakeButton("Transparent", root, "Transparent background", ToggleTransparent);
        var transparentRect = (RectTransform)transparentButton.transform;
        transparentRect.anchorMin = new Vector2(0, 1);
        transparentRect.anchorMax = new Vector2(1, 1);
        transparentRect.pivot = new Vector2(0.5f, 1);
        transparentRect.sizeDelta = new Vector2(0, 28);
        transparentRect.anchoredPosition = new Vector2(0, -138);
        transparentLabel = transparentButton.GetComponentInChildren<Text>(true);

        var backgroundLabel = Label("BackgroundLabel", root, "Background", 12, TextAnchor.MiddleLeft);
        Top(backgroundLabel.rectTransform, 174, 18);
        string[] backgrounds = { "Scene", "Solid color", "Transparent" };
        for (int i = 0; i < backgrounds.Length; i++)
        {
            var kind = (PhotoBackgroundKind)i;
            var button = MakeButton("Background " + backgrounds[i], root, backgrounds[i], () => SelectBackground(kind));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(118, 26);
            rect.anchoredPosition = new Vector2(i * 124, -196);
        }

        Color[] swatches =
        {
            new Color(0.13f, 0.14f, 0.17f, 1f),
            new Color(0.9f, 0.9f, 0.9f, 1f),
            new Color(0.12f, 0.25f, 0.42f, 1f),
            new Color(0.14f, 0.32f, 0.22f, 1f)
        };
        for (int i = 0; i < swatches.Length; i++)
        {
            var color = swatches[i];
            var button = MakeButton("Color " + i, root, "", () => SelectColor(color));
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.sizeDelta = new Vector2(46, 26);
            rect.anchoredPosition = new Vector2(i * 52, -228);
            var image = button.GetComponent<Image>();
            if (image) image.color = color;
        }

        var save = MakeButton("Save", root, "Save PNG", Save);
        var saveRect = (RectTransform)save.transform;
        saveRect.anchorMin = new Vector2(0, 1);
        saveRect.anchorMax = new Vector2(1, 1);
        saveRect.pivot = new Vector2(0.5f, 1);
        saveRect.sizeDelta = new Vector2(0, 40);
        saveRect.anchoredPosition = new Vector2(0, -268);

        lastPath = Label("LastPath", root, "Saved photos go to " + PhotoCatalog.OutputFolder, 11, TextAnchor.UpperLeft);
        lastPath.rectTransform.anchorMin = new Vector2(0, 0);
        lastPath.rectTransform.anchorMax = new Vector2(1, 1);
        lastPath.rectTransform.offsetMin = new Vector2(0, 0);
        lastPath.rectTransform.offsetMax = new Vector2(0, -316);
        lastPath.color = new Color(1, 1, 1, 0.62f);
        lastPath.horizontalOverflow = HorizontalWrapMode.Wrap;
        lastPath.verticalOverflow = VerticalWrapMode.Truncate;

        SelectSize(PhotoCatalog.SizePresets[0]);
        UpdateTransparentLabel();
    }

    void SetSection(int value)
    {
        value = Mathf.Clamp(value, 0, sectionRoots.Length - 1);
        section = value;
        for (int i = 0; i < sectionRoots.Length; i++)
            if (sectionRoots[i]) sectionRoots[i].SetActive(i == value);
        for (int i = 0; i < sectionButtons.Length; i++)
        {
            if (!sectionButtons[i]) continue;
            var colors = sectionButtons[i].colors;
            colors.normalColor = i == value ? new Color(1f, 0.82f, 0.42f) : Color.white;
            sectionButtons[i].colors = colors;
        }
        if (value == SectionSubject)
        {
            RefreshSubject();
        }
        else if (value == SectionPose) RefreshPoses();
        else if (value == SectionFace) RefreshFaces();
    }

    void RefreshSubject()
    {
        var current = UmaViewerBuilder.Instance ? UmaViewerBuilder.Instance.CurrentUMAContainer : null;
        if (current && current.CharaEntry != null)
        {
            character = current.CharaEntry;
            costumeId = current.VarCostumeIdLong;
            subjectStatus.text = "Subject  ·  " + character.GetName()
                + (string.IsNullOrEmpty(costumeId) ? string.Empty : "  ·  outfit " + costumeId);
        }
        else
        {
            character = null;
            costumeId = null;
            subjectStatus.text = "No character in the scene";
        }
        RefreshCostumes();
    }

    void OpenCharacters()
    {
        var canvas = ui.canvasScaler ? ui.canvasScaler.transform : ui.transform;
        var panels = Find(canvas, "UI/Panels") ?? Find(canvas, "Panels");
        var characters = panels ? panels.Find("Characters") : null;
        if (characters) ui.ToggleUIPanel(characters.gameObject);
    }

    void RefreshCostumes()
    {
        ClearRows(costumeRows);
        if (character == null)
        {
            costumeStatus.text = "Outfits  ·  pick a character";
            return;
        }
        var main = UmaViewerMain.Instance;
        if (!main)
        {
            costumeStatus.text = "Outfits  ·  character data is not loaded";
            return;
        }
        var ids = PhotoCatalog.CostumeIds(character.Id.ToString("D4"), main.AbChara.Select(a => a.Name));
        foreach (string id in ids)
        {
            string captured = id;
            MakeRow("Outfit " + id, costumeContent, 26,
                PhotoCatalog.CostumeLabel(id, DressName(character.Id, id)), () => SelectCostume(captured));
        }
        costumeStatus.text = "Outfits  " + ids.Count + (string.IsNullOrEmpty(costumeId) ? string.Empty : "   ·   selected " + costumeId);
    }

    string DressName(int charaId, string suffix)
    {
        var main = UmaViewerMain.Instance;
        int sub;
        if (!main || !int.TryParse(suffix, out sub)) return null;
        var entry = main.Costumes.FirstOrDefault(a => a.CharaId == charaId && a.BodyTypeSub == sub);
        return entry != null ? entry.DressName : null;
    }

    void SelectCostume(string value)
    {
        costumeId = value;
        RefreshCostumes();
        StartCoroutine(LoadSubject());
    }

    IEnumerator LoadSubject()
    {
        if (character == null) yield break;
        var builder = UmaViewerBuilder.Instance;
        if (!builder)
        {
            status.text = "The viewer builder is not available.";
            yield break;
        }
        if (string.IsNullOrEmpty(costumeId))
        {
            var main = UmaViewerMain.Instance;
            costumeId = main
                ? PhotoCatalog.CostumeIds(character.Id.ToString("D4"), main.AbChara.Select(a => a.Name)).FirstOrDefault()
                : null;
        }
        if (string.IsNullOrEmpty(costumeId))
        {
            status.text = "No body outfit is available for " + character.GetName() + ".";
            yield break;
        }
        int token = ++loadToken;
        status.text = "Loading " + character.GetName() + "...";
        builder.UnloadUma();
        yield return builder.LoadUma(character, costumeId, false, string.Empty, false, true);
        if (token != loadToken) yield break;
        var container = builder.CurrentUMAContainer;
        if (container && container.CharaEntry != null)
        {
            status.text = "Subject: " + character.GetName() + (string.IsNullOrEmpty(costumeId) ? string.Empty : "  ·  outfit " + costumeId);
            RefreshFaces();
        }
        else
        {
            status.text = "Could not load " + character.GetName() + ".";
        }
    }

    void RefreshPoses()
    {
        ClearRows(poseRows);
        var main = UmaViewerMain.Instance;
        if (!main)
        {
            poseStatus.text = "Poses  ·  motion data is not loaded";
            return;
        }
        if (character == null)
        {
            poseStatus.text = "Poses  ·  pick a subject first";
            return;
        }
        string id = character.Id.ToString("D4");
        var names = PhotoCatalog.PoseAssetNames(id, main.AbMotions.Select(a => a.Name));
        foreach (string name in names)
        {
            string captured = name;
            MakeRow("Pose " + name, poseContent, 28, PhotoCatalog.PoseLabel(name), () => LoadPose(captured));
        }
        poseStatus.text = "Poses  " + names.Count + (character != null ? "   ·   " + character.GetName() : string.Empty);
    }

    void LoadPose(string assetName)
    {
        var main = UmaViewerMain.Instance;
        var entry = main ? main.AbMotions.FirstOrDefault(a => a.Name == assetName) : null;
        if (entry == null)
        {
            status.text = "Pose asset is not in the catalog.";
            return;
        }
        if (ui.TryLoadPreviewAnimation(entry))
            status.text = "Pose: " + PhotoCatalog.PoseLabel(assetName);
        else
            status.text = "Load a subject before choosing a pose.";
    }

    void ResetPose()
    {
        var container = UmaViewerBuilder.Instance ? UmaViewerBuilder.Instance.CurrentUMAContainer : null;
        if (!container)
        {
            status.text = "Load a subject before resetting the pose.";
            return;
        }
        var idle = UmaViewerMain.Instance
            ? UmaViewerMain.Instance.AbMotions.FirstOrDefault(a => a.Name.Contains("idle") && PhotoCatalog.IsPoseMotion(a.Name))
            : null;
        if (idle != null && ui.TryLoadPreviewAnimation(idle))
            status.text = "Pose reset to idle.";
        else
            status.text = "No idle pose is available.";
    }

    void RefreshFaces()
    {
        ClearRows(faceRows);
        var container = UmaViewerBuilder.Instance ? UmaViewerBuilder.Instance.CurrentUMAContainer : null;
        var target = container ? container.FaceEmotionKeyTarget : null;
        if (!target || target.FaceEmotionKey == null)
        {
            faceStatus.text = "Face presets  ·  load a subject first";
            return;
        }
        var emotions = target.FaceEmotionKey
            .Where(a => a != null && !string.Equals(a.label, "Base", StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.label, StringComparer.Ordinal)
            .ToList();
        foreach (var emotion in emotions)
        {
            var captured = emotion;
            MakeRow("Face " + emotion.label, faceContent, 26, emotion.label, () => ApplyFace(captured));
        }
        faceStatus.text = "Face presets  " + emotions.Count;
    }

    void ApplyFace(FaceTypeData emotion)
    {
        var container = UmaViewerBuilder.Instance ? UmaViewerBuilder.Instance.CurrentUMAContainer : null;
        var target = container ? container.FaceEmotionKeyTarget : null;
        if (!target || target.FaceEmotionKey == null || emotion == null)
        {
            status.text = "Load a subject before choosing a face.";
            return;
        }
        foreach (var item in target.FaceEmotionKey) item.weight = 0f;
        target.ChangeEmotionWeight(emotion, 1f);
        status.text = "Face: " + emotion.label;
    }

    void ResetFace()
    {
        var container = UmaViewerBuilder.Instance ? UmaViewerBuilder.Instance.CurrentUMAContainer : null;
        var target = container ? container.FaceEmotionKeyTarget : null;
        if (!target || target.FaceEmotionKey == null)
        {
            status.text = "Load a subject before resetting the face.";
            return;
        }
        foreach (var item in target.FaceEmotionKey) item.weight = 0f;
        if (target.FaceDrivenKeyTarget)
        {
            target.FaceDrivenKeyTarget.ClearAllWeights();
            target.FaceDrivenKeyTarget.ChangeMorph();
            if (target.FaceDrivenKeyTarget.Container) target.FaceDrivenKeyTarget.Container.isAnimatorControl = false;
        }
        status.text = "Face reset.";
    }

    void ApplyPreset(PhotoCameraPreset preset)
    {
        if (session == null || !session.Camera) session = new PhotoSession(Camera.main, ui ? ui.CameraSettings : null);
        session.ApplyPreset(preset);
        status.text = "Camera: " + preset.Label;
    }

    void SelectSize(PhotoSizePreset preset)
    {
        sizePreset = preset;
        if (customWidth) customWidth.SetTextWithoutNotify(preset.Width.ToString());
        if (customHeight) customHeight.SetTextWithoutNotify(preset.Height.ToString());
        if (sizeLabel) sizeLabel.text = "Output  " + preset.Label;
    }

    void UseCustomSize()
    {
        PhotoSize size;
        string error;
        if (!PhotoCatalog.TryParseSize(customWidth ? customWidth.text : null, customHeight ? customHeight.text : null,
            out size, out error))
        {
            status.text = error;
            return;
        }
        sizePreset = null;
        customWidth.SetTextWithoutNotify(size.Width.ToString());
        customHeight.SetTextWithoutNotify(size.Height.ToString());
        sizeLabel.text = "Output  " + size + " (custom)";
        status.text = "Custom size " + size + ".";
    }

    void ToggleTransparent()
    {
        transparent = !transparent;
        if (transparent && background == PhotoBackgroundKind.SolidColor)
            background = PhotoBackgroundKind.Transparent;
        else if (!transparent && background == PhotoBackgroundKind.Transparent)
            background = PhotoBackgroundKind.Scene;
        UpdateTransparentLabel();
        ApplyBackground();
    }

    void UpdateTransparentLabel()
    {
        if (transparentLabel) transparentLabel.text = "Transparent background: " + (transparent ? "On" : "Off");
    }

    void SelectBackground(PhotoBackgroundKind kind)
    {
        background = kind;
        if (kind == PhotoBackgroundKind.Transparent)
        {
            transparent = true;
            UpdateTransparentLabel();
        }
        else if (kind == PhotoBackgroundKind.SolidColor)
        {
            transparent = false;
            UpdateTransparentLabel();
        }
        ApplyBackground();
    }

    void SelectColor(Color color)
    {
        backgroundColor = color;
        background = PhotoBackgroundKind.SolidColor;
        transparent = false;
        UpdateTransparentLabel();
        ApplyBackground();
    }

    void ApplyBackground()
    {
        if (session == null) return;
        session.SetBackground(background, backgroundColor);
    }

    PhotoSize CurrentSize(out string error)
    {
        if (sizePreset != null)
        {
            error = null;
            return sizePreset.Size;
        }
        PhotoSize size;
        if (!PhotoCatalog.TryParseSize(customWidth ? customWidth.text : null, customHeight ? customHeight.text : null,
            out size, out error))
            return new PhotoSize(0, 0);
        return size;
    }

    void Save()
    {
        PhotoSize size = CurrentSize(out string error);
        if (error != null)
        {
            status.text = error;
            return;
        }
        if (session == null || !session.Camera)
        {
            status.text = "No active camera to capture.";
            return;
        }
        session.Begin();
        ApplyBackground();
        bool alpha = PhotoCatalog.CaptureAlpha(transparent, background);
        Texture2D texture = session.Capture(size, alpha);
        if (!texture)
        {
            status.text = "The camera did not return a frame.";
            return;
        }
        try
        {
            Directory.CreateDirectory(PhotoCatalog.OutputFolder);
            string path = UniquePath(PhotoCatalog.OutputFolder, PhotoCatalog.FileName(DateTime.Now, size));
            File.WriteAllBytes(path, texture.EncodeToPNG());
            lastPath.text = "Saved " + size + " PNG\n" + path;
            status.text = "Saved " + size + " PNG";
        }
        catch (Exception exception)
        {
            status.text = "Could not save: " + exception.Message;
            Debug.LogError("[Photo] " + exception);
        }
        finally
        {
            Destroy(texture);
        }
    }

    static string UniquePath(string folder, string fileName)
    {
        string path = Path.Combine(folder, fileName);
        if (!File.Exists(path)) return path;
        string stem = Path.GetFileNameWithoutExtension(fileName);
        string extension = Path.GetExtension(fileName);
        for (int i = 2; i < 1000; i++)
        {
            path = Path.Combine(folder, stem + "_" + i + extension);
            if (!File.Exists(path)) return path;
        }
        return Path.Combine(folder, stem + "_" + Guid.NewGuid().ToString("N") + extension);
    }

    void MakeRow(string name, Transform parent, float height, string text, UnityAction clicked)
    {
        if (!parent) return;
        var rect = Rect(name, parent);
        rect.sizeDelta = new Vector2(0, height);
        var element = rect.gameObject.AddComponent<LayoutElement>();
        element.preferredHeight = height;
        element.minHeight = height;
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color(1, 1, 1, 0.055f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.9f, 0.62f, 1f);
        colors.pressedColor = new Color(0.85f, 0.75f, 0.5f, 1f);
        button.colors = colors;
        var label = Label("Label", rect, text, 13, TextAnchor.MiddleLeft);
        Stretch(label.rectTransform, 8, 0, 8, 0);
        label.color = Color.white;
        button.onClick.AddListener(clicked);
    }

    void ClearRows(List<GameObject> rows)
    {
        for (int i = 0; i < rows.Count; i++)
            if (rows[i]) Destroy(rows[i]);
        rows.Clear();
    }

    RectTransform SetupScroll(RectTransform viewport)
    {
        var image = viewport.gameObject.AddComponent<Image>();
        image.color = new Color(0, 0, 0, 0.24f);
        viewport.gameObject.AddComponent<RectMask2D>();
        var content = Rect("Content", viewport);
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        var layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 3;
        layout.padding = new RectOffset(4, 4, 4, 4);
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var scroll = viewport.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.scrollSensitivity = 24f;
        return content;
    }

    InputField MakeInput(string name, Transform parent, int characterLimit)
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        GachaViewerTheme.Apply(image, GachaViewerTheme.TrackSprite, 1, Color.white);
        var input = rect.gameObject.AddComponent<InputField>();
        input.targetGraphic = image;
        input.contentType = InputField.ContentType.IntegerNumber;
        input.characterLimit = characterLimit;
        var text = Label("Text", rect, "", 13, TextAnchor.MiddleLeft);
        Stretch(text.rectTransform, 8, 2, 8, 2);
        input.textComponent = text;
        var placeholder = Label("Placeholder", rect, "0", 13, TextAnchor.MiddleLeft);
        Stretch(placeholder.rectTransform, 8, 2, 8, 2);
        placeholder.color = new Color(1, 1, 1, 0.4f);
        input.placeholder = placeholder;
        input.onValueChanged.AddListener(_ =>
        {
            if (initialized && sizePreset != null)
            {
                sizePreset = null;
                if (sizeLabel) sizeLabel.text = "Output  custom";
            }
        });
        return input;
    }

    Button MakeButton(string name, Transform parent, string value, UnityAction clicked)
    {
        var rect = Rect(name, parent);
        var image = rect.gameObject.AddComponent<Image>();
        var button = rect.gameObject.AddComponent<Button>();
        var label = Label("Label", rect, value, 14, TextAnchor.MiddleCenter);
        Stretch(label.rectTransform);
        GachaViewerTheme.Button(button, image, label);
        button.onClick.AddListener(clicked);
        return button;
    }

    static void Top(RectTransform rect, float y, float height)
    {
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(0.5f, 1);
        rect.sizeDelta = new Vector2(0, height);
        rect.anchoredPosition = new Vector2(0, -y);
    }

    static Transform Find(Transform root, string path)
    {
        var found = root.Find(path);
        if (found) return found;
        var parts = path.Split('/');
        string leaf = parts[parts.Length - 1];
        return root.GetComponentsInChildren<Transform>(true)
            .FirstOrDefault(t => t.name == leaf && t.parent && t.parent.name == parts[parts.Length - 2]);
    }

    Text Label(string name, Transform parent, string value, int size, TextAnchor anchor)
    {
        var rect = Rect(name, parent);
        var text = rect.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.text = value;
        text.color = Color.white;
        text.alignment = anchor;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Truncate;
        return text;
    }

    static RectTransform Rect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Stretch(RectTransform rect) => Stretch(rect, 0, 0, 0, 0);

    static void Stretch(RectTransform rect, float left, float top, float right, float bottom)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(left, bottom);
        rect.offsetMax = new Vector2(-right, -top);
    }
}
