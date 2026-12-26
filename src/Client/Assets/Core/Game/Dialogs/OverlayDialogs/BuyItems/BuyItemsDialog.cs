// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.BuyItemsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.Descriptions;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Content;
using Assets.Core.Models.Resources;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems
{
    public class BuyItemsDialog : ModalDialogController
    {
        [Space]
        public CustomText Caption;
        public CustomText Speech;

        [Space]
        public Image Image;
        public Image CurrencyIcon;

        [Space]
        public LabelNotifyController Notify;

        [Space]
        public Button BuyButton;

        [Space]
        public CounterAnimation CurrencyCounter;

        [Space]
        public BuyItemsDialogItem[] Items;

        private IResource _resource;
        private ContentView _content;
        private BuyItemsDialogDescription _view;
        private readonly Selection<BuyItemsDialogItem> _selection = new Selection<BuyItemsDialogItem>();

        // PORTED_RVA: 0x4fa3068
        protected override void OnShow()
        {
            base.OnShow();
            string contentViewId = GetParam<string>("content_view");
            _content = _manager.References.ContentViews[contentViewId];
            _view = new BuyItemsDialogDescription(_content.ParamsNode);
            _resource = _manager.Player.Resources[_view.ResourceId];
            CurrencyCounter.From = (int)_resource.GetAmount();
            CurrencyCounter.To = CurrencyCounter.From;
            CurrencyCounter.Play(true);
            Caption.text = LocalizationManager.GetTermTranslation(_content.Name, true);
            Image.sprite = _manager.LoadManager.GetSprite(_content.Sprite);
            CurrencyIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.ResourceViewDescriptions[_view.ResourceId].IconSmall);
            int i;
            for (i = 0; i < _view.Items.Count; i++)
            {
                Items[i].Init(_manager, _selection, _view.Items[i]);
            }

            for (; i < Items.Length; i++)
            {
                Items[i].Dispose();
            }

            Attach();
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4fa3f1c
        protected override void OnHidden()
        {
            base.OnHidden();
            Detach();
            for (int i = 0; i < Items.Length; i++)
            {
                Items[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4fa416c
        private void OnBuyClick()
        {
            if (_selection.Item == null)
            {
                return;
            }

            IActionDescription action = _manager.References.Actions[_selection.Item.Description.ActionId];
            if (!action.Requirement.Check(_manager.Player))
            {
                Notify.Show(LocalizationManager.GetTermTranslation("ui.notify.inventory_is_full", true));
                if (_manager.SoundManager != null)
                {
                    _manager.SoundManager.PlaySound("sounds_interface_main_click");
                }
                return;
            }

            if (action.Check(_manager.Player))
            {
                action.Make(_manager.Player);
                _manager.SoundManager.PlaySound(_content.Sound);
                return;
            }

            if (!string.IsNullOrEmpty(_view.ShopPackId))
            {
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    ["pack_id"] = _view.ShopPackId
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
                CallBackgroundButtonClick();
            }
            else
            {
                YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                dialog.Setup(_view.CurrencyNotifyDialogId);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x4fa4698
        private void SelectionOnSelected(Selection<BuyItemsDialogItem> self, BuyItemsDialogItem oldItem, BuyItemsDialogItem newItem)
        {
            string speechTerm;
            if (newItem != null)
            {
                _manager.SoundManager.PlaySound("sounds_interface_turn_tab_click");
                speechTerm = newItem.Description.Speech;
            }
            else
            {
                speechTerm = _content.Description;
            }

            Speech.text = LocalizationManager.GetTermTranslation(speechTerm, true);
            BuyButton.interactable = newItem != null;
        }

        // PORTED_RVA: 0x4fa47d8
        private void OnResourceAmountChanged(IResource resource, double oldValue, double newValue)
        {
            CurrencyCounter.Stop();
            CurrencyCounter.From = CurrencyCounter.CurrentValue;
            CurrencyCounter.To = (int)newValue;
            CurrencyCounter.Play();
        }

        // PORTED_RVA: 0x4fa4844
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4fa3d58
        private void Attach()
        {
            BuyButton.onClick.AddListener(OnBuyClick);
            _selection.Selected += SelectionOnSelected;
            _resource.AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x4fa3f94
        private void Detach()
        {
            BuyButton.onClick.RemoveListener(OnBuyClick);
            if (_selection != null)
            {
                _selection.Selected -= SelectionOnSelected;
            }
            if (_resource != null)
            {
                _resource.AmountChanged -= OnResourceAmountChanged;
            }
        }

        // PORTED_RVA: 0x4fa484c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fa48e0
        public BuyItemsDialog()
        {
        }
    }
}
