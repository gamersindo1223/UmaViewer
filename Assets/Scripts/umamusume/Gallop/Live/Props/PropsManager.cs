using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Owner/orchestrator of all live-stage props. Port of Gallop.Live.PropsManager
    // (decoded/Props/PropsManager.cs) adapted to UmaViewer. Keeps a per-character
    // ordered list of props (propsID indexes into it) and drives them from the
    // LiveTimeline. Creation is driven by LiveTimelineData.propsSettings.propsDataGroup.
    public class PropsManager
    {
        private const string NORMAL_PROP_PREFIX = "pfb_chr_prop";
        private const string TOON_PROP_PREFIX = "pfb_toon_prop";
        private const int CHARA_SLOTS = 20;

        private List<LiveProp>[] _props;     // [charaIndex] -> ordered prop list
        private List<UmaContainerCharacter> _charas;
        private bool _isInitialized;

        public bool IsInitialized => _isInitialized;

        public void Initialize(List<UmaContainerCharacter> charas)
        {
            _charas = charas;
            _props = new List<LiveProp>[CHARA_SLOTS];
            for (int i = 0; i < CHARA_SLOTS; i++) _props[i] = new List<LiveProp>();
            _isInitialized = true;
        }

        // Create every prop for every character from the song's propsSettings.
        public void CreateAllProps(LiveTimelineData data)
        {
            if (!_isInitialized || data == null || _charas == null) return;
            var groups = data.propsSettings?.propsDataGroup;
            if (groups == null || groups.Length == 0)
            {
                if (UmaViewerBuilder.VerboseStageLog) Debug.Log("[Props] no propsDataGroup -> no props to create");
                return;
            }
            for (int charaIndex = 0; charaIndex < _charas.Count && charaIndex < CHARA_SLOTS; charaIndex++)
                CreateProps(charaIndex, groups);
        }

        private void CreateProps(int charaIndex, LiveTimelinePropsSettings.PropsDataGroup[] groups)
        {
            var chara = _charas[charaIndex];
            if (chara == null) return;

            foreach (var g in groups)
            {
                if (!CharaSatisfiesGroup(g, chara, charaIndex)) continue;

                string key = UmaViewerBuilder.ResolvePropBundleKey(g);
                if (string.IsNullOrEmpty(key) || !UmaViewerMain.Instance.AbList.TryGetValue(key, out var entry))
                {
                    if (UmaViewerBuilder.VerboseStageLog) Debug.LogWarning($"[Props] chara {charaIndex}: prop bundle not found '{key}'");
                    // Reserve the slot so the per-chara prop list stays index-aligned with the
                    // timeline's propsId. The three timeline lists correlate by propsId (the
                    // per-chara prop index), NOT by array index (TaikoPlacement.md §0/§2): a
                    // group that passed its condition but failed to load must still consume its
                    // index, or every later prop shifts down and the taiko's propsId-0 keyframes
                    // would drive the wrong prop. (Matches the prefab-null / init-failure paths
                    // below, which already Add(null).)
                    _props[charaIndex].Add(null);
                    continue;
                }

                var prefab = entry.Get<GameObject>();
                if (prefab == null) { _props[charaIndex].Add(null); continue; }

                bool isToon = key.Contains(TOON_PROP_PREFIX);
                bool isCommon = !g.isCharaProps;   // pfb_env_live_cmn_prop* (asset-path family only)
                // Attachment is decided by attachJointNames, NOT isCharaProps: a common prop
                // (the taiko) still mounts to a character node (Mic_Attach_00). Parent every
                // prop under the character; StartAttach then re-parents it to the resolved
                // joint, and the timeline propsAttachList offset positions it.
                bool hasAttach = g.attachJointNames != null && g.attachJointNames.Length > 0;
                var go = UnityEngine.Object.Instantiate(prefab, chara.transform);
                go.name = prefab.name + "_" + charaIndex;

                var prop = go.AddComponent<LiveProp>();
                if (!prop.Initialize(chara, isToon ? PropGroup.Toon : PropGroup.Normal, isToon, isCommon))
                {
                    UnityEngine.Object.Destroy(go);
                    _props[charaIndex].Add(null);
                    continue;
                }
                if (hasAttach)
                {
                    // Attach to the configured joint(s): hand bone(s) for chara props,
                    // Mic_Attach_00 for the taiko (synthesized at root if missing).
                    prop.StartAttach(g.attachJointNames);
                }
                _props[charaIndex].Add(prop);

                if (UmaViewerBuilder.VerboseStageLog)
                    Debug.Log($"[Props] chara {charaIndex} propsIndex {_props[charaIndex].Count - 1} created '{key}' toon={isToon} common={isCommon} attach={hasAttach}");
            }
        }

        // ----------------------------------------------------------------- //
        //  Condition evaluation (PropsConditionGroup)
        // ----------------------------------------------------------------- //
        private bool CharaSatisfiesGroup(LiveTimelinePropsSettings.PropsDataGroup g, UmaContainerCharacter chara, int charaIndex)
        {
            var condGroups = g.propsConditionGroup;
            if (condGroups == null || g.propsConditionGroupCount == 0) return true; // applies to all

            foreach (var cg in condGroups)
            {
                if (cg == null || cg.IsInvalid) continue;
                if (EvaluateConditionGroup(cg, chara, charaIndex)) return true; // any satisfied group
            }
            return false;
        }

        private bool EvaluateConditionGroup(LiveTimelinePropsSettings.PropsConditionGroup cg, UmaContainerCharacter chara, int charaIndex)
        {
            var conds = cg.propsConditionData;
            if (conds == null || cg.propsConditionCount == 0) return true;

            bool all = cg.satisfiesAllConditions;
            bool acc = all;
            for (int i = 0; i < conds.Length && i < cg.propsConditionCount; i++)
            {
                bool r = EvaluateCondition(conds[i], chara, charaIndex);
                acc = all ? (acc && r) : (acc || r);
            }
            return acc;
        }

        private bool EvaluateCondition(LiveTimelinePropsSettings.PropsConditionData c, UmaContainerCharacter chara, int charaIndex)
        {
            switch (c.Type)
            {
                case LiveTimelinePropsSettings.PropsConditionType.Default: return true;
                case LiveTimelinePropsSettings.PropsConditionType.CharaPosition: return charaIndex == c.Value;
                case LiveTimelinePropsSettings.PropsConditionType.CharaId: return chara.CharaEntry != null && chara.CharaEntry.Id == c.Value;
                case LiveTimelinePropsSettings.PropsConditionType.DressId: return true; // dress filtering not yet wired; create by default
                default: return true;
            }
        }

        // ----------------------------------------------------------------- //
        //  Lookup + fan-out
        // ----------------------------------------------------------------- //
        public bool TryGetProps(int charaIndex, int propsIndex, out LiveProp prop)
        {
            prop = null;
            if (!_isInitialized || charaIndex < 0 || charaIndex >= _props.Length) return false;
            var list = _props[charaIndex];
            if (list == null || propsIndex < 0 || propsIndex >= list.Count) return false;
            prop = list[propsIndex];
            return prop != null;
        }

        // Iterate every (charaIndex, propsIndex) selected by the timeline mask and run action.
        // settingFlags is a 20-bit chara-position mask (0 == all). propsId == -1 targets every prop.
        public void TargetPropsAction(int settingFlags, int propsId, Action<LiveProp, int, int> action)
        {
            if (!_isInitialized) return;
            int mask = settingFlags;
            for (int chara = 0; chara < _props.Length; chara++)
            {
                if (mask != 0 && ((mask >> chara) & 1) == 0) continue;
                var list = _props[chara];
                if (list == null) continue;
                if (propsId == -1)
                {
                    for (int i = 0; i < list.Count; i++)
                        if (list[i] != null) action(list[i], chara, i);
                }
                else if (propsId >= 0 && propsId < list.Count && list[propsId] != null)
                {
                    action(list[propsId], chara, propsId);
                }
            }
        }

        public void ApplyPropsUpdateInfo(in PropsUpdateInfo info)
        {
            var local = info;
            TargetPropsAction(info.settingFlags, info.propsID, (prop, chara, idx) =>
            {
                prop.ChangeRenderState(local.renderEnable, local.isVisibleAttachedCharaLinked,
                    local.autoSwitchLayerOnMirrorRendering, local.isCastShadow, local.materialValueSet, Time.deltaTime);
                if (local.isApplyAnimation && local.animationClip != null)
                    prop.UpdateAnimation(local.animationClip, local.animationClipName, local.startAnimationTime);
                else
                    prop.StopAnimation(local.animationHeadFrame, local.isApplyReserveWarming);
            });
        }

        public void ApplyAttach(in PropsAttachUpdateInfo info)
        {
            var local = info;
            TargetPropsAction(info.settingFlags, info.propsId, (prop, chara, idx) =>
            {
                prop.ChangeAttach(local.attachJointName, local.copyPositionJointName,
                    local.offsetPosition, local.offsetRotation, local.offsetScale, local.isLinkAttachBone);
            });
        }

        public void AlterLateUpdate()
        {
            if (!_isInitialized) return;
            foreach (var list in _props)
            {
                if (list == null) continue;
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null) list[i].AlterLateUpdate();
            }
        }
    }
}
