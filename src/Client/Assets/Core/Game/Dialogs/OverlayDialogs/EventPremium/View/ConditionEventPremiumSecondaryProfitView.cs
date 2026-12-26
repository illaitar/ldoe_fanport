// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View.ConditionEventPremiumSecondaryProfitView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Factory;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View
{
    public class ConditionEventPremiumSecondaryProfitView : IEventPremiumSecondaryProfitView
    {
        private readonly ConditionEventPremiumSecondaryProfitDescription _description;
        private readonly IEventPremiumSecondaryProfitView _trueProfitView;
        private readonly IEventPremiumSecondaryProfitView _falseProfitView;

        // PORTED_RVA: 0x4f91544
        public ConditionEventPremiumSecondaryProfitView(ConditionEventPremiumSecondaryProfitDescription description)
        {
            _description = description;
            _trueProfitView = FactoryManager.Factory.Build<IEventPremiumSecondaryProfitView>(description.TrueProfitDescription.Type, description.TrueProfitDescription);
            _falseProfitView = FactoryManager.Factory.Build<IEventPremiumSecondaryProfitView>(description.FalseProfitDescription.Type, description.FalseProfitDescription);
        }

        // PORTED_RVA: 0x4f91798
        public void Draw(GameManager manager, EventPremiumCardContainer container)
        {
            if (_description.Requirement.Check(manager.Player, manager.Player.Context.Arguments))
            {
                _trueProfitView.Draw(manager, container);
            }
            else
            {
                _falseProfitView.Draw(manager, container);
            }
        }
    }
}
