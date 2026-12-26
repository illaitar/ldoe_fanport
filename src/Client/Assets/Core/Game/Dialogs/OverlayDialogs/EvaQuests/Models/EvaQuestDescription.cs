// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models.EvaQuestDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EvaQuests.Models
{
    public class EvaQuestDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f95ffc
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward StartReward { get; }
        // PORTED_RVA: 0x4f96004
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward CancelReward { get; }
        // PORTED_RVA: 0x4f9600c
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward TimeExpiredReward { get; }
        // PORTED_RVA: 0x4f96014
        public global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward CompleteReward { get; }
        // PORTED_RVA: 0x4f9601c
        public global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement Requirement { get; }
        // PORTED_RVA: 0x4f96024
        public global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount BattlePassPointsAmount { get; }

        // PORTED_RVA: 0x4f9602c
        public EvaQuestDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "start_reward"));
            CompleteReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "complete_reward"));
            CancelReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "cancel_reward"));
            TimeExpiredReward = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "time_expired_reward"));
            Requirement = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "requirement"));
            BattlePassPointsAmount = BuildTypedDescription<global::Assets.Core.Models.DomainSpecificLanguage.Amount.IAmount>(global::Extensions.RawNodeExtension.TryGetNode(descrNode, "battle_pass_points_amount"));
        }
    }
}
