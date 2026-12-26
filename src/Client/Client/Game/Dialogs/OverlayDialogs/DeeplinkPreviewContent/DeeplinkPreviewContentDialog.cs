// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.DeeplinkPreviewContent.DeeplinkPreviewContentDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Client.Game.Dialogs.OverlayDialogs.DeeplinkPreviewContent
{
    public class DeeplinkPreviewContentDialog : ModalDialogController
    {
        private struct Config
        {
            // PORTED_RVA: 0x5125488
            public string Image { get; }

            // PORTED_RVA: 0x5125490
            public string Title { get; }

            // PORTED_RVA: 0x5125498
            public string Text { get; }

            // PORTED_RVA: 0x51254a0
            public string LockedRequirementId { get; }

            // PORTED_RVA: 0x51254a8
            public string LockedText { get; }

            // PORTED_RVA: 0x51254b0
            public string ButtonText { get; }

            // PORTED_RVA: 0x5125280
            public Config(string image, string title, string text, string lockedRequirementId, string lockedText, string buttonText)
            {
                Image = image;
                Title = title;
                Text = text;
                LockedRequirementId = lockedRequirementId;
                LockedText = lockedText;
                ButtonText = buttonText;
            }
        }

        [SerializeField]
        private DeeplinkPreviewContentDialogContainer _container;
        private Config _config;

        // PORTED_RVA: 0x5124c54
        protected override void OnInit()
        {
            OpenDialogSoundId = "sounds_new_content_window";
            Attach();
        }

        // PORTED_RVA: 0x5124d40
        protected override void OnShow()
        {
            _config = FillConfig();
            PrepareView(_config);
        }

        // PORTED_RVA: 0x5124da0
        private Config FillConfig()
        {
            return new Config(
                GetParam<string>("image"),
                GetParam<string>("title"),
                GetParam<string>("text"),
                GetParam<string>("locked_requirement"),
                GetParam<string>("locked_text"),
                GetParam<string>("button_text"));
        }

        // PORTED_RVA: 0x5124f30
        private void PrepareView(Config config)
        {
            _container.Image.sprite = _manager.LoadManager.GetSprite(config.Image);
            _container.Title.text = LocalizationManager.GetTermTranslation(config.Title);
            _container.Text.text = LocalizationManager.GetTermTranslation(config.Text);
            _container.LockedText.text = LocalizationManager.GetTermTranslation(config.LockedText);
            _container.ButtonText.Term = config.ButtonText;

            bool isLocked = !_manager.References.Requirements.TryGetValue(config.LockedRequirementId, out IRequirementContainer requirementContainer)
                || !requirementContainer.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);

            _container.LockedState.State = isLocked ? 1 : 0;
            ConfirmButton.interactable = true;
        }

        // PORTED_RVA: 0x5125310
        private void OnClickClose()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x5124ca8
        private void Attach()
        {
            _container.CloseButton.onClick.AddListener(OnClickClose);
        }

        // PORTED_RVA: 0x5125318
        private void Detach()
        {
            _container.CloseButton.onClick.RemoveListener(OnClickClose);
        }

        // PORTED_RVA: 0x51253b0
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x51253b8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x512544c
        protected override void OnDispose()
        {
            _manager.LoadManager.UnLoadBigImage(_config.Image);
            Detach();
        }

        // PORTED_RVA: 0x5125480
        public DeeplinkPreviewContentDialog()
        {
        }
    }
}
