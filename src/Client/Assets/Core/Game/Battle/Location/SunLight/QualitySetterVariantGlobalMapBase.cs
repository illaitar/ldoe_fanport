// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.QualitySetterVariantGlobalMapBase
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public abstract class QualitySetterVariantGlobalMapBase : global::Assets.Core.Game.Battle.Location.SunLight.IPlatformDependentQualitySetterVariant
    {
        protected readonly global::UnityEngine.GameObject _clouds;
        protected readonly global::System.Collections.Generic.List<global::UnityEngine.GameObject> _wallLinesObjects;
        private const string _fogKeyword = "FOG";
        private const string _highKeyword = "HIGH";
        private const string _ultraKeyword = "ULTRA";
        private const string _legacyShadowKeyword = "SHADOWS";

        // PORTED_RVA: 0x4b8cc88
        protected QualitySetterVariantGlobalMapBase(global::QualitySetterGlobalMap graphicsController)
        {
            _clouds = graphicsController.Clouds;
            _wallLinesObjects = graphicsController.WallLinesObjects;
        }

        // PORTED_RVA: 0x4b8d0d0
        protected virtual void SetUltraLowGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.DisableKeyword(_fogKeyword);
            global::UnityEngine.Shader.DisableKeyword(_highKeyword);
            global::UnityEngine.Shader.DisableKeyword(_ultraKeyword);
            _clouds.SetActive(false);
            foreach (global::UnityEngine.GameObject obj in _wallLinesObjects)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(obj, false);
            }
        }

        // PORTED_RVA: 0x4b8d29c
        protected virtual void SetLowGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.DisableKeyword(_fogKeyword);
            global::UnityEngine.Shader.DisableKeyword(_highKeyword);
            global::UnityEngine.Shader.DisableKeyword(_ultraKeyword);
            _clouds.SetActive(false);
            foreach (global::UnityEngine.GameObject obj in _wallLinesObjects)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(obj, false);
            }
        }

        // PORTED_RVA: 0x4b8d468
        protected virtual void SetHighGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.EnableKeyword(_fogKeyword);
            global::UnityEngine.Shader.EnableKeyword(_highKeyword);
            global::UnityEngine.Shader.DisableKeyword(_ultraKeyword);
            callbackData.EnabledShaderKeywords.Add(_fogKeyword);
            callbackData.EnabledShaderKeywords.Add(_highKeyword);
            _clouds.SetActive(true);
            foreach (global::UnityEngine.GameObject obj in _wallLinesObjects)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(obj, true);
            }
        }

        // PORTED_RVA: 0x4b8d678
        protected virtual void SetUltraGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.EnableKeyword(_fogKeyword);
            global::UnityEngine.Shader.EnableKeyword(_highKeyword);
            global::UnityEngine.Shader.EnableKeyword(_ultraKeyword);
            callbackData.EnabledShaderKeywords.Add(_fogKeyword);
            callbackData.EnabledShaderKeywords.Add(_highKeyword);
            callbackData.EnabledShaderKeywords.Add(_ultraKeyword);
            _clouds.SetActive(true);
            foreach (global::UnityEngine.GameObject obj in _wallLinesObjects)
            {
                global::Extensions.StringExtensionCanvasExtension.SetSafeActive(obj, true);
            }
        }

        public abstract global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality quality);
    }
}
