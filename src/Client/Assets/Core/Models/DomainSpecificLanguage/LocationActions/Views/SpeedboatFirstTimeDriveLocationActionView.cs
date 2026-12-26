// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SpeedboatFirstTimeDriveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Transport;
using Assets.Core.Game.Battle.Transport.Boat;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Transport;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SpeedboatFirstTimeDriveLocationActionView : StaticTransportDriveLocationActionView
    {
        private readonly int TransportOutAnimatorKey;
        private readonly BoatAnimationController _boatAnimationController;
        private readonly BoatContainer _boatContainer;
        private readonly CameraModelView _cameraModelView;

        // PORTED_RVA: 0x464eeb4
        public SpeedboatFirstTimeDriveLocationActionView(GameManager manager, BattleController battleController, StaticTransportDriveLocationAction action) : base(manager, battleController, action)
        {
            TransportOutAnimatorKey = Animator.StringToHash(ViewDescription.CharacterOutAnimatorKey);
            GeneralTransportController transportController = battleController.BattleTransportsController.GetTransportController((TransportModel)action.Target);
            _boatContainer = (BoatContainer)transportController.StaticTransportContainer;
            _boatAnimationController = (BoatAnimationController)transportController.StaticTransport.AnimationController;
            _cameraModelView = manager.ModelView.CameraModelView;
        }

        // PORTED_RVA: 0x464f1d0
        protected override void OnInit()
        {
            _characterController.CharacterContainer.Transfrom.SetParent(_boatContainer.DriverPlace, true);
            base.OnInit();
            SetCameraFollowing();
            if (Action.Description.Duration > 0f)
            {
                Action.DelayComplete += OnDelayComplete;
                return;
            }
            _boatContainer.PlayRideSfx(Action.Description.Delay);
            _boatAnimationController.AnimateDrive(TransportOutAnimatorKey);
            Manager.SoundManager.PlayMusic(ViewDescription.TransportStartSound);
        }

        // PORTED_RVA: 0x464f3e4
        private void OnDelayComplete()
        {
            _boatContainer.PlayRideSfx(Action.Description.Delay);
            _boatAnimationController.AnimateDrive(TransportOutAnimatorKey);
            Manager.SoundManager.PlayMusic(ViewDescription.TransportStartSound);
        }

        // PORTED_RVA: 0x464f388
        private void SetCameraFollowing()
        {
            _cameraModelView.SetFollowing(
                BattleController.CameraSystemController.OriginSpeedModifier * 0.15f,
                _boatContainer.DriverPlace);
        }

        // PORTED_RVA: 0x464f498
        private void ResetCameraFollowing()
        {
            _cameraModelView.ResetFollowing();
        }

        // PORTED_RVA: 0x464f4bc
        protected override void OnDispose()
        {
            base.OnDispose();
            ResetCameraFollowing();
            Action.DelayComplete -= OnDelayComplete;
        }
    }
}
