// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.TextEventPremiumSecondaryProfitDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class TextEventPremiumSecondaryProfitDescription : TypedDescription, IEventPremiumSecondaryProfitDescription, ITyped
    {
        public string Term { get; }

        // PORTED_RVA: 0x4f92970
        public TextEventPremiumSecondaryProfitDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Term = descrNode.GetString("term", string.Empty);
        }

        // PORTED_RVA: 0x4f92968
        public ProfitLayoutState GetLayoutState(IEntity entity)
        {
            return ProfitLayoutState.DoubleText;
        }
    }
}
