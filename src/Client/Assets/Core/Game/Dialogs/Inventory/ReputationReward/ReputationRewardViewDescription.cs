// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ReputationReward.ReputationRewardViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.ReputationReward
{
    public class ReputationRewardViewDescription
    {
        public string RewardActionId
        {
            // PORTED_RVA: 0x509f2ac
            get;
            // PORTED_RVA: 0x509f2b4
            private set;
        }

        public string RewardStackId
        {
            // PORTED_RVA: 0x509f2bc
            get;
            // PORTED_RVA: 0x509f2c4
            private set;
        }

        public int PriceAmount
        {
            // PORTED_RVA: 0x509f2cc
            get;
            // PORTED_RVA: 0x509f2d4
            private set;
        }

        // PORTED_RVA: 0x509f2dc
        public ReputationRewardViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            RewardActionId = global::Extensions.RawNodeExtension.GetString(descrNode, "reward_action_id", "");
            RewardStackId = global::Extensions.RawNodeExtension.GetString(descrNode, "reward_stack_id", "");
            PriceAmount = global::Extensions.RawNodeExtension.GetInt(descrNode, "price_amount", 0);
        }
    }
}
