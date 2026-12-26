// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.RewardsEventPremiumSecondaryProfitDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Client.Models.DomainSpecificLanguage.Reward.RewardInfoProviders;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class RewardsEventPremiumSecondaryProfitDescription : TypedDescription, IEventPremiumSecondaryProfitDescription, ITyped
    {
        public string LabelTerm { get; }
        public IRewardsInfoProvider RewardsProvider { get; }

        // PORTED_RVA: 0x4f928bc
        public RewardsEventPremiumSecondaryProfitDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            LabelTerm = descrNode.GetString("label_term", string.Empty);
            RewardsProvider = BuildTypedDescription<IRewardsInfoProvider>(descrNode.GetNode("rewards_provider"));
        }

        // PORTED_RVA: 0x4f928b4
        public ProfitLayoutState GetLayoutState(IEntity entity)
        {
            return ProfitLayoutState.TextWithRewards;
        }
    }
}
