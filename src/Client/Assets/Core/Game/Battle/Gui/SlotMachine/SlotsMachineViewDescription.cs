// PORTED_CLASS: Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineViewDescription
namespace Assets.Core.Game.Battle.Gui.SlotMachine
{
    public class SlotsMachineViewDescription
    {
        // PORTED_RVA: 0x4ca1a28
        public string RandomId { get; }

        // PORTED_RVA: 0x4ca1a30
        public string CoinsResourceId { get; }

        // PORTED_RVA: 0x4ca1a38
        public string CostAmountId { get; }

        // PORTED_RVA: 0x4ca1a40
        public string CostRewardId { get; }

        // PORTED_RVA: 0x4ca1a48
        public string SuperGameAttemptsResourceId { get; }

        // PORTED_RVA: 0x4ca1a50
        public string SuperGameContentId { get; }

        // PORTED_RVA: 0x4ca1a58
        public string RaiseBetRewardId { get; }

        // PORTED_RVA: 0x4ca1a60
        public string ShowDropChanceStateId { get; }

        // PORTED_RVA: 0x4ca1a68
        public global::System.Collections.Generic.List<int> CostMultipliers { get; }

        // PORTED_RVA: 0x4ca1a70
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineComboViewDescription> Combos { get; }

        // PORTED_RVA: 0x4ca1a78
        public global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantsDescription VariantsDescription { get; }

        // PORTED_RVA: 0x4c9ea24
        public SlotsMachineViewDescription(global::System.Collections.Generic.IDictionary<string, object> node)
        {
            RandomId = global::Extensions.RawNodeExtension.GetString(node, "random_id", "");
            CoinsResourceId = global::Extensions.RawNodeExtension.GetString(node, "coins_resource_id", "");
            CostAmountId = global::Extensions.RawNodeExtension.GetString(node, "cost_amount_id", "");
            CostRewardId = global::Extensions.RawNodeExtension.GetString(node, "cost_reward_id", "");
            RaiseBetRewardId = global::Extensions.RawNodeExtension.GetString(node, "raise_bet_reward_id", "");
            SuperGameAttemptsResourceId = global::Extensions.RawNodeExtension.GetString(node, "super_game_attempts_resource_id", "");
            SuperGameContentId = global::Extensions.RawNodeExtension.GetString(node, "super_game_content_id", "");
            CostMultipliers = global::Extensions.RawNodeExtension.GetIntList(node, "cost_multipliers");
            ShowDropChanceStateId = global::Extensions.RawNodeExtension.GetString(node, "show_drop_chance_state_id", "gacha_rewards_probability_state");
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> combosNode = global::Extensions.RawNodeExtension.GetNodeList(node, "combos");
            Combos = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineComboViewDescription>();
            foreach (global::System.Collections.Generic.IDictionary<string, object> comboNode in combosNode)
            {
                Combos.Add(new global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineComboViewDescription(comboNode));
            }
            VariantsDescription = new global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantsDescription(global::Extensions.RawNodeExtension.GetNode(node, "variants"));
        }
    }
}
