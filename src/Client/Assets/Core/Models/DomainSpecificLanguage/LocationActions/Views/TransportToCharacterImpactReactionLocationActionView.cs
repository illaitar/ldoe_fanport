// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TransportToCharacterImpactReactionLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.NotifyHud;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TransportToCharacterImpactReactionLocationActionView : LocationActionView<TransportToCharacterImpactReactionLocationAction, TransportToCharacterImpactReactionLocationActionViewDescription>
    {
        private readonly CharacterController _driverCharacter;
        private readonly DynamicTransportPhysicsController _physicsController;

        // PORTED_RVA: 0x4659218
        public TransportToCharacterImpactReactionLocationActionView(GameManager manager, BattleController battleController, TransportToCharacterImpactReactionLocationAction action)
            : base(manager, battleController, action)
        {
            _driverCharacter = BattleController.Characters[Action.TransportModel.Driver];
            _physicsController = BattleController.BattleTransportsController.GetTransportController(Action.TransportModel).DynamicTransport.PhysicsController as DynamicTransportPhysicsController;
        }

        // PORTED_RVA: 0x4659408
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!Action.Target.IsDead || _driverCharacter == null)
            {
                return;
            }

            if (Action.Target.Attitude == Attitude.Aggressive)
            {
                if (Random.Range(0f, 1f) <= ViewDescription.SayPhraseAfterKillProbability)
                {
                    BattleController.BattleUiController.Speech(_driverCharacter.CachedTransform, NotifyHudType.Good, NotifyHudPriority.Great, ViewDescription.KillPhrases.Random(), 2f, 2f, true);
                }

                if (_physicsController != null)
                {
                    float multiplier = (float)Action.Description.KillVelocityMultiplier.Generate(Action.TransportModel, Action.TransportModel.Context.Arguments);
                    _physicsController.ApplyImpactSlowdown(multiplier);
                }
            }
        }
    }
}
