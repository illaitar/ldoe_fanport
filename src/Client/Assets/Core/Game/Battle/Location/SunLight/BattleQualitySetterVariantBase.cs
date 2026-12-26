// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.BattleQualitySetterVariantBase
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public abstract class BattleQualitySetterVariantBase : global::Assets.Core.Game.Battle.Location.SunLight.IPlatformDependentQualitySetterVariant
    {
        protected readonly global::MobileAO _mobileAO;
        private const string _fogKeyword = "FOG";
        private const string _highKeyword = "HIGH";
        private const string _ultraKeyword = "ULTRA";
        private const string _legacyShadowKeyword = "SHADOWS";

        // PORTED_RVA: 0x4b8c34c
        protected BattleQualitySetterVariantBase(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem graphicsController)
        {
            _mobileAO = graphicsController.MobileAO;
        }

        // PORTED_RVA: 0x4b8c384
        protected virtual void SetUltraLowGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.DisableKeyword(_fogKeyword);
            global::UnityEngine.Shader.DisableKeyword(_highKeyword);
            global::UnityEngine.Shader.DisableKeyword(_ultraKeyword);
            global::UnityEngine.QualitySettings.antiAliasing = 0;
            if (_mobileAO != null)
            {
                _mobileAO.Dispose();
            }
        }

        // PORTED_RVA: 0x4b8c4ac
        protected virtual void SetLowGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.DisableKeyword(_fogKeyword);
            global::UnityEngine.Shader.DisableKeyword(_highKeyword);
            global::UnityEngine.Shader.DisableKeyword(_ultraKeyword);
            global::UnityEngine.QualitySettings.antiAliasing = 0;
            if (_mobileAO != null)
            {
                _mobileAO.Dispose();
            }
        }

        // PORTED_RVA: 0x4b8c5d4
        protected virtual void SetHighGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.EnableKeyword(_fogKeyword);
            global::UnityEngine.Shader.EnableKeyword(_highKeyword);
            global::UnityEngine.Shader.DisableKeyword(_ultraKeyword);
            callbackData.EnabledShaderKeywords.Add(_fogKeyword);
            callbackData.EnabledShaderKeywords.Add(_highKeyword);
            global::UnityEngine.QualitySettings.antiAliasing = 0;
            if (_mobileAO != null)
            {
                _mobileAO.Init();
            }
        }

        // PORTED_RVA: 0x4b8c740
        protected virtual void SetUltraGraphics(global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData)
        {
            global::UnityEngine.Shader.DisableKeyword(_legacyShadowKeyword);
            global::UnityEngine.Shader.EnableKeyword(_fogKeyword);
            global::UnityEngine.Shader.EnableKeyword(_highKeyword);
            global::UnityEngine.Shader.EnableKeyword(_ultraKeyword);
            callbackData.EnabledShaderKeywords.Add(_fogKeyword);
            callbackData.EnabledShaderKeywords.Add(_highKeyword);
            callbackData.EnabledShaderKeywords.Add(_ultraKeyword);
            global::UnityEngine.QualitySettings.antiAliasing = 0;
            if (_mobileAO != null)
            {
                _mobileAO.Init();
            }
        }

        public abstract global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality quality);
    }
}
