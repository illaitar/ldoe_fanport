// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationLastCallDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationLastCallDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6dcc4
        public string DialogId { get; }

        // PORTED_RVA: 0x4f6dccc
        public IRequirement ShowWhenPremiumActiveRequirement { get; }

        // PORTED_RVA: 0x4f6dcd4
        public string ViewedBoolFlag { get; }

        // PORTED_RVA: 0x4f6dcdc
        // PORTED_RVA: 0x4f6dce4
        public string AnalyticsCategory { get; private set; }

        // PORTED_RVA: 0x4f6d560
        public ReputationLastCallDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            DialogId = descrNode.GetString("dialog_id", string.Empty);
            ShowWhenPremiumActiveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("show_when_premium_active_requirement"));
            ViewedBoolFlag = descrNode.GetString("viewed_bool_flag", string.Empty);
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
        }
    }
}
