using Gallop.Live.Cutt;
using System;
using System.Collections.Generic;
using UnityEngine;


namespace Gallop.Live
{
    [Serializable]
    public class StageObjectUnit
    {
        public string UnitName;
        public GameObject[] ChildObjects;
        public string[] _childObjectNames;
    }

    public class StageController : MonoBehaviour
    {
        public List<GameObject> _stageObjects;
        public StageObjectUnit[] _stageObjectUnits;
        public Dictionary<string, StageObjectUnit> StageObjectUnitMap = new Dictionary<string, StageObjectUnit>();
        public Dictionary<string, GameObject> StageObjectMap = new Dictionary<string, GameObject>();
        public Dictionary<string, Transform> StageParentMap = new Dictionary<string, Transform>();

        // Authored base local-TRS of each mapped stage object, captured at InitializeStage BEFORE the
        // timeline first touches it. objectList keys with OffsetValueType==Add are OFFSETS applied on
        // top of this base (localPos = base + offset, rot composed, scale multiplied) — matching the
        // game's CalculateStageTRS. Without it, an object whose base pose is non-origin (e.g. balloon_b,
        // base (0,8.09,1.61)) has its base overwritten by the (0,0,0) offset and teleports to the floor
        // origin, vanishing.
        private readonly Dictionary<string, TransformBaseData> _objectBaseTrs = new Dictionary<string, TransformBaseData>();

        // Blink-light roots (lanterns / kantou / wash / LED / lens-flares) registered during
        // InitializeStage and driven each frame from the timeline (OnUpdateBlinkLight ->
        // UpdateBlinkLight) + Director.TickBlinkLights. Keyed by Animator.StringToHash(root.name)
        // so the timeline group name resolves to its controller.
        private readonly Dictionary<int, BlinkLightController> _blinkLightControllerDictionary = new Dictionary<int, BlinkLightController>();
        // Name tokens used to keep a light visible (and register it) when there is no timeline
        // blink data to match against — a diagnostic fallback so the rig isn't fully dark.
        private static readonly string[] BlinkLightTokens = { "lantern", "kantou", "wash", "led", "lens_flare", "lensflare", "blinklight", "blink_light", "penlight" };

        private void Awake()
        {
            InitializeStage();
            if (Director.instance)
            {
                Director.instance._stageController = this;
                Director.instance._liveTimelineControl.OnUpdateTransform += UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject += UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight += UpdateBlinkLight;
            }
        }

        private void OnDestroy()
        {
            if (Director.instance)
            {
                Director.instance._liveTimelineControl.OnUpdateTransform -= UpdateTransform;
                Director.instance._liveTimelineControl.OnUpdateObject -= UpdateObject;
                Director.instance._liveTimelineControl.OnUpdateBlinkLight -= UpdateBlinkLight;
            }
        }

        public void InitializeStage()
        {
            // Names of the timeline's blink-light groups. Stage objects matching these stay
            // visible (and get a pulse driver) instead of being blanket-hidden with the rest
            // of the "light" rig. The cutt is loaded before the stage in Director.Initialize,
            // so the timeline data is available here.
            var blinkNames = new HashSet<string>();
            var data = Director.instance ? Director.instance._liveTimelineControl?.data : null;
            if (data != null && data.worksheetList != null && data.worksheetList.Count > 0)
            {
                var sheet = data.worksheetList[0];
                if (sheet != null && sheet.blinkLightList != null)
                {
                    foreach (var g in sheet.blinkLightList)
                    {
                        if (g != null && !string.IsNullOrEmpty(g.name))
                        {
                            blinkNames.Add(g.name);
                        }
                    }
                }
            }
            bool useTokenFallback = blinkNames.Count == 0;

            var blinkRoots = new List<GameObject>();

            foreach (GameObject stage_part in _stageObjects)
            {
                var instance = Instantiate(stage_part, transform);
                var all = instance.GetComponentsInChildren<Transform>(true);

                // Pass 1: find blink-light roots and protect their whole subtree from the hide.
                var protectedSet = new HashSet<Transform>();
                foreach (var child in all)
                {
                    var cleaned = child.name.Replace("(Clone)", "");
                    if (IsBlinkRootName(cleaned, blinkNames, useTokenFallback))
                    {
                        blinkRoots.Add(child.gameObject);
                        foreach (var t in child.GetComponentsInChildren<Transform>(true))
                        {
                            protectedSet.Add(t);
                        }
                    }
                }

                // Pass 2: hide remaining "light" objects, map the rest.
                foreach (var child in all)
                {
                    var tmp_name = child.name.Replace("(Clone)", "");
                    if (child.name.Contains("light") && !protectedSet.Contains(child))
                    {
                        // Undriven light objects still block the view, so keep hiding them
                        // until per-object light parsing exists (wash/foot/neon/spot).
                        child.gameObject.SetActive(false);
                        continue;
                    }
                    if (!StageObjectMap.ContainsKey(tmp_name))
                    {
                        StageObjectMap.Add(tmp_name, child.gameObject);
                        StageParentMap.TryAdd(tmp_name, child.gameObject.transform.parent);
                        // Snapshot the authored local pose for OffsetValueType==Add objects (see field doc).
                        _objectBaseTrs[tmp_name] = new TransformBaseData
                        {
                            position = child.localPosition,
                            rotation = child.localRotation,
                            scale = child.localScale
                        };
                    }
                }
            }

            // Register the blink roots so the timeline can drive them by name hash.
            if (blinkRoots.Count > 0)
            {
                AddBlinkLightRootObjectArray(0, blinkRoots.ToArray(), "");
                Debug.Log($"[BlinkLight] registered {_blinkLightControllerDictionary.Count} blink-light controllers from {blinkRoots.Count} roots (timeline groups: {blinkNames.Count}).");
            }

            foreach (var unit in _stageObjectUnits)
            {
                if (!StageObjectUnitMap.ContainsKey(unit.UnitName))
                {
                    StageObjectUnitMap.Add(unit.UnitName, unit);
                }
            }
        }

