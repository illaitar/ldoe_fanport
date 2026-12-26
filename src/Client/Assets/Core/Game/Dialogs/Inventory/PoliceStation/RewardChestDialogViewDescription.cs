// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestDialogViewDescription
namespace Assets.Core.Game.Dialogs.Inventory.PoliceStation
{
    public class RewardChestDialogViewDescription
    {
        public global::System.Collections.Generic.List<string> PriceStackIds
        {
            // PORTED_RVA: 0x50b0aec
            get;
            // PORTED_RVA: 0x50b0af4
            private set;
        }
        public string RewardId
        {
            // PORTED_RVA: 0x50b0afc
            get;
            // PORTED_RVA: 0x50b0b04
            private set;
        }
        public string AttemptsResourceId
        {
            // PORTED_RVA: 0x50b0b0c
            get;
            // PORTED_RVA: 0x50b0b14
            private set;
        }
        public string RemainedAttemptsLabel
        {
            // PORTED_RVA: 0x50b0b1c
            get;
            // PORTED_RVA: 0x50b0b24
            private set;
        }
        public string AttemptsAreSpentLabel
        {
            // PORTED_RVA: 0x50b0b2c
            get;
            // PORTED_RVA: 0x50b0b34
            private set;
        }
        public global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestViewDescription> Chests
        {
            // PORTED_RVA: 0x50b0b3c
            get;
            // PORTED_RVA: 0x50b0b44
            private set;
        }

        // PORTED_RVA: 0x50af048
        public RewardChestDialogViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            PriceStackIds = global::Extensions.RawNodeExtension.GetStringList(descrNode, "price_stack_ids");
            RewardId = global::Extensions.RawNodeExtension.GetString(descrNode, "reward_id", string.Empty);
            AttemptsResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "attempts_resource_id", string.Empty);
            RemainedAttemptsLabel = global::Extensions.RawNodeExtension.GetString(descrNode, "remained_attempts_label", string.Empty);
            AttemptsAreSpentLabel = global::Extensions.RawNodeExtension.GetString(descrNode, "attempts_are_spent_label", string.Empty);
            Chests = new global::System.Collections.Generic.Dictionary<string, global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestViewDescription>();
            var chestsNode = global::Extensions.RawNodeExtension.GetNode(descrNode, "chests");
            foreach (var kvp in chestsNode)
            {
                Chests.Add(kvp.Key, new global::Assets.Core.Game.Dialogs.Inventory.PoliceStation.RewardChestViewDescription(kvp.Key, global::Extensions.RawNodeExtension.GetNode(chestsNode, kvp.Key)));
            }
        }
    }
}
