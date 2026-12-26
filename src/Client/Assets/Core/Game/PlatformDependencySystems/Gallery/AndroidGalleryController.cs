// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Gallery.AndroidGalleryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;

namespace Assets.Core.Game.PlatformDependencySystems.Gallery
{
    public class AndroidGalleryController : NativeGalleryController
    {
        private string _dialogState;
        private bool _waitingSave;

        // PORTED_RVA: 0x482a1d8
        public AndroidGalleryController(GameManager gameManager)
            : base(gameManager)
        {
            _waitingSave = false;
        }

        // PORTED_RVA: 0x482a2b8
        public override void Save(byte[] bytes, string folderName, string imageName)
        {
            _imageData = bytes;
            _folderName = folderName;
            _imageName = imageName;
            CallStartSave();
            NativeGallery.SaveImageToGallery(_imageData, _folderName, _imageName, CallEndSave);
            PrintSaveInfo(imageName, bytes.Length);
        }

        // PORTED_RVA: 0x482a3d8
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
    }
}
