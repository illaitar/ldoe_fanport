// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PlayerDriverLeaveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PlayerDriverLeaveLocationActionView : LocationActionView<PlayerDriverLeaveLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x46415d0
        public PlayerDriverLeaveLocationActionView(GameManager manager, BattleController battleController, PlayerDriverLeaveLocationAction action)
            : base(manager, battleController, action)
        {
            GeneralTransportController transportController = battleController.LocationController.ObjectsCollection.LocationTransports[Action.Transport];
            transportController.DynamicTransportContainer.Rigidbody.linearDamping = 20f;
            transportController.DynamicTransportContainer.Rigidbody.angularDamping = 20f;
        }

        // PORTED_RVA: 0x46416d4
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
