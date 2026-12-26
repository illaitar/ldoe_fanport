// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View.EmptyEventPremiumSecondaryProfitView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View
{
    public class EmptyEventPremiumSecondaryProfitView : IEventPremiumSecondaryProfitView
    {
        public static EmptyEventPremiumSecondaryProfitView Instance { get; } = new EmptyEventPremiumSecondaryProfitView(EmptyPremiumSecondaryProfitDescription.Instance);

        // PORTED_RVA: 0x4f919ac
        private EmptyEventPremiumSecondaryProfitView(EmptyPremiumSecondaryProfitDescription description)
        {
        }

        // PORTED_RVA: 0x4f919b4
        public void Draw(GameManager manager, EventPremiumCardContainer container)
        {
        }
    }
}
