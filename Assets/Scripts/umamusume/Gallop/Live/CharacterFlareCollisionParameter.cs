using System;
using UnityEngine;

namespace Gallop.Live
{
    // October dump.cs TDI28119..28123; the installed ast_*_flare bundles serialize these
    // exact field names (MonoScript Gallop.Live.CharacterFlareCollisionParameter/umamusume).
    public sealed class CharacterFlareCollisionParameter : ScriptableObject
    {
        [Serializable]
        public sealed class BoneCollisionParameter
        {
            [Serializable]
            public sealed class CollisionParameter
            {
                public enum Type { Sphere = 0, Box = 1, Capsule = 2 }
                public enum Direction { X_Axis = 0, Y_Axis = 1, Z_Axis = 2 }
                public Type _type;
                public float _radius;
                public float _height;
                public Vector3 _center;
                public Vector3 _size;
                public Direction _direction;
            }

            [SerializeField] public string _targetBoneName;
            [SerializeField] public CollisionParameter[] _collisions;
        }

        [SerializeField] public BoneCollisionParameter[] _boneCollisionParameters;
        public BoneCollisionParameter[] boneCollisionParameters
        {
            get => _boneCollisionParameters;
            set => _boneCollisionParameters = value;
        }
    }
}
