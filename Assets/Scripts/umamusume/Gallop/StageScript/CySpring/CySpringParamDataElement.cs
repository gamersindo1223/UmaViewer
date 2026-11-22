using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CySpringParamDataElement {
    [SerializeField]
    public string _boneName;

    [SerializeField]
    public float _stiffnessForce = 0.0001f;

    [SerializeField]
    public float _dragForce = 0.05f;

    [SerializeField]
    public Vector3 _springForce = new Vector3(0f, 0f, 0f);

    [SerializeField]
    public float _collisionRadius = 0.01f;

    // Gallop October TypeDefIndex25372 +0x28. Keep the global legacy carrier's
    // identity; imported current cloth data also authors this independent admission bit.
    public bool _needEnvCollision;

    [SerializeField]
    public List<string> _collisionNameList = new List<string>();

    [SerializeField]
    public List<CySpringParamDataChildElement> _childElements = new List<CySpringParamDataChildElement>();

    [SerializeField]
    public float _gravity;

    [SerializeField]
    public CySpring.eCapability _capability;

    [SerializeField]
    [Range(0f, 4f)]
    public int _capsGroupIndex;

    public bool _isLimit;
    public Vector3 _limitAngleMin;
    public Vector3 _limitAngleMax;
    public float MoveSpringApplyRate;
    public bool _needSimulateEndBone;
    public float _verticalWindRateSlow;
    public float _horizontalWindRateSlow;
    public float _verticalWindRateFast;
    public float _horizontalWindRateFast;
}