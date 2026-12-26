// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions.ReputationEventFinishedStepDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions
{
    public class ReputationEventFinishedStepDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6b4a0
        public string TitleTerm { get; }

        // PORTED_RVA: 0x4f6b4a8
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x4f6b4b0
        public string BackgroundIcon { get; }

        // PORTED_RVA: 0x4f6b4b8
        public string RewardsCountTerm { get; }

        // PORTED_RVA: 0x4f6b4c0
        public string GetRewardsButtonLabelTerm { get; }

        // PORTED_RVA: 0x4f6b4c8
        public ReputationEventFinishedStepDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            TitleTerm = descrNode.GetString("title_term", string.Empty);
            DescriptionTerm = descrNode.GetString("description_term", string.Empty);
            BackgroundIcon = descrNode.GetString("background_icon", string.Empty);
            RewardsCountTerm = descrNode.GetString("rewards_count_term", string.Empty);
            GetRewardsButtonLabelTerm = descrNode.GetString("get_rewards_button_label_term", string.Empty);
        }
    }
}
