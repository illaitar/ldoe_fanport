// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TransportToCustomDestroyableObjectImpactReactionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Location.Generation.LyingObjects.Destruction;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TransportToCustomDestroyableObjectImpactReactionLocationActionView : LocationActionView<TransportToCustomDestroyableObjectImpactReactionLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4659660
        public TransportToCustomDestroyableObjectImpactReactionLocationActionView(GameManager manager, BattleController battleController, TransportToCustomDestroyableObjectImpactReactionLocationAction action)
            : base(manager, battleController, action)
        {
            Action.TargetDestroyed += OnTargetDestroyed;
        }

        // PORTED_RVA: 0x4659738
        private void OnTargetDestroyed()
        {
            ILocationObjectController viewController = BattleController.LocationController.ObjectsCollection.GetViewController<ILocationObjectController>(Action.TargetLocationObjectModel);
            if (viewController.Container is IDestroyableByTransport destroyable)
            {
                if (BattleController.BattleTransportsController.GetTransportController(Action.TransportModel).DynamicTransport.PhysicsController is DynamicTransportPhysicsController physicsController)
                {
                    DestructionData data = new DestructionData(
                        Action.TransportModel.Position,
                        physicsController.transform.forward,
                        physicsController.Rigidbody.linearVelocity,
                        Action.TransportModel.DynamicParameters.GetColliders(),
                        physicsController.Rigidbody.mass);
                    destroyable.GetDestructionEvent()?.Invoke(data);
                }
            }
        }

        // PORTED_RVA: 0x4659b00
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x4659b04
        protected override void OnDispose()
        {
            Action.TargetDestroyed -= OnTargetDestroyed;
        }
    }
}
