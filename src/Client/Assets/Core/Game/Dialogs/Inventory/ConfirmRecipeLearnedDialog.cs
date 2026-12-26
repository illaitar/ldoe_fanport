// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmRecipeLearnedDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmRecipeLearnedDialog : ModalDialogController
    {
        public Action<bool> OnClose;

        [Space]
        public Localize HeaderText;
        public CustomText ItemName;
        public Localize ItemNameLocalize;
        public CustomText ItemDescription;
        public GameObject ItemDescriptionGo;
        public Image ItemBackground;

        [Space]
        public Image Icon;
        private InventoryStackView _stackViewDescription;

        // PORTED_RVA: 0x502d784
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x502d788
        protected override void OnConfirmButtonClick()
        {
            OnClose?.Invoke(true);
            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x502d7bc
        protected override void OnBackgroundButtonClick()
        {
            OnClose?.Invoke(false);
            base.OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502d7f0
        protected override void OnShow()
        {
            base.OnShow();
            _manager.SoundManager.PlaySound("sounds/interface/blueprint_study");
        }

        // PORTED_RVA: 0x502d858
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x502d868
        public void SetRecipe(string headerTerm, string stackId, bool showDescription = true, bool showItemBackGround = true)
        {
            HeaderText.Term = headerTerm;
            _stackViewDescription = _manager.References.InventoryStackViews[stackId];
            Icon.sprite = _manager.LoadManager.GetSprite(_stackViewDescription.Sprite);
            Icon.SetNativeSize();
            ItemNameLocalize.Term = _stackViewDescription.Name;
            ItemDescriptionGo.SetSafeActive(showDescription);
            ItemBackground.enabled = showItemBackGround;
        }

        // PORTED_RVA: 0x502d9a8
        protected override void Localize()
        {
            ItemDescription.text = string.Format(ItemDescription.text, LocalizationManager.GetTermTranslation(_stackViewDescription.Name));
        }

        // PORTED_RVA: 0x502da60
        public override void Dispose()
        {
            OnClose = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x502da84
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x502db18
        public ConfirmRecipeLearnedDialog()
        {
        }
    }
}
