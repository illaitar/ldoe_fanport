// PORTED_CLASS: Assets.Core.Game.Dialogs.PrizeExchange.PrizeExchangeDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.PrizeExchange.Description;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PrizeExchange
{
    public class PrizeExchangeDialog : DialogController
    {
        public PrizeExchangeDialogContainer Container;
        private PrizeExchangeViewDescription _viewDescription;
        private IInventories _characterInventories;
        private Selection<PrizeExchangeItemViewDescription> _selection = new Selection<PrizeExchangeItemViewDescription>();
        private string _currencySprite;
        private readonly List<PrizeExchangeItemViewDescription> _activeRewards = new List<PrizeExchangeItemViewDescription>();
        private string _fullInventoryNotifyText;
        private string _successNotifyText;

        // PORTED_RVA: 0x4ed6e2c
        public override string DialogId => "prize_exchange_dialog";

        // PORTED_RVA: 0x4ed6e6c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4ed6e70
        protected override void OnShow()
        {
            _viewDescription = new PrizeExchangeViewDescription(DialogDescription.Params);
            _characterInventories = Manager.Player.Character.Inventories;
            _currencySprite = Manager.References.InventoryStackViews[_viewDescription.CurrencyStackId].Sprite;
            Container.Root.SetActive(true);
            SetupDialog();
            UpdateCurrencyAmount();
            SetupActiveRewards();
            Attach();
            _selection.Item = _activeRewards.FirstOrDefault();
        }

        // PORTED_RVA: 0x4ed7504
        private void SetupDialog()
        {
            _fullInventoryNotifyText = LocalizationManager.GetTranslation(_viewDescription.FullInventoryNotifyText);
            _successNotifyText = LocalizationManager.GetTranslation(_viewDescription.SuccessNotifyText);
            Container.BuyButtonText.text = LocalizationManager.GetTranslation(_viewDescription.BuyButtonText);
            Container.CurrencyImage.sprite = Manager.LoadManager.GetSprite(_currencySprite);
            Container.CurrencyImage.SetNativeSize();
            Container.BuyButtonImage.sprite = Manager.LoadManager.GetSprite(_currencySprite);
            Container.BuyButtonImage.SetNativeSize();
        }

        // PORTED_RVA: 0x4ed76f0
        private void UpdateCurrencyAmount()
        {
            int amount = 0;
            foreach (IInventoryStack stack in _characterInventories.GetStacksById(_viewDescription.CurrencyStackId))
            {
                amount += stack.GetAmount();
            }

            Container.CurrencyAmount.text = amount.ToString();
        }

        // PORTED_RVA: 0x4ed7ad4
        private void SetupActiveRewards()
        {
            foreach (PrizeExchangeWeeksViewDescription week in _viewDescription.Weeks)
            {
                if (Manager.References.Requirements[week.RequirementId].Requirement.Check(Manager.Player))
                {
                    _activeRewards.AddRange(week.Items);
                }
            }
        }

        // PORTED_RVA: 0x4ed80ec
        private void OnSelected(
            Selection<PrizeExchangeItemViewDescription> self,
            PrizeExchangeItemViewDescription olditem,
            PrizeExchangeItemViewDescription newitem)
        {
            if (_selection.Item == null)
            {
                return;
            }

            SetupBuyButtonInteractable();
            Container.BuyButtonPrice.text = _selection.Item.Price;
        }

        // PORTED_RVA: 0x4ed832c
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateCurrencyAmount();
            SetupBuyButtonInteractable();
        }

        // PORTED_RVA: 0x4ed8174
        private void SetupBuyButtonInteractable()
        {
            IActionDescription action = Manager.References.Actions[_selection.Item.ActionId];
            Container.BuyButton.interactable = action.Price.Check(Manager.Player);
        }

        // PORTED_RVA: 0x4ed8344
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ed835c
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ed8360
        private void OnCancelClick()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ed83cc
        private void OnBuyClick()
        {
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", Manager.Player);
            arguments.AddEntity("location", Manager.LocationsManager.Current);
            IActionDescription action = Manager.References.Actions[_selection.Item.ActionId];
            if (action.Check(Manager.Player, arguments))
            {
                action.Make(Manager.Player, arguments);
                Container.LabelNotifyController.Show(_successNotifyText);
                if (!string.IsNullOrEmpty(_viewDescription.TicketsSound))
                {
                    Manager.SoundManager.PlaySound(_viewDescription.TicketsSound);
                }
            }
            else
            {
                Container.LabelNotifyController.Show(_fullInventoryNotifyText);
            }
        }

        // PORTED_RVA: 0x4ed7dec
        private void Attach()
        {
            for (int i = 0; i < Container.Prizes.Count; i++)
            {
                PrizeExchangeItemViewDescription desc = i < _activeRewards.Count ? _activeRewards[i] : null;
                Container.Prizes[i].Init(Manager, _selection, desc);
            }

            Container.BuyButton.onClick.AddListener(OnBuyClick);
            Container.CloseButton.onClick.AddListener(OnCancelClick);
            _characterInventories.InventoryChanged += OnInventoryChanged;
            _selection.Selected += OnSelected;
        }

        // PORTED_RVA: 0x4ed88c4
        private void Detach()
        {
            _selection.Selected -= OnSelected;
            if (_characterInventories != null)
            {
                _characterInventories.InventoryChanged -= OnInventoryChanged;
            }

            Container.CloseButton.onClick.RemoveListener(OnCancelClick);
            Container.BuyButton.onClick.RemoveListener(OnBuyClick);
            for (int i = 0; i < Container.Prizes.Count; i++)
            {
                Container.Prizes[i].Dispose();
            }

            _activeRewards.Clear();
        }

        // PORTED_RVA: 0x4ed8b9c
        protected override void OnHide()
        {
            InnerDispose();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4ed8bcc
        private void InnerDispose()
        {
            Detach();
            if (Container.LabelNotifyController != null)
            {
                Container.LabelNotifyController.Dispose();
            }
        }

        // PORTED_RVA: 0x4ed8c6c
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x4ed8c70
        public PrizeExchangeDialog()
        {
        }
    }
}
