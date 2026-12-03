using UnityEngine;

/// <summary>
/// Owns the live scene state Photo mode changes. Entering the tab snapshots the orbit camera
/// transform, its clear flags/background and the camera settings sliders; leaving restores all
/// of them so browsing photos never leaves the viewer in a different view. Capture reuses the
/// existing screenshot renderer, including its transparent-background and AA handling.
/// </summary>
public sealed class PhotoSession
{
    struct CameraState
    {
        public Vector3 Position;
        public Quaternion Rotation;
        public float FieldOfView;
        public CameraClearFlags ClearFlags;
        public Color Background;
        public int CullingMask;
        public RenderTexture TargetTexture;
    }

    struct SettingsState
    {
        public int CameraMode;
        public float Fov;
        public float Distance;
        public float CameraHeight;
        public float TargetHeight;
        public float Rotation;
        public bool UseAnimationCamera;
    }

    readonly Camera camera;
    readonly UISettingsCamera settings;
    CameraState cameraState;
    SettingsState settingsState;
    bool active, hasCameraState, hasSettingsState;

    public PhotoSession(Camera camera, UISettingsCamera settings)
    {
        this.camera = camera;
        this.settings = settings;
    }

    public bool Active => active;
    public Camera Camera => camera;

    public void Begin()
    {
        if (active) return;
        active = true;

        if (camera)
        {
            cameraState = new CameraState
            {
                Position = camera.transform.position,
                Rotation = camera.transform.rotation,
                FieldOfView = camera.fieldOfView,
                ClearFlags = camera.clearFlags,
                Background = camera.backgroundColor,
                CullingMask = camera.cullingMask,
                TargetTexture = camera.targetTexture
            };
            hasCameraState = true;
        }

        if (settings)
        {
            settingsState = new SettingsState
            {
                CameraMode = settings.CameraMode,
                Fov = settings.FOV,
                Distance = settings.CameraDistance != null ? settings.CameraDistance.value : 0f,
                CameraHeight = settings.CameraHeight,
                TargetHeight = settings.TargetHeight,
                Rotation = settings.CameraRotation,
                UseAnimationCamera = settings.UseAnimationCamera != null && settings.UseAnimationCamera.isOn
            };
            hasSettingsState = true;
            if (settings.UseAnimationCamera) settings.UseAnimationCamera.isOn = false;
        }
    }

    public void Restore()
    {
        if (!active) return;
        active = false;

        if (hasCameraState && camera)
        {
            camera.transform.position = cameraState.Position;
            camera.transform.rotation = cameraState.Rotation;
            camera.fieldOfView = cameraState.FieldOfView;
            camera.clearFlags = cameraState.ClearFlags;
            camera.backgroundColor = cameraState.Background;
            camera.cullingMask = cameraState.CullingMask;
            camera.targetTexture = cameraState.TargetTexture;
        }
        hasCameraState = false;

        if (hasSettingsState && settings)
        {
            settings.CameraMode = settingsState.CameraMode;
            settings.FOV = settingsState.Fov;
            if (settings.CameraDistance) settings.CameraDistance.value = settingsState.Distance;
            settings.CameraHeight = settingsState.CameraHeight;
            settings.TargetHeight = settingsState.TargetHeight;
            settings.CameraRotation = settingsState.Rotation;
            if (settings.UseAnimationCamera) settings.UseAnimationCamera.isOn = settingsState.UseAnimationCamera;
        }
        hasSettingsState = false;
    }

    /// <summary>Places the orbit camera and mirrors the same values into the settings sliders.</summary>
    public void ApplyPreset(PhotoCameraPreset preset)
    {
        if (preset == null) return;
        Begin();

        if (settings)
        {
            settings.CameraMode = 0;
            if (settings.CameraDistance) settings.CameraDistance.value = preset.Distance;
            settings.CameraHeight = preset.Height;
            settings.TargetHeight = preset.TargetHeight;
            settings.CameraRotation = preset.Rotation;
            settings.FOV = preset.Fov;
        }

        if (!camera) return;
        float distance = Mathf.Max(0.5f, preset.Distance);
        Vector3 target = Vector3.up * preset.TargetHeight;
        Vector3 offset = Quaternion.Euler(0f, preset.Yaw, 0f) * new Vector3(0f, 0f, -distance);
        Transform transform = camera.transform;
        transform.position = new Vector3(offset.x, preset.Height, offset.z);
        transform.LookAt(target);
        transform.Rotate(0f, 0f, preset.Rotation);
        transform.position = target - transform.forward * distance;
        camera.fieldOfView = preset.Fov;
    }

    public void SetBackground(PhotoBackgroundKind kind, Color color)
    {
        if (!camera) return;
        Begin();
        switch (kind)
        {
            case PhotoBackgroundKind.Transparent:
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                break;
            case PhotoBackgroundKind.SolidColor:
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(color.r, color.g, color.b, 1f);
                break;
            default:
                if (hasCameraState)
                {
                    camera.clearFlags = cameraState.ClearFlags;
                    camera.backgroundColor = cameraState.Background;
                }
                break;
        }
    }

    public Texture2D Capture(PhotoSize size, bool transparent)
    {
        if (!camera) return null;
        Begin();
        RenderTexture previousTarget = camera.targetTexture;
        Texture2D texture = Screenshot.GrabFrame(camera, size.Width, size.Height, transparent);
        camera.targetTexture = previousTarget;
        return texture;
    }
}
