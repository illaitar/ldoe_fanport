// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions.BunkersDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions
{
    public class BunkersDescription : Description
    {
        // PORTED_RVA: 0x52fd040
        public string ExperienceId { get; }

        // PORTED_RVA: 0x52fd048
        public string ToolTipTerm { get; }

        // PORTED_RVA: 0x52fd050
        public string MaxLevelTerm { get; }

        // PORTED_RVA: 0x52fd058
        public string ChestName { get; }

        // PORTED_RVA: 0x52fd060
        public string PreviewRewardsTitle { get; }

        // PORTED_RVA: 0x52fd068
        public string PreviewRewardsDescription { get; }

        // PORTED_RVA: 0x52fd070
        public string UnpackDialogTitle { get; }

        // PORTED_RVA: 0x52fd078
        public string NotifyTerm { get; }

        // PORTED_RVA: 0x52fd080
        public string ConfirmSkipDialogContentId { get; }

        // PORTED_RVA: 0x52fd088
        public string PreviewRewardCellAddressable { get; }

        // PORTED_RVA: 0x52fd090
        public string SkipTimerActionId { get; }

        // PORTED_RVA: 0x52fd098
        public string SkipTimerPlaceAnalytics { get; }

        // PORTED_RVA: 0x52fd0a0
        public IAmount AvailableToCollectTs { get; }

        // PORTED_RVA: 0x52fd0a8
        public IRequirement AvailableToCollectRequirement { get; }

        // PORTED_RVA: 0x52fd0b0
        public IRequirement ResetRequirement { get; }

        // PORTED_RVA: 0x52fd0b8
        public IReward ResetReward { get; }

        // PORTED_RVA: 0x52fd0c0
        public ILabel PoolId { get; }

        // PORTED_RVA: 0x52fd0c8
        public ILabel BunkerChestRewardsId { get; }

        // PORTED_RVA: 0x52fd0d0
        public List<IAmount> RewardsAmounts { get; }

        // PORTED_RVA: 0x52fd0d8
        public List<string> PreviewRewardsRareLabels { get; }

        // PORTED_RVA: 0x52fd0e0
        public Dictionary<string, RewardsPoolDescription> RewardsPool { get; }

        // PORTED_RVA: 0x52fd0e8
        public Dictionary<string, BunkerChestRewardsDescription> BunkerChestRewards { get; }

        // PORTED_RVA: 0x52fd0f0
        public IRequirement AvailableBunkersDialogRequirement { get; }

        // PORTED_RVA: 0x52fd0f8
        public BunkersDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ToolTipTerm = descrNode.GetString("tool_tip_term", string.Empty);
            ExperienceId = descrNode.GetString("experience_id", string.Empty);
            MaxLevelTerm = descrNode.GetString("max_level_term", string.Empty);
            ChestName = descrNode.GetString("chest_name", string.Empty);
            UnpackDialogTitle = descrNode.GetString("unpack_dialog_title", string.Empty);
            PreviewRewardsTitle = descrNode.GetString("preview_rewards_title", string.Empty);
            PreviewRewardsDescription = descrNode.GetString("preview_rewards_description", string.Empty);
            PreviewRewardCellAddressable = descrNode.GetString("preview_reward_cell_addressable", string.Empty);
            ConfirmSkipDialogContentId = descrNode.GetString("confirm_skip_dialog_content_id", string.Empty);
            SkipTimerActionId = descrNode.GetString("skip_timer_action_id", string.Empty);
            SkipTimerPlaceAnalytics = descrNode.GetString("skip_timer_place_analytics", string.Empty);
            NotifyTerm = descrNode.GetString("notify_term", string.Empty);

            AvailableToCollectTs = FactoryManager.Factory.Build<IAmount>(descrNode.GetNode("available_to_collect_ts"));
            ResetReward = BuildTypedDescription<IReward>(descrNode.GetNode("reset_reward"));
            IDictionary<string, object> resetReqNode = descrNode.GetNode("reset_requirement");
            ResetRequirement = FactoryManager.Factory.Build<IRequirement>(resetReqNode.GetString("type", string.Empty), resetReqNode);
            IDictionary<string, object> availReqNode = descrNode.GetNode("available_to_collect_requirement");
            AvailableToCollectRequirement = FactoryManager.Factory.Build<IRequirement>(availReqNode.GetString("type", string.Empty), availReqNode);
            PoolId = BuildTypedDescription<ILabel>(descrNode.GetNode("pool_id"));
            BunkerChestRewardsId = BuildTypedDescription<ILabel>(descrNode.GetNode("bunker_chest_rewards_id"));

            RewardsAmounts = new List<IAmount>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("rewards_amounts"))
            {
                RewardsAmounts.Add(FactoryManager.Factory.Build<IAmount>(node));
            }

            PreviewRewardsRareLabels = new List<string>();
            foreach (string label in descrNode.GetStringList("preview_rewards_rare_labels"))
            {
                PreviewRewardsRareLabels.Add(label);
            }

            RewardsPool = new Dictionary<string, RewardsPoolDescription>();
            foreach (KeyValuePair<string, object> kvp in descrNode.GetNode("rewards_pool"))
            {
                RewardsPool.Add(kvp.Key, new RewardsPoolDescription(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }

            BunkerChestRewards = new Dictionary<string, BunkerChestRewardsDescription>();
            foreach (KeyValuePair<string, object> kvp in descrNode.GetNode("bunker_chest_rewards"))
            {
                BunkerChestRewards.Add(kvp.Key, new BunkerChestRewardsDescription(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }

            IDictionary<string, object> dialogReqNode = descrNode.GetNode("available_bunkers_dialog_requirement");
            AvailableBunkersDialogRequirement = FactoryManager.Factory.Build<IRequirement>(dialogReqNode.GetString("type", string.Empty), dialogReqNode);
        }

        // PORTED_RVA: 0x52fec50
        public IExperienceResource GetExperienceResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(ExperienceId);
        }
    }
}
