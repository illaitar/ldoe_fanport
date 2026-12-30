// PORTED_CLASS: URP.ShadowDistanceRenderFeature
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace URP
{
    public class ShadowDistanceRenderFeature : ScriptableRendererFeature
    {
        [Serializable]
        public class Settings
        {
            [Tooltip("Включить переопределение дистанции теней")]
            public bool enableOverride = true;
            [Tooltip("Новая дистанция отрисовки теней")]
            public float shadowDistance = 50f;
            [Tooltip("Применять ли к камере Scene View в редакторе")]
            public bool applyToSceneView;

            // PORTED_RVA: 0x9e6c18c
            public Settings()
            {
            }
        }

        public Settings settings = new Settings();
        private UniversalRenderPipelineAsset _urpAsset;
        private float _originalDistance;
        private bool _isModified;

        // PORTED_RVA: 0x9e6bb50
        // PORTED_RVA: 0x9e6bb98
        public static ShadowDistanceRenderFeature Instance { get; private set; }

        // PORTED_RVA: 0x9e6bbf0
        public override void Create()
        {
            Instance = this;
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
            RenderPipelineManager.beginCameraRendering += OnBeginCamera;
            RenderPipelineManager.endCameraRendering += OnEndCamera;
        }

        // PORTED_RVA: 0x9e6bd40
        protected override void Dispose(bool disposing)
        {
            RenderPipelineManager.beginCameraRendering -= OnBeginCamera;
            RenderPipelineManager.endCameraRendering -= OnEndCamera;
            RestoreDistance();
        }

        // PORTED_RVA: 0x9e6beac
        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
        }

        // PORTED_RVA: 0x9e6beb0
        private void OnBeginCamera(ScriptableRenderContext context, Camera camera)
        {
            if (!settings.enableOverride || camera == null || camera.cullingMask == 0)
            {
                return;
            }

            CameraType cameraType = camera.cameraType;
            if (cameraType == CameraType.Reflection || cameraType == CameraType.Preview)
            {
                return;
            }

            if (cameraType == CameraType.SceneView && !settings.applyToSceneView)
            {
                return;
            }

            if (camera.TryGetComponent<UniversalAdditionalCameraData>(out UniversalAdditionalCameraData uacd))
            {
                if (uacd.renderType == CameraRenderType.Overlay || !uacd.renderShadows)
                {
                    return;
                }
            }

            _urpAsset = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            if (_urpAsset == null)
            {
                _urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            }

            if (_urpAsset != null && !Mathf.Approximately(_urpAsset.shadowDistance, settings.shadowDistance))
            {
                _originalDistance = _urpAsset.shadowDistance;
                _urpAsset.shadowDistance = settings.shadowDistance;
                _isModified = true;
            }
        }

        // PORTED_RVA: 0x9e6c10c
        private void OnEndCamera(ScriptableRenderContext context, Camera camera)
        {
            RestoreDistance();
        }

        // PORTED_RVA: 0x9e6be04
        private void RestoreDistance()
        {
            if (_isModified && _urpAsset != null)
            {
                _urpAsset.shadowDistance = _originalDistance;
                _isModified = false;
                _urpAsset = null;
            }
        }

        // PORTED_RVA: 0x9e6c110
        public ShadowDistanceRenderFeature()
        {
        }
    }
}
