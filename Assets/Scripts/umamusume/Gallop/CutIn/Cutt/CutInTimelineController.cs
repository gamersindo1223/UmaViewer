using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gallop.CutIn.Cutt
{
    // Serialized data carrier; playback is owned by GachaReplaySession.
    public sealed class CutInTimelineController : MonoBehaviour
    {
        public CutInTimelineData _data;
        public int _requireType;
        public int _cuttIndex;
        public int TrainerGender;
        public Transform CameraPositionLocatorsRoot;
        public Transform CameraLookAtLocatorsRoot;
        public bool IsSkipSetupCoroutineWait;
        public bool IsHologramShaderWarmed;
        public bool WarmsUpScreenMappingShader;
        public Color DefaultFootShadowColor;
        public int GroupID;
        public bool IsCameraUpdateEnable;
        public int IndexGachaCount;
        public List<int> _offsetIndexListOnGazhaZoom = new List<int>();
        public List<int> _hideEffectIndexListEndGachaPan = new List<int>();
        public int ExcludeRarityFlag;
    }
}
