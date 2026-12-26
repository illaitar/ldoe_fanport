// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneServerVariantsSectorDescription
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public class VipWheelOfFortuneServerVariantsSectorDescription
    {
        // PORTED_RVA: 0x4c84570
        public int SectorId { get; }

        // PORTED_RVA: 0x4c84578
        public string RewardId { get; }

        // PORTED_RVA: 0x4c844b0
        public VipWheelOfFortuneServerVariantsSectorDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            SectorId = global::Extensions.RawNodeExtension.GetInt(node, "sector_id", 0);
            RewardId = global::Extensions.RawNodeExtension.GetString(node, "reward_id", "");
        }
    }
}
