// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.GoToShopDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Content;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class GoToShopDialog : ModalDialogController
    {
        public Button SkipButton;

        [Space]
        public string ShopTabKey;

        [Space]
        public Image Icon;
        public CustomText Title;
        public CustomText Description;
        public CustomText ButtonTitle;

        // PORTED_RVA: 0x4f1160c
        protected override void OnInit()
        {
            SkipButton.onClick.AddListener(OnSkipClick);
        }

        // PORTED_RVA: 0x4f116a8
        private void OnSkipClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            Hide();
        }

        // PORTED_RVA: 0x4f11718
        public void SetContent(string contentView)
        {
            ContentView view = _manager.References.ContentViews[contentView];
            Icon.sprite = _manager.LoadManager.GetSprite(view.Sprite);
            Title.text = LocalizationManager.GetTermTranslation(view.Name, true);
            Description.text = LocalizationManager.GetTermTranslation(view.Description, true);
            ButtonTitle.text = LocalizationManager.GetTermTranslation(view.ParamsNode.GetString("button_text", string.Empty), true);
        }

        // PORTED_RVA: 0x4f118f0
        protected override void OnConfirmButtonClick()
        {
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                "shop",
                new Dictionary<string, object> { { "category", ShopTabKey } });
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4f119ec
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f119fc
        public override void Dispose()
        {
            SkipButton.onClick.RemoveListener(OnSkipClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4f11a98
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }
    }
}
