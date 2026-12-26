// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Gallery.StandaloneGalleryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;

namespace Assets.Core.Game.PlatformDependencySystems.Gallery
{
    public class StandaloneGalleryController : NativeGalleryController
    {
        // PORTED_RVA: 0x482b478
        public StandaloneGalleryController(GameManager gameManager)
            : base(gameManager)
        {
        }

        // PORTED_RVA: 0x482b47c
        public override void Save(byte[] bytes, string folderName, string imageName)
        {
            PrintSaveInfo(imageName, bytes.Length);
            CallStartSave();
            CallEndSave(string.Empty);
        }

        // PORTED_RVA: 0x482b4dc
        public override void Dispose()
        {
        }
    }
}
