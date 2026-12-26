#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class MB3_MeshCombinerSettingsData : MB_IMeshBakerSettings
    {
        [SerializeField]
        protected MB_RenderType _renderType;
        [SerializeField]
        protected MB2_LightmapOptions _lightmapOption = MB2_LightmapOptions.ignore_UV2;
        [SerializeField]
        protected bool _doNorm = true;
        [SerializeField]
        protected bool _doTan = true;
        [SerializeField]
        protected bool _doCol;
        [SerializeField]
        protected bool _doUV = true;
        [SerializeField]
        protected bool _doUV3;
        [SerializeField]
        protected bool _doUV4;
        [SerializeField]
        protected bool _doUV5;
        [SerializeField]
        protected bool _doUV6;
        [SerializeField]
        protected bool _doUV7;
        [SerializeField]
        protected bool _doUV8;
        [SerializeField]
        protected bool _doBlendShapes;
        [SerializeField]
        protected MB_MeshPivotLocation _pivotLocationType;
        [SerializeField]
        protected Vector3 _pivotLocation;
        [SerializeField]
        protected bool _clearBuffersAfterBake;
        [SerializeField]
        public bool _optimizeAfterBake = true;
        [SerializeField]
        protected float _uv2UnwrappingParamsHardAngle = 60f;
        [SerializeField]
        protected float _uv2UnwrappingParamsPackMargin = 0.005f;
        [SerializeField]
        protected bool _smrNoExtraBonesWhenCombiningMeshRenderers;
        [SerializeField]
        protected bool _smrMergeBlendShapesWithSameNames;
        [SerializeField]
        protected UnityEngine.Object _assignToMeshCustomizer;
        [SerializeField]
        protected MB_MeshCombineAPIType _meshAPItoUse = MB_MeshCombineAPIType.betaNativeArrayAPI;

        // PORTED_RVA: 0x8ce4464
        public MB3_MeshCombinerSettingsData()
        {
        }

        // PORTED_RVA: 0x8ce41c0, 0x8ce41c8
        public virtual MB_RenderType renderType
        {
            get { return _renderType; }
            set { _renderType = value; }
        }

        // PORTED_RVA: 0x8ce41d0, 0x8ce41d8
        public virtual MB2_LightmapOptions lightmapOption
        {
            get { return _lightmapOption; }
            set { _lightmapOption = value; }
        }

        // PORTED_RVA: 0x8ce41e0, 0x8ce41e8
        public virtual bool doNorm
        {
            get { return _doNorm; }
            set { _doNorm = value; }
        }

        // PORTED_RVA: 0x8ce41f0, 0x8ce41f8
        public virtual bool doTan
        {
            get { return _doTan; }
            set { _doTan = value; }
        }

        // PORTED_RVA: 0x8ce4200, 0x8ce4208
        public virtual bool doCol
        {
            get { return _doCol; }
            set { _doCol = value; }
        }

        // PORTED_RVA: 0x8ce4210, 0x8ce4218
        public virtual bool doUV
        {
            get { return _doUV; }
            set { _doUV = value; }
        }

        // PORTED_RVA: 0x8ce4220, 0x8ce4228
        public virtual bool doUV3
        {
            get { return _doUV3; }
            set { _doUV3 = value; }
        }

        // PORTED_RVA: 0x8ce4230, 0x8ce4238
        public virtual bool doUV4
        {
            get { return _doUV4; }
            set { _doUV4 = value; }
        }

        // PORTED_RVA: 0x8ce4240, 0x8ce4248
        public virtual bool doUV5
        {
            get { return _doUV5; }
            set { _doUV5 = value; }
        }

        // PORTED_RVA: 0x8ce4250, 0x8ce4258
        public virtual bool doUV6
        {
            get { return _doUV6; }
            set { _doUV6 = value; }
        }

        // PORTED_RVA: 0x8ce4260, 0x8ce4268
        public virtual bool doUV7
        {
            get { return _doUV7; }
            set { _doUV7 = value; }
        }

        // PORTED_RVA: 0x8ce4270, 0x8ce4278
        public virtual bool doUV8
        {
            get { return _doUV8; }
            set { _doUV8 = value; }
        }

        // PORTED_RVA: 0x8ce4280, 0x8ce4288
        public virtual bool doBlendShapes
        {
            get { return _doBlendShapes; }
            set { _doBlendShapes = value; }
        }

        // PORTED_RVA: 0x8ce4290, 0x8ce4298
        public virtual MB_MeshPivotLocation pivotLocationType
        {
            get { return _pivotLocationType; }
            set { _pivotLocationType = value; }
        }

        // PORTED_RVA: 0x8ce42a0, 0x8ce42ac
        public virtual Vector3 pivotLocation
        {
            get { return _pivotLocation; }
            set { _pivotLocation = value; }
        }

        // PORTED_RVA: 0x8ce42b8, 0x8ce42c0
        public bool clearBuffersAfterBake
        {
            get { return _clearBuffersAfterBake; }
            set { _clearBuffersAfterBake = value; }
        }

        // PORTED_RVA: 0x8ce42c8, 0x8ce42d0
        public bool optimizeAfterBake
        {
            get { return _optimizeAfterBake; }
            set { _optimizeAfterBake = value; }
        }

        // PORTED_RVA: 0x8ce42d8, 0x8ce42e0
        public float uv2UnwrappingParamsHardAngle
        {
            get { return _uv2UnwrappingParamsHardAngle; }
            set { _uv2UnwrappingParamsHardAngle = value; }
        }

        // PORTED_RVA: 0x8ce42e8, 0x8ce42f0
        public float uv2UnwrappingParamsPackMargin
        {
            get { return _uv2UnwrappingParamsPackMargin; }
            set { _uv2UnwrappingParamsPackMargin = value; }
        }

        // PORTED_RVA: 0x8ce42f8, 0x8ce4300
        public bool smrNoExtraBonesWhenCombiningMeshRenderers
        {
            get { return _smrNoExtraBonesWhenCombiningMeshRenderers; }
            set { _smrNoExtraBonesWhenCombiningMeshRenderers = value; }
        }

        // PORTED_RVA: 0x8ce4308, 0x8ce4310
        public bool smrMergeBlendShapesWithSameNames
        {
            get { return _smrMergeBlendShapesWithSameNames; }
            set { _smrMergeBlendShapesWithSameNames = value; }
        }

        // PORTED_RVA: 0x8ce4318, 0x8ce43a4
        public IAssignToMeshCustomizer assignToMeshCustomizer
        {
            get
            {
                if (_assignToMeshCustomizer is IAssignToMeshCustomizer)
                {
                    return (IAssignToMeshCustomizer)_assignToMeshCustomizer;
                }
                _assignToMeshCustomizer = null;
                return null;
            }
            set
            {
                if (value == null || value is UnityEngine.Object)
                {
                    _assignToMeshCustomizer = (UnityEngine.Object)value;
                }
                else
                {
                    throw new InvalidCastException();
                }
            }
        }

        // PORTED_RVA: 0x8ce4454, 0x8ce445c
        public MB_MeshCombineAPIType meshAPI
        {
            get { return _meshAPItoUse; }
            set { _meshAPItoUse = value; }
        }
    }
}
