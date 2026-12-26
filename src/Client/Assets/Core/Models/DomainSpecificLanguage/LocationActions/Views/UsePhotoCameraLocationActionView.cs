// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UsePhotoCameraLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.CameraSystem;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Gui;
using Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UsePhotoCameraLocationActionView : LocationActionView<UsePhotoCameraLocationAction, UsePhotoCameraLocationActionViewDescription>
    {
        private readonly CameraSystemController _cameraController;
        private readonly SunLightSystem _sunLightSystem;
        private readonly LocationModel _location;
        private BlackVignetteController _blackVignetteController;
        private CharacterAnimatorController _animationController;
        private CameramanController _cameramanController;
        private BattleUiController _battleUiController;
        private ISoundUnit _fireplaceSound;
        private Vector3 _playerPosition;
        private Vector3 _playerRotation;
        private GameObject _uiGo;
        private float _shadowDistance;
        private float _cameraFow;

        // PORTED_RVA: 0x46612a8
        public UsePhotoCameraLocationActionView(GameManager manager, BattleController battleController, UsePhotoCameraLocationAction action)
            : base(manager, battleController, action)
        {
            _cameraController = battleController.CameraSystemController;
            _sunLightSystem = battleController.SunLightController;
            _location = battleController.Location;
        }

        // PORTED_RVA: 0x466136c
        protected override void OnInit()
        {
            base.OnInit();
            _battleUiController = (BattleUiController)BattleController.BattleUiController;
            IEither<bool, MiniMapRenderer> miniMapEither = _battleUiController.Container.MainUiController.TryGetUiItem<MiniMapRenderer>("mini_map_renderer");
            if (miniMapEither.IsRight)
            {
                miniMapEither.AsRight.FollowPosition = BattleController.Character.Position;
            }
            BundleLoader loader = Manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(ViewDescription.UiPhotoPrefabBundle);
            _uiGo = Object.Instantiate(prefab, _battleUiController.Container.MainUiController.transform.parent);
            _cameramanController = _uiGo.GetComponent<CameramanController>();
            _cameramanController.Init(Manager);
            _cameraController.SetCustomMove(true);
            _cameramanController.OnClose += CloseCameraUi;
            _blackVignetteController = BattleController.BattleUiController.Vignette;
            _animationController = BattleController.Characters[Action.Character].CharacterContainer.AnimatorController;
            PlayStart();
        }

        // PORTED_RVA: 0x46618ac
        private void PlayStart()
        {
            _blackVignetteController.Play(ViewDescription.VignetteDuration);
            _blackVignetteController.Finish += VignetteBlackFinish;
        }

        // PORTED_RVA: 0x4661964
        private void VignetteBlackFinish()
        {
            _blackVignetteController.Finish -= VignetteBlackFinish;
            _battleUiController.EnableUi(false);
            _cameramanController.Show();
            _playerPosition = Action.Character.Position;
            _playerRotation = Action.Character.Rotation;
            Action.Character.SetPosition(ViewDescription.PhotoPosition, true, true, true);
            Action.Character.SetRotation(ViewDescription.PhotoRotation, true);
            _cameraController.CameraTransform.position = ViewDescription.CameraPosition;
            _cameraController.CameraTransform.rotation = Quaternion.Euler(ViewDescription.CameraRotation);
            _cameraFow = _cameraController.LocationCamera.fieldOfView;
            _animationController.ActivateWeapon(false);
            _animationController.ActivateTool(false);
            _cameraController.LocationCamera.fieldOfView = ViewDescription.CameraFow;
            _location.SetTrigger(ViewDescription.PhotoTrigger, true, false);
            _shadowDistance = _sunLightSystem.ShadowDistance;
            _sunLightSystem.ShadowDistance = ViewDescription.ShadowDistance;
            _sunLightSystem.UpdateSunLightRendering();
            _blackVignetteController.PlayInvert(ViewDescription.VignetteDuration);
            _fireplaceSound = BattleController.Manager.SoundManager.PlaySound(ViewDescription.FireplaceSound);
        }

        // PORTED_RVA: 0x4661c60
        private void CloseCameraUi()
        {
            _blackVignetteController.Play(ViewDescription.VignetteDuration);
            _blackVignetteController.Finish += VignetteBlackFinishClose;
        }

        // PORTED_RVA: 0x4661d18
        private void VignetteBlackFinishClose()
        {
            _blackVignetteController.Finish -= VignetteBlackFinishClose;
            Action.ActionComplete();
            _blackVignetteController.PlayInvert(ViewDescription.VignetteDuration);
        }

        // PORTED_RVA: 0x4661de0
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.Character.SetPosition(_playerPosition, true, true, true);
            Action.Character.SetRotation(_playerRotation, true);
            _cameraController.SetCustomMove(false);
            _battleUiController.EnableUi(true);
            _cameraController.LocationCamera.fieldOfView = _cameraFow;
            _cameramanController.Hide();
            _location.SetTrigger(ViewDescription.PhotoTrigger, false, false);
            _sunLightSystem.ShadowDistance = _shadowDistance;
            _sunLightSystem.UpdateSunLightRendering();
            _animationController.ActivateWeapon(true);
            _fireplaceSound?.Stop();
        }

        // PORTED_RVA: 0x4661f80
        protected override void OnDispose()
        {
            _cameramanController.Dispose();
            if (_cameraController != null)
            {
                _cameraController.CustomRotation.Stop();
            }
            Object.Destroy(_uiGo);
            _blackVignetteController.Finish -= VignetteBlackFinish;
            _blackVignetteController.Finish -= VignetteBlackFinishClose;
            _cameramanController.OnClose -= CloseCameraUi;
            base.OnDispose();
        }
    }
}
