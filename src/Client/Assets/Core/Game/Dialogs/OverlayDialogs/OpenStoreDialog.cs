// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.OpenStoreDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Content;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class OpenStoreDialog : ModalDialogController
    {
        public Button SkipButton;
        [Space]
        public Image Icon;
        public CustomText Title;
        public CustomText Description;
        public CustomText ButtonTitle;
        private IDictionary<string, object> _shopParams;

        // PORTED_RVA: 0x4f14b24
        protected override void OnInit()
        {
            SkipButton.onClick.AddListener(OnSkipClick);
        }

        // PORTED_RVA: 0x4f14bc0
        protected override void OnShow()
        {
            SetShopParams();
            SetContent();
        }

        // PORTED_RVA: 0x4f14be4
        private void SetShopParams()
        {
            _shopParams = GetParam<IDictionary<string, object>>("shop_params");
        }

        // PORTED_RVA: 0x4f14c60
        private void SetContent()
        {
            string contentId = GetParam<string>("content_view");
            ContentView contentView = _manager.References.ContentViews[contentId];
            Icon.sprite = _manager.LoadManager.GetSprite(contentView.Sprite);
            Title.text = LocalizationManager.GetTermTranslation(contentView.Name, true, 0, true, false, null, null, true);
            Description.text = LocalizationManager.GetTermTranslation(contentView.Description, true, 0, true, false, null, null, true);
            string buttonTextTerm = contentView.ParamsNode.GetString("button_text", string.Empty);
            ButtonTitle.text = LocalizationManager.GetTermTranslation(buttonTextTerm, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x4f14e78
        protected override void OnConfirmButtonClick()
        {
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", _shopParams);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4f14ef4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f14f04
        private void OnSkipClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            Hide();
        }

        // PORTED_RVA: 0x4f14f74
        public override void Dispose()
        {
            SkipButton.onClick.RemoveListener(OnSkipClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4f15010
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f150a4
        public OpenStoreDialog()
        {
        }
    }
}
