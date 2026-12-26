// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.GlobalMapQualitySetterVariantPc
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class GlobalMapQualitySetterVariantPc : global::Assets.Core.Game.Battle.Location.SunLight.QualitySetterVariantGlobalMapBase
    {
        // PORTED_RVA: 0x4b8ce18
        public GlobalMapQualitySetterVariantPc(global::QualitySetterGlobalMap graphicsController) : base(graphicsController)
        {
        }

        // PORTED_RVA: 0x4b8ce1c
        public override global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality quality)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData = new global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData();
            if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.UltraLow)
            {
                SetLowGraphics(callbackData);
            }
            else if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Low || quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.High)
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
