// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TransportToResourceImpactReactionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TransportToResourceImpactReactionLocationActionView : LocationActionView<TransportToResourceImpactReactionLocationAction, TransportToResourceImpactReactionLocationActionViewDescription>
    {
        private CharacterController Character;

        // PORTED_RVA: 0x4659b94
        public TransportToResourceImpactReactionLocationActionView(GameManager manager, BattleController battleController, TransportToResourceImpactReactionLocationAction action)
            : base(manager, battleController, action)
        {
            Character = BattleController.Characters[Action.TransportModel.Driver];
        }

        // PORTED_RVA: 0x4659cb8
        protected override void OnInit()
        {
            if (Action.Damage < Action.Resource.Amount)
            {
                return;
            }

            if (BattleController.LocationController.ObjectsCollection.LocationResources.TryGetValue(Action.Resource, out LocationResourceController resourceController))
            {
                Vector3 fallDirection = (resourceController.Container.ResourceTransform.position - Character.transform.position).normalized;
                resourceController.SetFallInfo(fallDirection, ViewDescription.ImpulseToResource);
            }
        }

        // PORTED_RVA: 0x4659ea8
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.Resource.Amount > 0 || Character == null)
            {
                return;
            }

            if (BattleController.BattleTransportsController.GetTransportController(Action.TransportModel).DynamicTransport.PhysicsController is DynamicTransportPhysicsController physicsController)
            {
                float multiplier = (float)Action.Description.KillVelocityMultiplier.Generate(Action.TransportModel, Action.TransportModel.Context.Arguments);
                physicsController.ApplyImpactSlowdown(multiplier);
            }
        }
    }
}
