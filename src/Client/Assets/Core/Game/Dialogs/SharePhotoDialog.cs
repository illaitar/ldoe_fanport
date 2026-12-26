// PORTED_CLASS: Assets.Core.Game.Dialogs.SharePhotoDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle.ScreenShot;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.PlatformDependencySystems.Gallery;
using Assets.Core.Game.PlatformDependencySystems.Sharing;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class SharePhotoDialog : OkNotifyDialog
    {
        [SerializeField]
        private RawImage _photoPlacer;
        [SerializeField]
        private RectTransform _photoPlacerTransform;
        [SerializeField]
        private LayoutElement _photoPlacerLayout;
        [SerializeField]
        private Button _closeButton;
        [SerializeField]
        private Button _saveButton;
        [SerializeField]
        private LabelNotifyController _notify;
        [SerializeField]
        private CustomText _notifyLabel;
        private ScreenShotController _screenShotController;
        private Coroutine _waitingChangePermissionCoroutine;
        private ISocialSharing _socialSharing;
        private INativeGalleryController _galleryController;

        // PORTED_RVA: 0x4d34ef0
        public void Setup(ScreenShotController screenShotController)
        {
            _screenShotController = screenShotController;
            Texture screenShotTexture = _screenShotController.GetScreenShotTexture();
            _photoPlacer.texture = screenShotTexture;
            _photoPlacerLayout.preferredHeight = (float)screenShotTexture.height / (float)screenShotTexture.width * _photoPlacerTransform.rect.width;
            _saveButton.interactable = true;
        }

        // PORTED_RVA: 0x4d35004
        protected override void OnInit()
        {
            base.OnInit();
            _closeButton.onClick.AddListener(OnBackgroundButtonClick);
            _saveButton.onClick.AddListener(OnSaveClick);
        }

        // PORTED_RVA: 0x4d350e8
        protected override void OnShow()
        {
            _socialSharing = new AndroidSharing();
            _galleryController = new AndroidGalleryController(_manager);
            _galleryController.OnEndSave += OnEndSave;
            _galleryController.OnStartSave += OnStartSave;
        }

        // PORTED_RVA: 0x4d35304
        protected override void OnHide()
        {
            if (_galleryController != null)
            {
                _galleryController.OnEndSave -= OnEndSave;
                _galleryController.OnStartSave -= OnStartSave;
                _galleryController.Dispose();
                _galleryController = null;
            }
            _socialSharing = null;
        }

        // PORTED_RVA: 0x4d35530
        private void OnStartSave()
        {
            _saveButton.interactable = false;
        }

        // PORTED_RVA: 0x4d3554c
        private void OnEndSave(string error)
        {
            _saveButton.interactable = true;
            if (string.IsNullOrEmpty(error))
            {
                _notify.Show(LocalizationManager.GetTermTranslation("ui_share_photo_dialog_saved"));
                _notifyLabel.color = Color.white;
            }
            else
            {
                _notify.Show(LocalizationManager.GetTermTranslation("ui_share_photo_dialog_save_error"));
                _notifyLabel.color = new Color(1f, 0.4f, 0.4f, 1f);
            }
        }

        // PORTED_RVA: 0x4d356bc
        private void OnSaveClick()
        {
            if (IsShow)
            {
                PlayClickSound();
                SavePhoto();
            }
        }

        // PORTED_RVA: 0x4d358bc
        protected override void OnConfirmButtonClick()
        {
            if (IsShow)
            {
                PlayClickSound();
                SharePhoto();
            }
        }

        // PORTED_RVA: 0x4d358e4
        private void SharePhoto()
        {
            byte[] screenShotByteArray = _screenShotController.GetScreenShotByteArray();
            var content = _manager.References.ContentViews["share"].ParamsNode;
            string termTranslation = LocalizationManager.GetTermTranslation(content.GetString("title", ""));
            string translation = LocalizationManager.GetTranslation(content.GetString("text", ""));
            _manager.AnalyticsManager.ShareButton();
            _socialSharing.Share(termTranslation, translation, screenShotByteArray);
            StartCoroutine(GCHelper.Collect());
        }

        // PORTED_RVA: 0x4d356e4
        private void SavePhoto()
        {
            byte[] screenShotByteArray = _screenShotController.GetScreenShotByteArray();
            var content = _manager.References.ContentViews["screenshot"].ParamsNode;
            string folderName = content.GetString("folder", "");
            string fileName = content.GetString("name", "");
            _galleryController.Save(screenShotByteArray, folderName, fileName);
            StartCoroutine(GCHelper.Collect());
        }

        // PORTED_RVA: 0x4d35b58
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4d35b60
        protected override void OnHidden()
        {
            base.OnHidden();
            _screenShotController.Dispose();
            _screenShotController = null;
            _photoPlacer.texture = null;
        }

        // PORTED_RVA: 0x4d35bac
        public override void Dispose()
        {
            base.Dispose();
            _screenShotController = null;
            _photoPlacer.texture = null;
            _closeButton.onClick.RemoveListener(OnBackgroundButtonClick);
            _saveButton.onClick.RemoveListener(OnSaveClick);
            _notify.Dispose();
        }

        // PORTED_RVA: 0x4d35cc8
        public SharePhotoDialog()
        {
        }
    }
}
