// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.PatchNote.PatchNoteDialogController
using Assets.Core.Manager;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Overlay.PatchNote
{
    public sealed class PatchNoteDialogController : IController
    {
        private const string ClickSoundId = "sounds_interface_main_click";
        private readonly GameManager _manager;
        private readonly PatchNoteDialogModel _model;
        private readonly PatchNoteDialogContainer _view;
        private bool _isDeactivated;

        // PORTED_RVA: 0x4dc7da8
        public PatchNoteDialogController(GameManager manager, PatchNoteDialogModel model, PatchNoteDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4dc9868
        public void Activate()
        {
            _view.ConfirmButton.clicked += OnConfirmButtonClick;
            _view.DevBlogButton.clicked += OnDevBlogButtonClick;
            _view.Title.text = Translate(_model.PatchNote.Title);
            _view.Description.text = Translate(_model.PatchNote.Description);
            _view.DevBlogButton.style.display = _model.PatchNote.IsDevBlogButtonShown ? DisplayStyle.Flex : DisplayStyle.None;
            LoadIllustration();
        }

        // PORTED_RVA: 0x4dc9aac
        private string Translate(string value)
        {
            return _model.PatchNote.NeedToTranslate ? LocalizationManager.GetTermTranslation(value) : value;
        }

        // PORTED_RVA: 0x4dc9b54
        private async void LoadIllustration()
        {
            if (string.IsNullOrEmpty(_model.PatchNote.ImageId))
            {
                return;
            }
            bool exists = await _manager.LoadManager.CheckSpriteExist(_model.PatchNote.ImageId);
            if (exists && !_isDeactivated)
            {
                Sprite sprite = _manager.LoadManager.GetSprite(_model.PatchNote.ImageId);
                _view.Illustration.style.backgroundImage = Background.FromSprite(sprite);
            }
        }

        // PORTED_RVA: 0x4dc9bfc
        public void Deactivate()
        {
            _isDeactivated = true;
            _view.ConfirmButton.clicked -= OnConfirmButtonClick;
            _view.DevBlogButton.clicked -= OnDevBlogButtonClick;
        }

        // PORTED_RVA: 0x4dc9cec
        private void OnDevBlogButtonClick()
        {
            _manager.AnalyticsManager.BlogButton();
            Application.OpenURL(_model.DevBlogUrl);
        }

        // PORTED_RVA: 0x4dc9d6c
        private void OnConfirmButtonClick()
        {
            PlayClickSound();
            _model.Confirm();
        }

        // PORTED_RVA: 0x4dc9d94
        private void PlayClickSound()
        {
            if (_manager.SoundManager != null)
            {
                _manager.SoundManager.PlaySound(ClickSoundId);
            }
        }
    }
}
