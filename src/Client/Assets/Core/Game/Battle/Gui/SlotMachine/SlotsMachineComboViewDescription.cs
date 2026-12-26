// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineComboViewDescription
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class SlotsMachineComboViewDescription
    {
        // PORTED_RVA: 0x4ca11f8
        public int Value { get; }

        // PORTED_RVA: 0x4ca1200
        public int Weight { get; }

        // PORTED_RVA: 0x4ca1208
        public string AmountId { get; }

        // PORTED_RVA: 0x4ca1210
        public string RewardId { get; }

        // PORTED_RVA: 0x4ca1218
        public SlotsMachineComboViewDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            Value = global::Extensions.RawNodeExtension.GetInt(node, "value", 0);
            Weight = global::Extensions.RawNodeExtension.GetInt(node, "weight", 0);
            AmountId = global::Extensions.RawNodeExtension.GetString(node, "amount_id", "");
            RewardId = global::Extensions.RawNodeExtension.GetString(node, "reward_id", "");
        }
    }
}