        private static bool IsBlinkRootName(string cleanedName, HashSet<string> blinkNames, bool useTokenFallback)
        {
            if (string.IsNullOrEmpty(cleanedName))
            {
                return false;
            }
            if (blinkNames.Contains(cleanedName))
            {
                return true;
            }
            if (useTokenFallback)
            {
                var lower = cleanedName.ToLowerInvariant();
                foreach (var token in BlinkLightTokens)
                {
                    if (lower.Contains(token))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Port of StageController.AddBlinkLightRootObjectArray (decoded/Stage/StageController.cs:238):
        // build one BlinkLightController per root and store it keyed by the root's name hash.
        public void AddBlinkLightRootObjectArray(int index, GameObject[] rootObjectArray, string nameSuffixToken)
        {
            if (rootObjectArray == null)
            {
                return;
            }
            foreach (var root in rootObjectArray)
            {
                if (root == null)
                {
                    continue;
                }
                var controller = new BlinkLightController();
                controller.Initialize();
                if (!controller.Setup(index, root, BlinkLightController.SharedRandomTable))
                {
                    continue;
                }
                // The timeline dispatches OnUpdateBlinkLight by the blink GROUP name (no "(Clone)"),
                // but these roots are separately Instantiated so root.name carries "(Clone)". Strip it
                // so the registration hash matches the dispatch hash — otherwise UpdateBlinkLight never
                // finds the controller and every blink group stays black (unlit).
                int hash = Animator.StringToHash(root.name.Replace("(Clone)", "") + nameSuffixToken);
                if (!_blinkLightControllerDictionary.ContainsKey(hash))
                {
                    _blinkLightControllerDictionary.Add(hash, controller);
                }
            }
        }

        // Timeline -> stage routing: store the per-frame info on the matching controller.
        public void UpdateBlinkLight(ref BlinkLightUpdateInfo info, int nameHash)
        {
            if (_blinkLightControllerDictionary.TryGetValue(nameHash, out var controller))
            {
                controller.UpdateInfo(ref info);
            }
        }

        // Per-frame apply, called by Director after the timeline's AlterLateUpdate has pushed
        // the latest BlinkLightUpdateInfo into each controller.
        public void TickBlinkLights(float currentTime)
        {
            foreach (var controller in _blinkLightControllerDictionary.Values)
            {
                controller.Update(currentTime);
            }
        }

        public void UpdateObject(ref ObjectUpdateInfo updateInfo) {

            if (updateInfo.data == null)
            {
                return;
            }
            if (StageObjectMap.TryGetValue(updateInfo.data.name, out GameObject gameObject))
            {
                gameObject.SetActive(updateInfo.renderEnable);

                Transform attach_transform = null;
                switch (updateInfo.AttachTarget)
                {
                    case AttachType.None:
                        if(StageParentMap.TryGetValue(updateInfo.data.name, out Transform parentTransform))
                        {
                            attach_transform = parentTransform;
                        }
                        break;
                    case AttachType.Character:
                        var chara = Director.instance.CharaContainerScript[updateInfo.CharacterPosition];
                        if (chara)
                        {
                            attach_transform = chara.transform;
                        }
                        break;
                    case AttachType.Camera:
                        attach_transform = Director.instance.MainCameraTransform;
                        break;
                }
                if (gameObject.transform.parent != attach_transform)
                {
                    gameObject.transform.SetParent(attach_transform);
                }

                // OffsetValueType==Add => the key TRS is an offset on top of the authored base pose
                // (game CalculateStageTRS). Direct => absolute. balloon_b relies on Add (base (0,8.09,1.61)).
                TransformBaseData baseTrs = default;
                bool additive = updateInfo.OffsetType == OffsetType.Add
                    && _objectBaseTrs.TryGetValue(updateInfo.data.name, out baseTrs);

                if (updateInfo.data.enablePosition)
                {
                    gameObject.transform.localPosition = additive
                        ? baseTrs.position + updateInfo.updateData.position
                        : updateInfo.updateData.position;
                }
                if (updateInfo.data.enableRotate)
                {
                    gameObject.transform.localRotation = additive
                        ? baseTrs.rotation * updateInfo.updateData.rotation
                        : updateInfo.updateData.rotation;
                }
                if (updateInfo.data.enableScale)
                {
                    gameObject.transform.localScale = additive
                        ? Vector3.Scale(baseTrs.scale, updateInfo.updateData.scale)
                        : updateInfo.updateData.scale;
                }
            }
        }

        public void UpdateTransform(ref TransformUpdateInfo updateInfo)
        {
            if (updateInfo.data == null)
            {
                return;
            }
            if (StageObjectUnitMap.TryGetValue(updateInfo.data.name, out StageObjectUnit objectUnit))
            {
                foreach(var child in objectUnit.ChildObjects)
                {
                    if (StageObjectMap.TryGetValue(child.name, out GameObject gameObject))
                    {
                        if (updateInfo.data.enablePosition)
                        {
                            gameObject.transform.localPosition = updateInfo.updateData.position;
                        }
                        if (updateInfo.data.enableRotate)
                        {
                            gameObject.transform.localRotation = updateInfo.updateData.rotation;
                        }
                        if (updateInfo.data.enableScale)
                        {
                            gameObject.transform.localScale = updateInfo.updateData.scale;
                        }
                    }
                }
            }
        }
    }
}