// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsDescription
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class VipWheelOfFortuneServerVariantsDescription
    {
        // PORTED_RVA: 0x4c842ec
        public global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription BigCoinsSector { get; }

        // PORTED_RVA: 0x4c842f4
        public global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription SmallCoinsSector { get; }

        // PORTED_RVA: 0x4c842fc
        public global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription BigAutoTokensSector { get; }

        // PORTED_RVA: 0x4c84304
        public global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription SmallAutoTokensSector { get; }

        // PORTED_RVA: 0x4c8430c
        public VipWheelOfFortuneServerVariantsDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            BigCoinsSector = new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription(global::Extensions.RawNodeExtension.TryGetNode(node, "big_coins"));
            SmallCoinsSector = new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription(global::Extensions.RawNodeExtension.TryGetNode(node, "small_coins"));
            BigAutoTokensSector = new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription(global::Extensions.RawNodeExtension.TryGetNode(node, "big_auto_tokens"));
            SmallAutoTokensSector = new global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription(global::Extensions.RawNodeExtension.TryGetNode(node, "small_auto_tokens"));
        }
    }
}
