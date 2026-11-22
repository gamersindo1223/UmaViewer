using System;
using Gallop.Live;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SliderControl : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool is_Touched = false;
    public bool is_Outed = false;
    public Button PauseButton;
    Director owner;
    Slider progress;

    private void Awake()
    {
        progress = GetComponent<Slider>();
        PauseButton.onClick.AddListener(OnPauseButtonClick);
        RefreshAdmission();
    }

    private void OnDestroy()
    {
        if (PauseButton != null) PauseButton.onClick.RemoveListener(OnPauseButtonClick);
        owner = null;
    }

    public void Bind(Director director)
    {
        if (director == null) throw new ArgumentNullException(nameof(director));
        if (owner != null && !ReferenceEquals(owner, director))
            throw new InvalidOperationException("Playback controls already belong to another live.");
        owner = director;
        RefreshAdmission();
    }

    public void Unbind(Director director)
    {
        if (!ReferenceEquals(owner, director)) return;
        owner = null;
        RefreshAdmission();
    }

    bool CanAccept => owner != null && owner.CanAcceptPlaybackInput
        && ReferenceEquals(owner.sliderControl, this);

    public void RefreshAdmission()
    {
        if (progress == null) progress = GetComponent<Slider>();
        bool ready = CanAccept;
        if (progress != null) progress.interactable = ready;
        if (PauseButton != null) PauseButton.interactable = ready;
    }

    private void OnPauseButtonClick()
    {
        if (is_Touched) OnPointerUp(null);
        else OnPointerDown(null);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!CanAccept) return;
        if (owner.NativeRenderingRequested) owner.NativePlaybackPaused = true;
        is_Touched = true;
        PauseButton.GetComponentInChildren<Text>().text = "¡ø";
        Debug.Log("Pause");
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!CanAccept) return;
        if (owner.NativeRenderingRequested) owner.NativePlaybackPaused = false;
        is_Touched = false;
        is_Outed = true;
        PauseButton.GetComponentInChildren<Text>().text = "¡þ";
        Debug.Log("Play");
    }
}
