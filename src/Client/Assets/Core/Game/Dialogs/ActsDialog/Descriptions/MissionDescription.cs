// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.MissionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class MissionDescription : Description
    {
        // PORTED_RVA: 0x52e6584
        public string TitleTerm { get; }

        // PORTED_RVA: 0x52e658c
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x52e6594
        public IRequirement AccessRequirement { get; }

        // PORTED_RVA: 0x52e659c
        public IRequirement CompleteRequirement { get; }

        // PORTED_RVA: 0x52e65a4
        public IRequirement RewardWasTakenRequirement { get; }

        // PORTED_RVA: 0x52e65ac
        public IRequirement PremiumRewardWasTakenRequirement { get; }

        // PORTED_RVA: 0x52e65b4
        public IReward PreviewReward { get; }

        // PORTED_RVA: 0x52e65bc
        public IReward PremiumPreviewReward { get; }

        // PORTED_RVA: 0x52e65c4
        public IReward Reward { get; }

        // PORTED_RVA: 0x52e65cc
        public IReward PremiumReward { get; }

        // PORTED_RVA: 0x52e65d4
        public IAmount RewardsCount { get; }

        // PORTED_RVA: 0x52e65dc
        public IAmount PremiumRewardsCount { get; }

        // PORTED_RVA: 0x52e65e4
        public string QuestId { get; }

        // PORTED_RVA: 0x52e65ec
        public bool AreAllTasksVisible { get; }

        // PORTED_RVA: 0x52e65f4
        public bool IsFirstActMission { get; }

        // PORTED_RVA: 0x52e65fc
        public List<string> VisibleTasks { get; }

        // PORTED_RVA: 0x52e6604
        public IRequirement ResetQuestButtonVisibilityRequirement { get; }

        // PORTED_RVA: 0x52e660c
        public IReward ResetQuestReward { get; }

        // PORTED_RVA: 0x52e5628
        public MissionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TitleTerm = descrNode.GetString("title", "");
            DescriptionTerm = descrNode.GetString("description", "");
            AccessRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("access_requirement"));
            CompleteRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("complete_requirement"));
            RewardWasTakenRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("reward_was_taken_requirement"));
            PremiumRewardWasTakenRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("premium_reward_was_taken_requirement"));
            PreviewReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("preview_reward"));
            PremiumPreviewReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("premium_preview_reward"));
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            PremiumReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("premium_reward"));
            QuestId = descrNode.GetString("quest_id", "");
            AreAllTasksVisible = descrNode.GetBool("are_all_tasks_visible", true);
            VisibleTasks = descrNode.GetStringList("visible_tasks");
            IsFirstActMission = descrNode.GetBool("is_first_act_mission", false);
            ResetQuestButtonVisibilityRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("reset_quest_button_visibility_requirement"));
            ResetQuestReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reset_quest_reward"));
            RewardsCount = BuildTypedDescription<IAmount>(descrNode.GetValue("rewards_count", 3));
            PremiumRewardsCount = BuildTypedDescription<IAmount>(descrNode.GetValue("premium_rewards_count", 2));
        }
    }
}
