// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.EventPremiumProfitDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class EventPremiumProfitDescription : Description
    {
        public string PrimaryDescriptionTerm { get; }
        public IEventPremiumSecondaryProfitDescription SecondaryProfit { get; }

        // PORTED_RVA: 0x4f92798
        public EventPremiumProfitDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            PrimaryDescriptionTerm = descrNode.GetString("primary_description_term", string.Empty);
            SecondaryProfit = BuildTypedDescription<IEventPremiumSecondaryProfitDescription>(descrNode.TryGetNode("secondary_profit"));
        }
    }
}
