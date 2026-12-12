using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    /// <summary>
    /// A character-board polygon: the flat card-shaped board a cut-in can slide in on. Native
    /// TDI31289 (RVAs 0x512A590..0x512AF30). It instantiates the authored prefab once, places it
    /// from the key's transform, optionally billboards it toward the cut-in camera, and owns the
    /// ground shadow (CharacterBoardPolygonShadowController).
    /// </summary>
    public sealed class CutInTimelineCharacterBoardPolygon : IDisposable
    {
        readonly TimelineKeyCharacterBoardPolygonDataList _data;
        readonly Transform _parent;
        Renderer[] _rendererArray = Array.Empty<Renderer>();
        bool _isVisible = true;
        bool _disposed;

        public CutInTimelineCharacterBoardPolygon(TimelineKeyCharacterBoardPolygonDataList data, Transform parent = null, Camera billboardCamera = null)
        {
            _data = data ?? throw new ArgumentNullException(nameof(data));
            _parent = parent;
            BillboardCamera = billboardCamera;
            ShadowController = new CharacterBoardPolygonShadowController();
        }

        public Transform RootTransform { get; private set; }
        public GameObject RootObject { get; private set; }
        public Camera BillboardCamera { get; set; }
        public CharacterBoardPolygonShadowController ShadowController { get; }
        public IReadOnlyList<Renderer> RendererArray => _rendererArray;
        public bool IsVisible => _isVisible;

        // CreateCharacterPolygon 0x512AAF0: instantiate the authored prefab, collect renderers,
        // and build the shadow under the new board.
        public void CreateCharacterPolygon(int currentFrame)
        {
            if (RootObject != null) return;
            var prefab = _data._prefab;
            if (prefab == null) return;
            RootObject = _parent != null
                ? UnityEngine.Object.Instantiate(prefab, _parent, false)
                : UnityEngine.Object.Instantiate(prefab);
            RootObject.name = "CharacterBoardPolygon " + (_data._description ?? _data._groupId.ToString());
            RootTransform = RootObject.transform;
            _rendererArray = RootObject.GetComponentsInChildren<Renderer>(true);
            ShadowController.Initialize(RootTransform);
            SetVisibleOnInitialUpdate();
        }

        // SetVisibleOnInitialUpdate 0x512AF30 / SetVisible 0x512B000: the first authored key wins
        // before timeline evaluation, so a board whose first key is hidden does not flash.
        void SetVisibleOnInitialUpdate()
        {
            var first = CurrentKey(_data.thisList, 0);
            SetVisible(first == null || first._isVisible);
        }

        void SetVisible(bool isVisible)
        {
            _isVisible = isVisible;
            if (RootObject != null && RootObject.activeSelf != isVisible) RootObject.SetActive(isVisible);
        }

        // ReloadCheck 0x512AE90 / NeedsReload 0x512AE20: the native code may rebuild the board
        // when the prefab changes mid-timeline; the prefab is fixed per data list here, so this is
        // a no-op unless the object was destroyed.
        public void SetActive(bool active)
        {
            if (RootObject != null && RootObject.activeSelf != active) RootObject.SetActive(active);
        }

        public void ReloadCheck(int currentFrame)
        {
            if (RootObject == null && _data._prefab != null) CreateCharacterPolygon(currentFrame);
        }

        // AlterUpdate 0x512A610: sample the current key and apply transform, billboard and shadow.
        public void AlterUpdate(int currentFrame)
        {
            _lastFrame = currentFrame;
            var data = CurrentKey(_data.thisList, currentFrame);
            if (data == null) return;
            CreateCharacterPolygon(currentFrame);
            if (RootTransform != null)
            {
                RootTransform.localPosition = data._pos;
                RootTransform.localRotation = Quaternion.Euler(data._rot);
                RootTransform.localScale = data._scale;
            }
            SetVisible(data._isVisible);
            ShadowController.AlterUpdate(_data, currentFrame);
        }

        // AlterLateUpdate 0x512A590: billboarding runs after animation so the board faces the
        // camera for this frame.
        public void AlterLateUpdate()
        {
            var data = CurrentKey(_data.thisList, _lastFrame);
            if (data == null || !data._isBillboardEnabled || RootTransform == null) return;
            var camera = BillboardCamera != null ? BillboardCamera : Camera.main;
            if (camera == null) return;
            var direction = RootTransform.position - camera.transform.position;
            if (data._isBillboardForwardInverse) direction = -direction;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.000001f) return;
            RootTransform.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
        }

        int _lastFrame;

        public static TimelineKeyCharacterBoardPolygonData CurrentKey(
            System.Collections.Generic.IReadOnlyList<TimelineKeyCharacterBoardPolygonData> keys, int frame)
        {
            if (keys == null || keys.Count == 0) return null;
            TimelineKeyCharacterBoardPolygonData best = keys[0];
            for (int i = 0; i < keys.Count; i++)
            {
                var key = keys[i];
                if (key == null) continue;
                if (key._frame <= frame) best = key;
                else break;
            }
            return best;
        }

        // Cleanup 0x512A940
        public void Cleanup()
        {
            ShadowController.Dispose();
            if (RootObject != null)
            {
                if (Application.isPlaying) UnityEngine.Object.Destroy(RootObject);
                else UnityEngine.Object.DestroyImmediate(RootObject);
            }
            RootObject = null;
            RootTransform = null;
            _rendererArray = Array.Empty<Renderer>();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            Cleanup();
        }
    }
}
