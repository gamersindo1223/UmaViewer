using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.Live.Cutt
{
    public class LiveTimelineMotionSequence
    {
        private int _targetIndex; // 0x20
        private LiveTimelineKeyCharaMotionSeqDataList[] _keyArray; // 0x28
        private LiveTimelineKeyCharaMotionSeqDataList _currentKey; // 0x30
        //private LivePlayableAnimator[] _playableAnimatorArray; // 0x50
        private const float OVERRIDE_ANIMATOR_FACIAL_WAIT = 1;
        private float _prevFrameAnimationTime; // 0x60

        //Testing
        private Transform _tempTarget;
        private Animation _tempAnim;

        private AnimationClip _targetAnim = null;

        private bool _motionSetup = false;

        private int _curIndex = -1;
        private int _prevIndex = -1;

        public int charaIndex = -1;

        public void Initialize(Transform target, int targetIndex, int seqDataIndex, LiveTimelineControl timelineControl, List<AnimationClip> animclips = null)
        {
            if(animclips != null)
            {
                if (targetIndex < Director.instance.charaAnims.Count)
                {
                    _targetAnim = animclips[targetIndex];

                    _tempAnim = Director.instance.charaAnims[targetIndex];
                    _tempAnim.AddClip(_targetAnim, _targetAnim.name);
                }
                return;
            }

            _tempTarget = target;
            _targetIndex = targetIndex;

            charaIndex = targetIndex;

            _keyArray = timelineControl._keyArray;

            if (seqDataIndex < _keyArray.Length)
            {
                _currentKey = _keyArray[seqDataIndex];
            }

            if (targetIndex < Director.instance.charaAnims.Count)
            {
                _tempAnim = Director.instance.charaAnims[targetIndex];
            }

            if(_currentKey != null && _tempAnim != null)
            {
                foreach (var key in _currentKey.thisList)
                {
                   if(key.clip != null)
                   {
                        _tempAnim.AddClip(key.clip, key.clip.name);
                   }
                }
            }
            // Null-safe: _tempAnim is null when this slot's character didn't load (debug auto-load with a
            // partial/empty roster) -> don't NRE the whole timeline init; just skip the missing slot's anim.
            if (_tempAnim != null)
            {
                _tempAnim.wrapMode = WrapMode.Clamp;
                _tempAnim.enabled = false;
            }
        }

        public void AlterUpdate(float currentTime, LiveTimelineKeyTimescaleDataList timescaleKeys)
        {
            var director = Director.instance;
            if (Director.instance.liveMode == 0)
            {
                if (_targetAnim != null)
                {
                    if (director.sliderControl.is_Touched || director.IsRecordVMD)
                    {
                        _tempAnim[_targetAnim.name].time = currentTime;
                        _tempAnim.Play(_targetAnim.name);
                        _motionSetup = false;
                    }
                    else if (!_motionSetup)
                    {
                        _tempAnim[_targetAnim.name].time = currentTime;
                        _tempAnim.Play(_targetAnim.name);
                        _motionSetup = true;
                    }
                }
                return;
            }

            if (_currentKey != null && _tempAnim != null)
            {
                LiveTimelineKeyIndex curKey = LiveTimelineControl.AlterUpdate_Key(_currentKey, currentTime);

                _curIndex = curKey.index;
                LiveTimelineKeyCharaMotionData arg = curKey.key as LiveTimelineKeyCharaMotionData;
                AnimationClip anim = arg.clip;

                double start;
                if (arg.isMotionHeadFrameAll)
                {
                    start = (double)arg.motionHeadFrame / 60;
                }
                else
                {
                    start = (double)arg.motionHeadFrameSeparetes[charaIndex] / 60;
                }

                double interval = 0;
                double last_current_time = currentTime;
                if (timescaleKeys.thisList.Count > 0)
                {
                    // apply timescale keys
                    for (int i = timescaleKeys.thisList.Count - 1; i >= 0; i--)
                    {
                        var scaleKey = timescaleKeys.thisList[i];
                        if (scaleKey.FrameSecond <= currentTime)
                        {
                            if (scaleKey.FrameSecond <= arg.FrameSecond)
                            {
                                interval += (last_current_time - arg.FrameSecond) * scaleKey.Timescale * arg.playSpeed;
                                last_current_time = arg.FrameSecond;
                                break;
                            }
                            else
                            {
                                interval += (last_current_time - scaleKey.FrameSecond) * scaleKey.Timescale * arg.playSpeed;
                                last_current_time = scaleKey.FrameSecond;
                            }
                        }
                    }
                }
                // Native GetAnimationTime (0x4A47290) includes the whole motion interval;
                // GetCurrentTimescale (0x49FABD0/0x49FAC40) returns 1 before the first key.
                interval += (last_current_time - arg.FrameSecond) * arg.playSpeed;
                float currentAnimationTime = (float)(start + interval);

                if (anim)
                {
                    var state = _tempAnim[anim.name];
                    state.enabled = true;
                    state.weight = 1;
                    state.time = arg.loop ? Mathf.Repeat(currentAnimationTime, state.length) : currentAnimationTime;
                    _tempAnim.Sample();
                    state.enabled = false;
                }
                _prevIndex = _curIndex;            
            }
            _prevFrameAnimationTime = currentTime;
        }
    }
}
