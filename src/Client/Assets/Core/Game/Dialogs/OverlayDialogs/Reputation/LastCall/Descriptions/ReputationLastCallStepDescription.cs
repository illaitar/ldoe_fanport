// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions.ReputationLastCallStepDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.Descriptions
{
    public sealed class ReputationLastCallStepDescription : ReputationEventFinishedStepDescription
    {
        // PORTED_RVA: 0x4f6b92c
        public string ReputationLevelTerm { get; }

        // PORTED_RVA: 0x4f6b934
        public string GetRewardsButtonCaptionTerm { get; }

        // PORTED_RVA: 0x4f6b93c
        public PaymentDescription Payment { get; }

        // PORTED_RVA: 0x4f6b944
        public string CloseDialogTitleTerm { get; }

        // PORTED_RVA: 0x4f6b94c
        public string CloseDialogDescriptionTerm { get; }

        // PORTED_RVA: 0x4f6b954
        public string CloseDialogButtonLabelTerm { get; }

        // PORTED_RVA: 0x4f6b95c
        public IAmount VipPointsAmount { get; }

        // PORTED_RVA: 0x4f6b66c
        public ReputationLastCallStepDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ReputationLevelTerm = descrNode.GetString("reputation_level_term", string.Empty);
            GetRewardsButtonCaptionTerm = descrNode.GetString("get_rewards_button_caption_term", string.Empty);
            Payment = BuildTypedDescription<PaymentDescription>(descrNode.GetNode("payment"));
            CloseDialogTitleTerm = descrNode.GetString("close_dialog_title_term", string.Empty);
            CloseDialogDescriptionTerm = descrNode.GetString("close_dialog_description_term", string.Empty);
            CloseDialogButtonLabelTerm = descrNode.GetString("close_dialog_button_label_term", string.Empty);
            VipPointsAmount = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("vip_points_amount", 0));
        }
    }
}
