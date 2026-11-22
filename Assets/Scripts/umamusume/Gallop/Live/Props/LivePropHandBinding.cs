using System;
using System.Collections.Generic;
using Gallop.Live.Cutt;
using UnityEngine;

namespace Gallop.Live
{
    // Props.SetupLinkBornComponent0x4DA2D10 -> LinkHandBoneTransformProcess0x509EB60.
    // These seven roots and finger-hide names are engine protocol, not a song-specific rig.
    internal sealed class LivePropHandBinding : IDisposable
    {
        sealed class Pair
        {
            public Transform Character, Prop;
            public ISpringRestPoseNode Rest;
            public Vector3 BeforeScale;
            public bool Hidden;
        }
        // StaticVariableDefine.CG3D.CharacterPropLinkBoneDefine::.cctor0x5776D20.
        static readonly string[] RootNames = { "ArmRoll", "Wrist", "Index_01", "Middle_01", "Pinky_01", "Ring_01", "Thumb_01" };
        static readonly string[] FingerNames = { "Index", "Middle", "Pinky", "Ring", "Thumb" };
        readonly List<Pair> pairs = new List<Pair>();
        bool disposed;

        public LivePropHandBinding(LiveCharaPoseBinding actor, LiveProp prop, bool left)
        {
            var seen = new HashSet<Transform>();
            string suffix = left ? "_L" : "_R";
            foreach (string rootName in RootNames)
            {
                var root = actor.Find(rootName + suffix);
                if (root == null) continue;
                foreach (var character in root.GetComponentsInChildren<Transform>(true))
                {
                    if (!seen.Add(character) || !prop.TryGetTransform(LiveBgColor2Evaluator.NameHash(character.name), out var target)) continue;
                    prop.TryGetRestPoseNode(target, out var rest);
                    pairs.Add(new Pair { Character = character, Prop = target, Rest = rest });
                }
            }
        }
        public void PrepareFrame()
        {
            if (disposed) return;
            // Native PreUpdate0x509DB60 restores only the previously hidden reference scale.
            foreach (var pair in pairs)
            {
                if (pair.Hidden && pair.Character != null && pair.Character.localScale == Vector3.zero)
                    pair.Character.localScale = pair.BeforeScale;
                pair.Hidden = false;
            }
        }
        public void Apply()
        {
            if (disposed) return;
            PrepareFrame();
            foreach (var pair in pairs)
            {
                if (pair.Character == null || pair.Prop == null) continue;
                var position = pair.Character.localPosition;
                var rotation = pair.Character.localRotation;
                var scale = pair.Character.localScale;
                //0x509D750 copies LOCAL TRS from the actor to the prop, never the reverse.
                pair.Prop.localPosition = position; pair.Prop.localRotation = rotation; pair.Prop.localScale = scale;
                if (pair.Rest != null)
                {
                    pair.Rest.RestLocalPosition = position;
                    pair.Rest.RestLocalRotation = rotation;
                    pair.Rest.RestLocalScale = scale;
                }
            }
            foreach (var pair in pairs)
            {
                if (pair.Character == null || !IsFinger(pair.Character.name)) continue;
                // Native LIVE passes null hide-exclusion settings and no motion name.
                pair.BeforeScale = pair.Character.localScale;
                pair.Character.localScale = Vector3.zero; pair.Hidden = true;
            }
        }
        static bool IsFinger(string name)
        {
            foreach (string finger in FingerNames)
                for (int joint = 1; joint <= 3; joint++)
                    if (name == finger + "_0" + joint + "_L" || name == finger + "_0" + joint + "_R") return true;
            return false;
        }
        public void Dispose() { if (disposed) return; PrepareFrame(); disposed = true; pairs.Clear(); }
    }
}
