// PORTED_CLASS: Assets.Core.Game.Battle.ScreenShot.ScreenShotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.ScreenShot
{
    public class ScreenShotController
    {
        private Camera _locationCamera;
        private RenderTexture _renderTexture;
        private int _resWidth;
        private int _resHeight;
        private GameManager _manager;
        private Texture2D _screenShot;

        // PORTED_RVA: 0x4a77a40
        public void Init(GameManager manager, Camera locationCamera)
        {
            _manager = manager;
            _locationCamera = locationCamera;
            var currentResolution = _manager.OutputController.CurrentResolution;
            _resWidth = currentResolution.y;
            _resHeight = currentResolution.x;
            _renderTexture = new RenderTexture(_resWidth, _resHeight, 24);
            _renderTexture.name = "ScreenShotController.Init";
        }

        // PORTED_RVA: 0x4a77b2c
        public void TakeScreenShot()
        {
            _locationCamera.targetTexture = _renderTexture;
            _locationCamera.Render();
            _locationCamera.targetTexture = null;
        }

        // PORTED_RVA: 0x4a77b74
        public Texture GetScreenShotTexture()
        {
            return _renderTexture;
        }

        // PORTED_RVA: 0x4a77b7c
        public byte[] GetScreenShotByteArray()
        {
            if (_renderTexture == null)
            {
                return new byte[0];
            }
            if (_screenShot == null)
            {
                _screenShot = new Texture2D(_resWidth, _resHeight, TextureFormat.RGB24, false);
            }
            RenderTexture.active = _renderTexture;
            _screenShot.ReadPixels(new Rect(0f, 0f, _resWidth, _resHeight), 0, 0);
            RenderTexture.active = null;
            return _screenShot.EncodeToPNG();
        }

        // PORTED_RVA: 0x4a77ce0
        public void Dispose()
        {
            _screenShot = null;
            UnityEngine.Object.Destroy(_renderTexture);
        }

        // PORTED_RVA: 0x4a77d4c
        public ScreenShotController()
        {
        }
    }
}
