// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DriveATVLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.SpeechHud;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Motorcycle;
using Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DriveATVLocationActionView : LocationActionView<DriveAtvLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly DynamicTransportPhysicsController _transportPhysicsController;
        private readonly CharacterController Character;
        private readonly DynamicTransportContainer _transportContainer;
        private readonly TransportModel _transportModel;
        private readonly CameraModelView _cameraViewModel;

        // PORTED_RVA: 0x4601e74
        public DriveATVLocationActionView(GameManager manager, BattleController battleController, DriveAtvLocationAction action)
            : base(manager, battleController, action)
        {
            _transportModel = action.TransportModel;
            GeneralTransportController transportController = battleController.LocationController.ObjectsCollection.LocationTransports[_transportModel];
            _transportContainer = transportController.DynamicTransportContainer;
            _transportPhysicsController = (DynamicTransportPhysicsController)transportController.DynamicTransport.PhysicsController;
            Character = battleController.Characters[action.Character];
            Character.UseTargetChecker.Update();
            Character.UseTargetChecker.SetEnabled(false);
            action.OnUpdate += OnUpdate;
            _transportPhysicsController.OnCollision += OnEnterCollision;
            Character.CharacterContainer.Transfrom.SetParent(_transportContainer.DriverPlace);
            Character.CharacterContainer.Transfrom.localPosition = Vector3.zero;
            Character.OnDead += OnCharacterDead;
            _transportModel.Health.AmountChanged += OnHealthChanged;
            _transportModel.Fuel.AmountChanged += OnFuelChanged;
            _cameraViewModel = action.BattleContext.ManagerModelView.CameraModelView;
            _transportContainer.SoundController.Init(manager, _transportModel, _transportContainer.Transform);
            _transportContainer.SoundController.StartEngine();
            _cameraViewModel.SetDrivingAtvMode();
        }

        // PORTED_RVA: 0x46024c0
        private void OnCharacterDead(CharacterController character)
        {
            _transportPhysicsController.Rigidbody.linearDamping = 200f;
            Action.Character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x4602528
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            double limit = _transportModel.Resources["hp_broken_limit"].GetAmount();
            if (newvalue <= limit && oldvalue > limit)
            {
                BattleController.BattleUiController.Speech(
                    Character.CachedTransform,
                    NotifyHudType.Good,
                    NotifyHudPriority.Great,
                    Action.BattleContext.References.TransportViews[_transportModel.TransportDescription.Id].BreakdownPhrases.Random(),
                    2f);
            }
        }

        // PORTED_RVA: 0x4602750
        private void OnFuelChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue <= 0.0 && oldvalue > 0.0)
            {
                BattleController.BattleUiController.Speech(
                    Character.CachedTransform,
                    NotifyHudType.Good,
                    NotifyHudPriority.Great,
                    Action.BattleContext.References.TransportViews[_transportModel.TransportDescription.Id].OutOfFuelPhrases.Random(),
                    2f);
            }
        }

        // PORTED_RVA: 0x460286c
        private void OnEnterCollision(Vector3 impulse)
        {
            Character.CharacterContainer.AnimatorController.HitImpulse(impulse);
        }

        // PORTED_RVA: 0x4602898
        protected override void OnActionComplete(ILocationAction action)
        {
            _cameraViewModel.ResetCameraMode();
        }

        // PORTED_RVA: 0x46028b0
        protected void OnUpdate(double d)
        {
            Character.CharacterContainer.AnimatorController.UpdateBikeStance(_transportModel.DriveMagnitude, !_transportModel.IsBroken());
            _cameraViewModel.SetDrivingModeSpeed(_transportModel.DriveSpeedNormalized);
            Character.Model.SetPosition(_transportContainer.Transform.position);
            Character.Model.SetRotation(_transportContainer.Transform.eulerAngles);
        }

        // PORTED_RVA: 0x46029b0
        protected override void OnDispose()
        {
            base.OnDispose();
            if (_transportModel.HasFuel())
            {
                _transportContainer.SoundController.StopEngine();
            }
            _transportContainer.SoundController.Dispose();
            _cameraViewModel.ResetCameraMode();
            Character.OnDead -= OnCharacterDead;
            Action.OnUpdate -= OnUpdate;
            _transportModel.Health.AmountChanged -= OnHealthChanged;
            _transportModel.Fuel.AmountChanged -= OnFuelChanged;
            _transportPhysicsController.OnCollision -= OnEnterCollision;
        }
    }
}
