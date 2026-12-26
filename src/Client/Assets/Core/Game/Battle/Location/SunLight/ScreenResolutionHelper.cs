// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.ScreenResolutionHelper
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public static class ScreenResolutionHelper
    {
        private const float UltraLowDpi = 300f;
        private const float DpiThreshold = 50f;
        private static float _dpi;
        private static bool _ultraLowResolutionRequested;
        private static global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset _renderScalePipeline;
        private static float _nativeRenderScale;

        public static int SystemWidth
        {
            // PORTED_RVA: 0x4b8d89c
            get => global::UnityEngine.Display.main.systemWidth;
        }

        public static int SystemHeight
        {
            // PORTED_RVA: 0x4b8d8fc
            get => global::UnityEngine.Display.main.systemHeight;
        }

        public static float DPI
        {
            // PORTED_RVA: 0x4b8d95c
            get
            {
                if (_dpi == 0f)
                {
                    _dpi = global::UnityEngine.Screen.dpi;
                }
                return _dpi;
            }
        }

        // PORTED_RVA: 0x4b8caf0
        public static void SetNativeResolution()
        {
            _ultraLowResolutionRequested = false;
            ApplyRenderScale();
            LogRenderSettings("SetNativeResolution");
        }

        // PORTED_RVA: 0x4b8ca94
        public static void SetUltraLowResolution()
        {
            _ultraLowResolutionRequested = true;
            ApplyRenderScale();
            LogRenderSettings("SetUltraLowResolution");
        }

        // PORTED_RVA: 0x4b8dcc8
        public static void RefreshResolution()
        {
            ApplyRenderScale();
        }

        // PORTED_RVA: 0x4b8d9c0
        private static void ApplyRenderScale()
        {
            global::UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset asset = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
            if (_renderScalePipeline != asset)
            {
                if (_renderScalePipeline != null)
                {
                    _renderScalePipeline.renderScale = _nativeRenderScale;
                }
                _renderScalePipeline = asset;
                if (asset != null)
                {
                    _nativeRenderScale = asset.renderScale;
                }
                LogRenderSettings("PipelineChanged");
            }
            if (asset == null)
            {
                return;
            }
            float dpi = global::UnityEngine.Screen.dpi;
            float scale = _ultraLowResolutionRequested && dpi > UltraLowDpi + DpiThreshold ? UltraLowDpi / dpi : 1f;
            float targetScale = global::UnityEngine.Mathf.Clamp(
                _nativeRenderScale * scale,
                global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.minRenderScale,
                global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.maxRenderScale);
            if (!global::UnityEngine.Mathf.Approximately(asset.renderScale, targetScale))
            {
                asset.renderScale = targetScale;
                LogRenderSettings("RenderScaleChanged");
            }
        }

        // PORTED_RVA: 0x4b8dc78
        private static void LogRenderSettings(string reason)
        {
            _ = global::UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset;
        }

        // PORTED_RVA: 0x4b8dccc
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _dpi = 0f;
            _ultraLowResolutionRequested = false;
            _renderScalePipeline = null;
            _nativeRenderScale = 0f;
        }
    }
}
