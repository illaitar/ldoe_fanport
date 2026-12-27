// PORTED_CLASS: Assets.Core.Game.Dialogs.SuperGame.SuperGameSetup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.CameraSystem;
using Assets.Core.Game.Battle.Location.SunLight;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Location;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.SuperGame
{
    public class SuperGameSetup
    {
        private Vector3 _cemPos;
        private Vector3 _systemPos;
        private Quaternion _systemRot;
        private GraphicsQuality _currentQuality;
        private readonly GameManager _manager;
        private readonly SunLightSystem _sunLightController;
        private readonly BattleController _battleController;
        private readonly CameraSystemController _cameraController;
        private float _shadowDistance;
        private float _sunLightIntensity;
        private readonly bool _normalScreen;

        // PORTED_RVA: 0x4ddb7c8
        public SuperGameSetup(GameManager manager)
        {
            _manager = manager;
            _battleController = (BattleController)_manager.GameSceneManager.CurrentScene.SceneController;
            _sunLightController = _battleController.SunLightController;
            _cameraController = _battleController.CameraSystemController;
            _normalScreen = _manager.OutputController.AspectRatio > 1.5f;
        }

        // PORTED_RVA: 0x4ddb924
        public void Init()
        {
            _systemRot = _cameraController.Transform.rotation;
            _cameraController.Transform.rotation = Quaternion.Euler(new Vector3(55f, 180f, 0f));
            _systemPos = _cameraController.Transform.position;
            float aspectRatio = _manager.OutputController.AspectRatio;
            float t = Mathf.Clamp01((aspectRatio - 1.77f) / -0.43999994f);
            _cameraController.Transform.position = new Vector3(1000f, t * 1.05f + 0.75f, t * 0.72f + 0.58f);
            _cemPos = _cameraController.CameraTransform.localPosition;
            _cameraController.CameraTransform.localPosition = new Vector3(0f, 0f, -3.78f);
            _currentQuality = _manager.QualityChanged.Item;
            SetupSuperGame();
        }

        // PORTED_RVA: 0x4ddcc90
        private void SetupSuperGame()
        {
            _shadowDistance = _sunLightController.ShadowDistance;
            _sunLightIntensity = _sunLightController.SunLight.intensity;
            _manager.DayNightTimeManager.SetDeviceTime(false, 12f);
            _sunLightController.IsCustomShadowDistance = true;
            _sunLightController.ShadowDistance = _normalScreen ? 5f : 7.3f;
            _sunLightController.SunLight.intensity = 1f;
            _sunLightController.UpdateSunLightRendering();
            _battleController.SunLightController.SunLightSystemData = _manager.LoadManager.GetLoader(LoaderType.Other).Get<SunLightSystemData>("asset_SuperGame");
            _sunLightController.SetUiLight(false);
        }

        // PORTED_RVA: 0x4ddcddc
        private void ResetSuperGame()
        {
            _sunLightController.ShadowDistance = _shadowDistance;
            _sunLightController.SunLight.intensity = _sunLightIntensity;
            _sunLightController.UpdateSunLightRendering();
            _sunLightController.IsCustomShadowDistance = false;
            LocationViewDescription locationView = _manager.References.LocationsView[_battleController.Location.Description.Id];
            Arguments args = new Arguments(_manager.Player.Context.Arguments);
            args.Set("location", _battleController.Location);
            if (!string.IsNullOrEmpty(locationView.GetFixedSunLightSystemDataAddressables(_manager.Player, args)))
            {
                _battleController.SunLightController.UpdateFixedSunLight();
            }
            else
            {
                _battleController.SunLightController.SunLightSystemData = _manager.LoadManager.GetLoader(LoaderType.Other).Get<SunLightSystemData>(locationView.GetCustomSunLightSystemDataAddressables(_manager.Player, args));
            }
            _sunLightController.SetUiLight(true);
            _manager.DayNightTimeManager.SetDeviceTime(true, 0f);
        }

        // PORTED_RVA: 0x4ddc098
        public void Dispose()
        {
            ResetSuperGame();
            _manager.QualityChanged.Item = _currentQuality;
            _cameraController.Transform.rotation = _systemRot;
            _cameraController.Transform.localPosition = _systemPos;
            _cameraController.CameraTransform.localPosition = _cemPos;
        }
    }
}
