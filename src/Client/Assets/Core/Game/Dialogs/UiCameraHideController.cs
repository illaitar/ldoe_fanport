// PORTED_CLASS: Assets.Core.Game.Dialogs.UiCameraHideController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class UiCameraHideController : IController
    {
        private readonly GameManager _manager;
        private Camera _camera;

        // PORTED_RVA: 0x4d4ff40
        public UiCameraHideController(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4d4ff70
        public void Activate()
        {
            Canvas canvas = _manager.GameSceneManager.CurrentScene?.SceneController?.UiController?.MainCanvas;
            if (canvas == null || canvas.renderMode != RenderMode.ScreenSpaceCamera)
            {
                return;
            }

            Camera worldCamera = canvas.worldCamera;
            if (worldCamera == null || !worldCamera.enabled)
            {
                return;
            }

            UniversalAdditionalCameraData additionalData = worldCamera.GetUniversalAdditionalCameraData();
            if (additionalData.renderType != CameraRenderType.Overlay)
            {
                return;
            }

            _camera = worldCamera;
            _camera.enabled = false;
        }

        // PORTED_RVA: 0x4d50198
        public void Deactivate()
        {
            if (_camera != null)
            {
                _camera.enabled = true;
            }

            _camera = null;
        }
    }
}
