// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Gallery.IosGalleryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;

namespace Assets.Core.Game.PlatformDependencySystems.Gallery
{
    public class IosGalleryController : NativeGalleryController
    {
        private bool _waitingSave;

        // PORTED_RVA: 0x482a4b4
        public IosGalleryController(GameManager gameManager)
            : base(gameManager)
        {
            _waitingSave = false;
            _gameManager.IosNativeCallbacks.OnShowPermission += OnShowPermission;
            _gameManager.IosNativeCallbacks.OnOpenSettings += OnOpenSettings;
        }

        // PORTED_RVA: 0x482a6e0
        private void OnOpenSettings()
        {
            _waitingSave = true;
        }

        // PORTED_RVA: 0x482a6f4
        private void OnShowPermission()
        {
            _waitingSave = true;
        }

        // PORTED_RVA: 0x482a70c
        public override void Save(byte[] bytes, string folderName, string imageName)
        {
            _imageData = bytes;
            _folderName = folderName;
            _imageName = imageName;
            NativeGallery.Permission permission = NativeGallery.CheckPermission();
            if (permission == NativeGallery.Permission.Denied)
            {
                _waitingSave = true;
                NativeGallery.OpenSettings();
            }
            else if (permission == NativeGallery.Permission.ShouldAsk)
            {
                _waitingSave = true;
                NativeGallery.RequestPermission();
            }
            else
            {
                CallStartSave();
                NativeGallery.SaveImageToGallery(_imageData, _folderName, _imageName, CallEndSave);
            }

            PrintSaveInfo(imageName, bytes.Length);
        }

        // PORTED_RVA: 0x482a84c
        protected override void TrySaveImage()
        {
            if (!_waitingSave)
            {
                return;
            }

            _waitingSave = false;
            if (NativeGallery.CheckPermission() == NativeGallery.Permission.Granted)
            {
                CallStartSave();
                NativeGallery.SaveImageToGallery(_imageData, _folderName, _imageName, CallEndSave);
            }
        }

        // PORTED_RVA: 0x482a928
        public override void Dispose()
        {
            base.Dispose();
            _gameManager.IosNativeCallbacks.OnShowPermission -= OnShowPermission;
            _gameManager.IosNativeCallbacks.OnOpenSettings -= OnOpenSettings;
        }
    }
}
