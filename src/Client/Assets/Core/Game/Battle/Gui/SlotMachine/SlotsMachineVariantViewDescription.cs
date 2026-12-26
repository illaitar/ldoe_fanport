// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantViewDescription
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public sealed class SlotsMachineVariantViewDescription
    {
        // PORTED_RVA: 0x4ca1344
        public string AmountId { get; }

        // PORTED_RVA: 0x4ca134c
        public string RewardId { get; }

        // PORTED_RVA: 0x4ca1354
        public SlotsMachineVariantViewDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            AmountId = global::Extensions.RawNodeExtension.GetString(node, "amount_id", "");
            RewardId = global::Extensions.RawNodeExtension.GetString(node, "reward_id", "");
        }
    }
}
