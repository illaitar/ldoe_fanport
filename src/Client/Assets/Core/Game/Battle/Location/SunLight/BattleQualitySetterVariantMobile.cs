// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.BattleQualitySetterVariantMobile
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class BattleQualitySetterVariantMobile : global::Assets.Core.Game.Battle.Location.SunLight.BattleQualitySetterVariantBase
    {
        // PORTED_RVA: 0x4b8c8c0
        public BattleQualitySetterVariantMobile(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem graphicsController) : base(graphicsController)
        {
        }

        // PORTED_RVA: 0x4b8c8c4
        public override global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality newItem)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData = new global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData();
            if (newItem == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.UltraLow)
            {
                SetUltraLowGraphics(callbackData);
                global::Assets.Core.Game.Battle.Location.SunLight.ScreenResolutionHelper.SetUltraLowResolution();
                return callbackData;
            }
            global::Assets.Core.Game.Battle.Location.SunLight.ScreenResolutionHelper.SetNativeResolution();
            if (newItem == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Low)
            {
                SetLowGraphics(callbackData);
            }
            else if (newItem == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.High)
            {
                SetHighGraphics(callbackData);
            }
            else if (newItem == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Ultra)
            {
                SetUltraGraphics(callbackData);
            }
            return callbackData;
        }
    }
}
