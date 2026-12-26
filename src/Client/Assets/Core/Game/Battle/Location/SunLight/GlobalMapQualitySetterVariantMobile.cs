// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.GlobalMapQualitySetterVariantMobile
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class GlobalMapQualitySetterVariantMobile : global::Assets.Core.Game.Battle.Location.SunLight.QualitySetterVariantGlobalMapBase
    {
        // PORTED_RVA: 0x4b8cc84
        public GlobalMapQualitySetterVariantMobile(global::QualitySetterGlobalMap graphicsController) : base(graphicsController)
        {
        }

        // PORTED_RVA: 0x4b8ccd0
        public override global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality quality)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData = new global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData();
            if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.UltraLow)
            {
                SetUltraLowGraphics(callbackData);
                global::Assets.Core.Game.Battle.Location.SunLight.ScreenResolutionHelper.SetUltraLowResolution();
                return callbackData;
            }
            global::Assets.Core.Game.Battle.Location.SunLight.ScreenResolutionHelper.SetNativeResolution();
            if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Low)
            {
                SetLowGraphics(callbackData);
            }
            else if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.High)
            {
                SetHighGraphics(callbackData);
            }
            else if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Ultra)
            {
                SetUltraGraphics(callbackData);
            }
            return callbackData;
        }
    }
}
