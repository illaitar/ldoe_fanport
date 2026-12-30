// PORTED_CLASS: StencilMaskedRendererFeature
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class StencilMaskedRendererFeature : ScriptableRendererFeature
{
    [Serializable]
    public class StencilSettings
    {
        [Header("Camera Filtering")]
        [Tooltip("Список тегов камер, на которых будет работать эта фича. Окно сцены работает всегда.")]
        public string[] allowedCameraTags = new string[] { "MainCamera" };

        [Header("Filtering")]
        public LayerMask layerMask = -1;
        public string lightModeTag = "XRay";
        public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingOpaques;

        [Header("Override Logic")]
        [Tooltip("Если выключено, используются настройки Stencil и ZTest из шейдера. Если включено — настройки ниже перекроют их.")]
        public bool overrideStencil;

        [Header("Stencil State (Overrides)")]
        public int stencilReference = 1;
        public CompareFunction stencilCompare = CompareFunction.Equal;
        public StencilOp passOperation = StencilOp.Keep;
        public StencilOp failOperation = StencilOp.Keep;
        public StencilOp zFailOperation = StencilOp.Keep;

        [Header("Depth State (Overrides)")]
        public bool writeDepth;
        public CompareFunction depthCompare = CompareFunction.Always;

        [Header("Debug")]
        public string profilerTag = string.Empty;

        // PORTED_RVA: 0x9e6ba34
        public StencilSettings()
        {
        }
    }

    private const string DisableXRayKeyword = "DISABLE_XRAY";
    public StencilSettings settings = new StencilSettings();
    private StencilMaskedPass m_StencilPass;
    private readonly Dictionary<int, bool> m_CameraTagCache = new Dictionary<int, bool>(16);

    // PORTED_RVA: 0x9e6b798
    public override void Create()
    {
        m_CameraTagCache.Clear();
        m_StencilPass = new StencilMaskedPass(settings);
        m_StencilPass.renderPassEvent = settings.renderPassEvent;
    }

    // PORTED_RVA: 0x9e6b820
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (settings.lightModeTag == "XRay" && Shader.IsKeywordEnabled(DisableXRayKeyword))
        {
            return;
        }

        Camera cam = renderingData.cameraData.camera;
        if (cam == null || (cam.cullingMask & settings.layerMask.value) == 0)
        {
            return;
        }

        if (renderingData.cameraData.cameraType != CameraType.SceneView)
        {
            if (settings.allowedCameraTags == null || settings.allowedCameraTags.Length == 0)
            {
                return;
            }

            int camId = cam.GetInstanceID();
            if (!m_CameraTagCache.TryGetValue(camId, out bool matched))
            {
                string tag = cam.tag;
                matched = false;
                for (int i = 0; i < settings.allowedCameraTags.Length; i++)
                {
                    if (string.Equals(tag, settings.allowedCameraTags[i], StringComparison.Ordinal))
                    {
                        matched = true;
                        break;
                    }
                }
                if (m_CameraTagCache.Count > 64)
                {
                    m_CameraTagCache.Clear();
                }
                m_CameraTagCache[camId] = matched;
            }
            if (!matched)
            {
                return;
            }
        }

        renderer.EnqueuePass(m_StencilPass);
    }

    // PORTED_RVA: 0x9e6b9cc
    public StencilMaskedRendererFeature()
    {
    }
}
