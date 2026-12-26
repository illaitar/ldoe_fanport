// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.BattleQualitySetterVariantPc
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public class BattleQualitySetterVariantPc : global::Assets.Core.Game.Battle.Location.SunLight.BattleQualitySetterVariantBase
    {
        // PORTED_RVA: 0x4b8cb48
        public BattleQualitySetterVariantPc(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem graphicsController) : base(graphicsController)
        {
        }

        // PORTED_RVA: 0x4b8cb4c
        public override global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData SetQuality(global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality quality)
        {
            global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData callbackData = new global::Assets.Core.Game.Battle.Location.SunLight.QualitySetCallbackData();
            if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.UltraLow)
            {
                SetLowGraphics(callbackData);
            }
            else if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Low)
            {
                SetHighGraphics(callbackData);
            }
            else if (quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.High || quality == global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality.Ultra)
            {
                SetUltraGraphics(callbackData);
            }
            return callbackData;
        }
    }
}
