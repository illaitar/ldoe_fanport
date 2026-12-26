// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.AnimateBikeRideIncomingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Transport;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class AnimateBikeRideIncomingLocationActionView : LocationActionView<AnimateBikeRideIncomingLocationAction, AnimateBikeRideIncomingLocationActionViewDescription>
    {
        private readonly DynamicTransportContainer _bikeContainer;

        // PORTED_RVA: 0x45e85c4
        public AnimateBikeRideIncomingLocationActionView(GameManager manager, BattleController battleController, AnimateBikeRideIncomingLocationAction action)
            : base(manager, battleController, action)
        {
            _bikeContainer = BattleController.LocationController.ObjectsCollection.LocationTransports[(TransportModel)Action.Target].DynamicTransportContainer;
        }

        // PORTED_RVA: 0x45e86a8
        protected override void OnActionComplete(ILocationAction action)
        {
            if (BattleController.IsHome)
            {
                return;
            }
            Vector3 eulerAngles = _bikeContainer.Transform.eulerAngles;
            eulerAngles.y = Quaternion.LookRotation(Action.Direction, Vector3.up).eulerAngles.y;
            _bikeContainer.Transform.eulerAngles = eulerAngles;
        }
    }
}
