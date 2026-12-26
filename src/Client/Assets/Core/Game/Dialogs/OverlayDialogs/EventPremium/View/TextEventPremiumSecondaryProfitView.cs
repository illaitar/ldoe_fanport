// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View.TextEventPremiumSecondaryProfitView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View
{
    public class TextEventPremiumSecondaryProfitView : IEventPremiumSecondaryProfitView
    {
        private readonly TextEventPremiumSecondaryProfitDescription _description;

        // PORTED_RVA: 0x4f91ba8
        public TextEventPremiumSecondaryProfitView(TextEventPremiumSecondaryProfitDescription description)
        {
            _description = description;
        }

        // PORTED_RVA: 0x4f91bd8
        public void Draw(GameManager manager, EventPremiumCardContainer container)
        {
            container.SetProfitSecondaryText(_description.Term);
        }
    }
}
