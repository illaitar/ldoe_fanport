// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.RewardedInvestigationItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public abstract class RewardedInvestigationItemViewDescription : InvestigationItemViewDescription
    {
        // PORTED_RVA: 0x4f8bf10
        public IList<string> RewardItemIcons { get; }

        // PORTED_RVA: 0x4f8bf18
        public IAmount BattlePassPointsRewardAmount { get; }

        // PORTED_RVA: 0x4f8bf20
        public IAmount ExperiencePointsRewardAmount { get; }

        // PORTED_RVA: 0x4f8bf28
        public string CompleteActionId { get; }

        // PORTED_RVA: 0x4f8bf30
        public string BattlePassPointsRewardIcon { get; }

        // PORTED_RVA: 0x4f8bf38
        public string ExperiencePointsRewardIcon { get; }

        // PORTED_RVA: 0x4f8bf40
        public string CancelStartButtonSound { get; }

        // PORTED_RVA: 0x4f8bf48
        public string GetRewardButtonSound { get; }

        // PORTED_RVA: 0x4f8bf50
        public bool IsBattlePassPointsRewardColored { get; }

        // PORTED_RVA: 0x4f8bf58
        public bool IsExperiencePointsRewardColored { get; }

        // PORTED_RVA: 0x4f8bf60
        public int RewardViewState { get; }

        // PORTED_RVA: 0x4f8bf68
        public int CancelButtonActiveState { get; }

        // PORTED_RVA: 0x4f8bf70
        public int CancelButtonInactiveState { get; }

        // PORTED_RVA: 0x4f8b5f8
        protected RewardedInvestigationItemViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RewardViewState = descrNode.GetInt("reward_view_state", 0);
            CancelButtonActiveState = descrNode.GetInt("cancel_button_active_state", 0);
            CancelButtonInactiveState = descrNode.GetInt("cancel_button_inactive_state", 1);
            RewardItemIcons = descrNode.GetStringList("reward_item_icons");
            CompleteActionId = descrNode.GetString("complete_action_id", string.Empty);
            IsBattlePassPointsRewardColored = descrNode.GetBool("is_battle_pass_points_reward_colored", false);
            IsExperiencePointsRewardColored = descrNode.GetBool("is_experience_points_reward_colored", false);
            BattlePassPointsRewardIcon = descrNode.GetString("battle_pass_points_reward_icon", string.Empty);
            ExperiencePointsRewardIcon = descrNode.GetString("experience_points_reward_icon", string.Empty);
            CancelStartButtonSound = descrNode.GetString("cancel_start_button_sound", string.Empty);
            GetRewardButtonSound = descrNode.GetString("get_reward_button_sound", string.Empty);
            BattlePassPointsRewardAmount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("battle_pass_points_reward_amount", 0) });
            ExperiencePointsRewardAmount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("experience_points_reward_amount", 0) });
        }
    }
}
