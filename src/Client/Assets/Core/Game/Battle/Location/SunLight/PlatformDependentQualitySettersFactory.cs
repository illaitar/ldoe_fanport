// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.PlatformDependentQualitySettersFactory
namespace Assets.Core.Game.Battle.Location.SunLight
{
    public static class PlatformDependentQualitySettersFactory
    {
        // PORTED_RVA: 0x4b8ba94
        public static global::Assets.Core.Game.Battle.Location.SunLight.IPlatformDependentQualitySetterVariant CreateBattleQualitySetterVariant(global::Assets.Core.Game.Battle.Location.SunLight.SunLightSystem graphicsController)
        {
            return new global::Assets.Core.Game.Battle.Location.SunLight.BattleQualitySetterVariantMobile(graphicsController);
        }

        // PORTED_RVA: 0x4b8d078
        public static global::Assets.Core.Game.Battle.Location.SunLight.IPlatformDependentQualitySetterVariant CreateGlobalMapQualitySetterVariant(global::QualitySetterGlobalMap graphicsController)
        {
            return new global::Assets.Core.Game.Battle.Location.SunLight.GlobalMapQualitySetterVariantMobile(graphicsController);
        }
    }
}
