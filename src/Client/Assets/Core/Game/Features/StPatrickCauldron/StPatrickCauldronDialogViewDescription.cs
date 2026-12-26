// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public class StPatrickCauldronDialogViewDescription : Description
    {
        public string RewardLvlTerm;
        public string ItemsInfoDialogView;
        public string RewardsInfoDialogView;
        public string PointsDescription;
        public string PrepareDescriptionTerm;
        public string UpgradeRewardGradeDescriptionTerm;
        public string UpgradeMaxedRewardGradeDescriptionTerm;
        public string WorkDescriptionTerm;
        public string EndWorkDescriptionTerm;
        public string UpgradeRewardCaptionTerm;
        public string UpgradeRewardDescriptionTerm;
        public string UpgradeRewardConfirmTerm;

        // PORTED_RVA: 0x486147c
        public StPatrickCauldronDialogViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            RewardLvlTerm = descrNode.GetString("reward_lvl_term", string.Empty);
            ItemsInfoDialogView = descrNode.GetString("items_info_dialog_view", string.Empty);
            RewardsInfoDialogView = descrNode.GetString("rewards_info_dialog_view", string.Empty);
            PointsDescription = descrNode.GetString("points_description_term", string.Empty);
            UpgradeRewardCaptionTerm = descrNode.GetString("upgrade_reward_caption_term", "upgrade_reward_caption_term");
            UpgradeRewardDescriptionTerm = descrNode.GetString("upgrade_reward_description_term", "upgrade_reward_description_term");
            UpgradeRewardConfirmTerm = descrNode.GetString("upgrade_reward_confirm_term", "upgrade_reward_confirm_term");
            PrepareDescriptionTerm = descrNode.GetString("prepare_description_term", string.Empty);
            UpgradeRewardGradeDescriptionTerm = descrNode.GetString("upgrade_cauldron_grade_description_term", string.Empty);
            UpgradeMaxedRewardGradeDescriptionTerm = descrNode.GetString("upgrade_cauldron_grade_maxed_description_term", string.Empty);
            WorkDescriptionTerm = descrNode.GetString("work_description_term", string.Empty);
            EndWorkDescriptionTerm = descrNode.GetString("end_work_description_term", string.Empty);
        }
    }
}
