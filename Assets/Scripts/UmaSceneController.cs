using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UmaSceneController : MonoBehaviour
{
    public static UmaSceneController instance;
    public GameObject CavansPrefab;
    public GameObject CavansInstance;

    public GameObject LoadingProgressPanel;
    public Slider LoadingProgressSlider;
    public TextMeshProUGUI LoadingProgressText;

    Coroutine transitionRoutine;
    UmaSceneTransition transition;
    bool transitionInProgress;

    private void Awake()
    {
        if (instance && instance != this)
        {
            DestroyImmediate(gameObject);
            return;
        }
        instance = this;
        if (Application.isPlaying) DontDestroyOnLoad(gameObject);
        if (LoadingProgressPanel && LoadingProgressPanel.transform is RectTransform panel && LoadingProgressText && LoadingProgressSlider)
        {
            // Keep the progress card clear of the settings sidebar in Version2.
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0);
            panel.anchoredPosition = new Vector2(0, 20);
            panel.sizeDelta = new Vector2(300, 54);
            LoadingProgressText.rectTransform.sizeDelta = new Vector2(-20, 34);
            LoadingProgressText.alignment = TextAlignmentOptions.Center;
            LoadingProgressText.lineSpacing = 0;
            LoadingProgressText.enableAutoSizing = true;
            LoadingProgressText.fontSizeMin = 10;
            LoadingProgressText.fontSizeMax = 15;
            LoadingProgressSlider.interactable = false;
        }
    }

    private void OnEnable()
    {
        if (instance != this) return;
        // Version2's progress panel is already a child of the persistent GlobalManager
        // (Version2.unity:7055 -> LoadingBG -> Canvas -> GlobalManager). Own its subscription
        // for exactly this enabled lifetime, not a static delegate surviving a destroyed Play.
        UmaAssetManager.OnLoadProgressChange -= LoadingProgressChange;
        UmaAssetManager.OnLoadProgressChange += LoadingProgressChange;
    }

    private void OnDisable()
    {
        UmaAssetManager.OnLoadProgressChange -= LoadingProgressChange;
        CancelTransition();
    }

    private void OnDestroy()
    {
        UmaAssetManager.OnLoadProgressChange -= LoadingProgressChange;
        CancelTransition();
        if (ReferenceEquals(instance, this)) instance = null;
    }

    public static void LoadScene(string name, Action OnSceneloaded = null, Action OnPrevSceneUnloaded = null)
    {
        var owner = instance;
        if (!owner || !owner.isActiveAndEnabled || !Application.isPlaying)
            throw new InvalidOperationException("An enabled scene controller in Play mode is required.");
        if (owner.transitionInProgress)
            throw new InvalidOperationException("A viewer scene transition is already in progress.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A scene name is required.", nameof(name));
        if (UmaSceneTransition.FindLoadedScene(name).isLoaded)
            throw new InvalidOperationException("Requested scene is already loaded: " + name);
        if (!owner.CavansPrefab || !owner.CavansPrefab.GetComponent<Animation>())
            throw new InvalidOperationException("The authored transition canvas/animation is missing.");
        owner.transitionInProgress = true;
        try
        {
            var routine = owner.StartCoroutine(owner.LoadLiveSceneAsync(name, OnSceneloaded, OnPrevSceneUnloaded));
            if (owner.transitionInProgress) owner.transitionRoutine = routine;
        }
        catch { owner.CancelTransition(); throw; }
    }

    IEnumerator LoadLiveSceneAsync(string sceneName, Action OnSceneloaded, Action OnPrevSceneUnloaded)
    {
        GameObject canvas = null;
        UmaSceneTransition lease = null;
        try
        {
            canvas = Instantiate(CavansPrefab, transform);
            CavansInstance = canvas;
            var animation = canvas.GetComponent<Animation>();
            if (!animation || !animation.Play("SceneTransition_s"))
                throw new InvalidOperationException("The authored SceneTransition_s animation is missing.");
            while (animation && animation.isPlaying) yield return null;

            lease = new UmaSceneTransition(SceneManager.GetActiveScene(), () =>
            {
                if (ReferenceEquals(transition, lease)) { transition = null; transitionInProgress = false; }
            });
            transition = lease;
            var load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            lease.ObserveLoad(load, sceneName);
            while (!lease.CanActivate) yield return null;
            lease.AllowActivation();
            yield return load;

            lease.ActivateIncoming(UmaSceneTransition.FindLoadedScene(sceneName));
            OnSceneloaded?.Invoke();
            yield return lease.UnloadOutgoing();
            OnPrevSceneUnloaded?.Invoke();

            if (!animation || !animation.Play("SceneTransition_e"))
                throw new InvalidOperationException("The authored SceneTransition_e animation is missing.");
            while (animation && animation.isPlaying) yield return null;
        }
        finally
        {
            try { if (canvas) Destroy(canvas); }
            finally
            {
                if (CavansInstance == canvas) CavansInstance = null;
                transitionRoutine = null;
                if (lease != null) lease.Dispose();
                else transitionInProgress = false;
            }
        }
    }

    void CancelTransition()
    {
        var routine = transitionRoutine;
        transitionRoutine = null;
        try { if (routine != null) StopCoroutine(routine); }
        finally
        {
            if (CavansInstance) { Destroy(CavansInstance); CavansInstance = null; }
            if (transition != null) transition.Dispose();
            else transitionInProgress = false;
        }
    }

    public void LoadingProgressChange(int curren, int target, string message = null)
    {
        // A domain-disabled diagnostic may restore a delegate captured before this fix. Retire
        // only this dead/non-owner target; the current owner's independent subscription delivers
        // the same event. Do not mask a missing binding on the live owner below.
        if (!this || instance != this || !isActiveAndEnabled)
        {
            UmaAssetManager.OnLoadProgressChange -= LoadingProgressChange;
            return;
        }
        if (!LoadingProgressPanel || !LoadingProgressSlider || !LoadingProgressText)
            throw new InvalidOperationException("The active scene controller has lost its owned loading-progress UI.");
        if (curren == -1)
        {
            LoadingProgressPanel.SetActive(false);
        }
        else if (target > 0)
        {
            LoadingProgressPanel.SetActive(true);
            LoadingProgressSlider.value = (float)curren / target;
            LoadingProgressText.text = string.IsNullOrEmpty(message)
                ? $"Loading...({curren}/{target})" : $"{message}({curren}/{target})";
        }
    }
}
