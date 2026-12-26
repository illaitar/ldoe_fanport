// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions.EmptyPremiumSecondaryProfitDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions
{
    public sealed class EmptyPremiumSecondaryProfitDescription : TypedDescription, IEventPremiumSecondaryProfitDescription, ITyped
    {
        public static EmptyPremiumSecondaryProfitDescription Instance { get; } = new EmptyPremiumSecondaryProfitDescription();

        // PORTED_RVA: 0x4f91ff8
        private EmptyPremiumSecondaryProfitDescription()
            : base(string.Empty, EmptyRaw.Default)
        {
        }

        // PORTED_RVA: 0x4f92070
        public ProfitLayoutState GetLayoutState(IEntity entity)
        {
            return ProfitLayoutState.SingleText;
        }
    }
}
