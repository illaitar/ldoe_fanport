// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.PushBikeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class PushBikeLocationActionView : LocationActionView<PushBikeLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly DynamicMotorcyclePhysicsController _transportPhysicsController;
        private FollowObject _follow;
        private readonly CharacterController _character;
        private readonly DynamicTransportContainer _bikeContainer;
        private float _lerpSpeed;

        // PORTED_RVA: 0x46434cc
        public PushBikeLocationActionView(GameManager manager, BattleController battleController, PushBikeLocationAction action)
            : base(manager, battleController, action)
        {
            GeneralTransportController transportController = BattleController.LocationController.ObjectsCollection.LocationTransports[Action.TransportModel];
            _bikeContainer = transportController.DynamicTransportContainer;
            _transportPhysicsController = (DynamicMotorcyclePhysicsController)transportController.DynamicTransport.PhysicsController;
            _character = battleController.Characters[Action.Character];
            _character.UseTargetChecker.Update();
            _character.UseTargetChecker.SetEnabled(false);
            _character.OnDead += OnCharacterDead;
            Action.OnUpdate += OnUpdate;
            _bikeContainer.SoundController.Init(Manager, Action.TransportModel, _bikeContainer.DriverPlace);
            _bikeContainer.SoundController.PlayCurrentStateSound();
            _character.CharacterContainer.Transfrom.SetParent(_bikeContainer.LeftDriverPlace, false);
        }

        // PORTED_RVA: 0x4643860
        private void OnCharacterDead(CharacterController character)
        {
            _transportPhysicsController.Rigidbody.linearDamping = 20f;
            Action.DynamicParameters.SetParameters(0f, 0f, 0f);
        }

        // PORTED_RVA: 0x46438b8
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x46438bc
        protected void OnUpdate(double delta)
        {
            float speed = Action.NormalizedSpeedMagnitude;
            _character.Model.SetPosition(_bikeContainer.LeftDriverPlace.position, false, false, true);
            _character.Model.SetRotation(_bikeContainer.LeftDriverPlace.eulerAngles, false);
            _character.Model.ChangeSpeed(speed);
            _lerpSpeed = Mathf.Lerp(_lerpSpeed, speed, (float)delta * 7f);
            _character.CharacterContainer.AnimatorController.SetMoveSpeed(_lerpSpeed);
        }

        // PORTED_RVA: 0x46439f0
        protected override void OnDispose()
        {
            base.OnDispose();
            _bikeContainer.SoundController.Dispose();
            _character.OnDead -= OnCharacterDead;
            Action.OnUpdate -= OnUpdate;
        }
    }
}
