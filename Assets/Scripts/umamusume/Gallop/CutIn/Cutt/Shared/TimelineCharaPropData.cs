using UnityEngine;
using System;
using System.Collections.Generic;

namespace Gallop.CutIn.Cutt
{
    // Faithful Phase-1 port of Gallop.CutIn.Cutt.TimelineCharaPropData (dump_windows.cs TypeDefIndex: 25377).
    // Serialized field names copied VERBATIM from the CutIn dump (NOT the Live names).
    [System.Serializable]
    public class TimelineCharaPropData
    {
        // Fields (offsets from dump_windows.cs)
        public string TEXTURE_NAME_FORMAT;                                  // 0x0
        public Gallop.CutIn.Cutt.TimelineKeyCharaPropDataList _keys;        // 0x10
        public string _name;                                               // 0x18
        public Gallop.CutIn.Cutt.TimelineCharaProp _prop;                  // 0x20
        public EnvCollisionInfo[] _envCollisionInfoArray;                  // 0x28
        public UnityEngine.GameObject[] _envCollisionObjectArray;          // 0x30
        public int[] _collisionEnabledIndexArray;                         // 0x38
        public int _collisionEnabledIndexArrayIdx;                        // 0x40
        public string[] _collisionOldParentCheckStr;                      // 0x48
        public int _collisionEnebleBit;                                   // 0x50
        public int _collisionOldEnableBit;                                // 0x54
        public Gallop.CySpringCollisionComponent[] _collisionComponentPool; // 0x58
        public System.Text.StringBuilder _stringBuilderKey;               // 0x60
        public int _swapTextureKey;                                       // 0x68
        public int _externalTextureIndex;                                 // 0x6C
        public UnityEngine.Texture _cacheExternalTexture;                 // 0x70
        public string SearchId;                                           // 0x78
        public bool IsUseRefCharaPersonality;                            // 0x80
        public int TargetRefCharaPersonality;                            // 0x84
        public bool _currentIsEnableOverridePropData;                   // 0x88
        public UnityEngine.AnimationClip _currentBaseAnimationClip;       // 0x90
        public UnityEngine.AnimationClip _overrodeAnimationClip;         // 0x98
        public System.Action<Gallop.CutIn.Cutt.TimelineCharaProp> OnCreateCharaProp; // 0xA0
        public float _blendPositionTime;                                 // 0xA8
        public int _blendPositionBeginIndex;                            // 0xAC
        public PropTimeBaseBlendParameter _timeBlendPosParam;            // 0xB0
        public float _blendRotationTime;                                 // 0xE8
        public int _blendRotationBeginIndex;                            // 0xEC
        public PropTimeBaseBlendParameter _timeBlendRotParam;            // 0xF0
        public float _blendScaleTime;                                    // 0x128
        public int _blendScaleBeginIndex;                               // 0x12C
        public PropTimeBaseBlendParameter _timeBlendScaleParam;          // 0x130
        public float _blendFillColorTime;                               // 0x168
        public int _blendFillColorBeginIndex;                          // 0x16C
        public ColorTypeTimeBaseBlendParameter _timeBlendFillColorParam; // 0x170
        public float _blendEmissiveColorTime;                          // 0x1C0
        public int _blendEmissiveColorBeginIndex;                     // 0x1C4
        public ColorTypeTimeBaseBlendParameter _timeBlendEmissiveColorParam; // 0x1C8

        // Methods (Phase-1 stubs — require CutInTimelineController internals / interpolation eval)
        public Gallop.CutIn.Cutt.ITimelineKeyDataList get_Keys() { return _keys; } // RVA: 0x4841B0

        public bool IsExistKey(Gallop.CutIn.Cutt.CutInTimelineKey target)
        {
            // TODO Phase2 RVA 0x4896460
            return default;
        }

        public Gallop.CutIn.Cutt.TimelineCharaProp get_Prop() { return _prop; } // RVA: 0x484170
    }
}
