// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.EventPremiumRewardsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class EventPremiumRewardsDescription : Description
    {
        public ILabel Label { get; }
        public IRewardsInfoProvider RewardsProvider { get; }

        // PORTED_RVA: 0x4f927a8
        public EventPremiumRewardsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Label = BuildTypedDescription<ILabel>(descrNode.GetNode("label"));
            RewardsProvider = BuildTypedDescription<IRewardsInfoProvider>(descrNode.GetNode("rewards_provider"));
        }
    }
}
