// PORTED_CLASS: Assets.Core.Game.PlatformDependencySystems.Gallery.NativeGalleryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.PlatformDependencySystems.Gallery
{
    public abstract class NativeGalleryController : INativeGalleryController
    {
        protected string _titleOfAlert;
        protected string _messageOfAlert;
        protected string _ok;
        protected string _cancel;
        protected readonly GameManager _gameManager;
        protected byte[] _imageData;
        protected string _folderName;
        protected string _imageName;

        // PORTED_RVA: 0x482af60
        // PORTED_RVA: 0x482affc
        public event Action OnStartSave;

        // PORTED_RVA: 0x482b098
        // PORTED_RVA: 0x482b148
        public event Action<string> OnEndSave;

        // PORTED_RVA: 0x482a1f0
        protected NativeGalleryController(GameManager gameManager)
        {
            _gameManager = gameManager;
            InitLabels(gameManager);
            _gameManager.ModelView.SystemEventsModelView.OnApplicationPaused += OnApplicationUnpaused;
        }

        // PORTED_RVA: 0x482b44c
        private void OnApplicationUnpaused()
        {
            TrySaveImage();
        }

        // PORTED_RVA: 0x482b458
        protected virtual void TrySaveImage()
        {
        }

        // PORTED_RVA: 0x482b1f8
        private void InitLabels(GameManager gameManager)
        {
            var rawNode = gameManager.References.ContentViews["gallery_permissions_alert"].ParamsNode;
            _titleOfAlert = LocalizationManager.GetTranslation(rawNode.GetString("title", string.Empty));
            _messageOfAlert = LocalizationManager.GetTranslation(rawNode.GetString("message", string.Empty));
            _ok = LocalizationManager.GetTranslation(rawNode.GetString("ok_button", string.Empty));
            _cancel = LocalizationManager.GetTranslation(rawNode.GetString("cancel_button", string.Empty));
        }

        public abstract void Save(byte[] bytes, string folderName, string imageName);

        // PORTED_RVA: 0x482b45c
        protected void CallEndSave(string error)
        {
            OnEndSave?.Invoke(error);
        }

        // PORTED_RVA: 0x482a3b8
        protected void CallStartSave()
        {
            OnStartSave?.Invoke();
        }

        // PORTED_RVA: 0x482a3d4
        protected void PrintSaveInfo(string imageName, int size)
        {
        }

        // PORTED_RVA: 0x482aa10
        public virtual void Dispose()
        {
            _gameManager.ModelView.SystemEventsModelView.OnApplicationPaused -= OnApplicationUnpaused;
        }
    }
}
