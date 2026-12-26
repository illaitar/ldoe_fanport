// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.ZombieCatchingContractsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.ZombieContracts.ZombieCatchingContracts;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts
{
    public class ZombieCatchingContractsDialog : ModalDialogController
    {
        [Space]
        public CustomText Timer;
        public CustomText Price;

        [Space]
        public Button CloseButton;
        public Button CancelButton;
        public Button RefreshButton;

        [Space]
        public ZombieContractsReputationAnimation ReputationAnimation;

        [Space]
        public ZombieContractItemContainer[] Items;

        private ISyncPriceAction _skipAction;
        private IServerCommandModel _commandModel;
        private ZombieCatchingContractsModel _contractsModel;
        private ZombieCatchingContractsDialogViewDescription _description;
        private readonly List<ZombieCatchingContractItem> _contracts = new List<ZombieCatchingContractItem>();
        private readonly Selection<ZombieCatchingContractModel> _selection = new Selection<ZombieCatchingContractModel>();

        // PORTED_RVA: 0x4f25360
        protected override void OnShow()
        {
            base.OnShow();
            _commandModel = _manager.Player.ServerCommandModel;
            _contractsModel = _manager.Player.ZombieCatchingContracts;
            _description = new ZombieCatchingContractsDialogViewDescription(_manager.References.ContentViews["zombie_catching_contracts_dialog"].ParamsNode);
            ReputationAnimation.Init(_manager, _description);
            _skipAction = _manager.References.SyncActions[_description.PriceActionId];
            Price.text = _skipAction.SyncPrice.GetAmount(_manager.Player).ToString(CultureInfo.InvariantCulture);
            RefreshButton.interactable = true;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            OnSecondsRateTick();
            for (int i = 0; i < _contractsModel.ActiveContracts.Count; i++)
            {
                ZombieCatchingContractItem item = new ZombieCatchingContractItem(_manager, _description, Items[i], _selection, _contractsModel.ActiveContracts[i]);
                item.Init(_description.CountResourceId, false);
                _contracts.Add(item);
            }

            Attach();
            OnContractsModelChanged();
            ZombieCatchingContractModel selected = null;
            foreach (ZombieCatchingContractItem contract in _contracts)
            {
                if (contract.Model.Selected)
                {
                    selected = contract.Model;
                    break;
                }
            }

            _selection.Item = selected;
        }

        // PORTED_RVA: 0x4f25f74
        protected override void OnHidden()
        {
            base.OnHidden();
            Detach();
            DisposeContracts();
            ReputationAnimation.Dispose();
        }

        // PORTED_RVA: 0x4f26300
        private void DisposeContracts()
        {
            foreach (ZombieCatchingContractItem contract in _contracts)
            {
                contract.Dispose();
            }

            _contracts.Clear();
        }

        // PORTED_RVA: 0x4f25d14
        private void OnContractsModelChanged()
        {
            ZombieCatchingContractModel selected = null;
            foreach (ZombieCatchingContractModel contract in _contractsModel.ActiveContracts)
            {
                if (contract.Selected)
                {
                    selected = contract;
                    break;
                }
            }

            foreach (ZombieCatchingContractItem contractItem in _contracts)
            {
                contractItem.UpdateContract(selected);
            }

            UpdateButtons();
        }

        // PORTED_RVA: 0x4f26564
        private void OnContractsModelNewContracts()
        {
            _selection.Item = null;
            DisposeContracts();
            for (int i = 0; i < _contractsModel.ActiveContracts.Count; i++)
            {
                ZombieCatchingContractItem item = new ZombieCatchingContractItem(_manager, _description, Items[i], _selection, _contractsModel.ActiveContracts[i]);
                item.Init(_description.CountResourceId, true);
                _contracts.Add(item);
            }
        }

        // PORTED_RVA: 0x4f26744
        private void OnSelectionSelected(Selection<ZombieCatchingContractModel> self, ZombieCatchingContractModel oldItem, ZombieCatchingContractModel newItem)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f26474
        private void UpdateButtons()
        {
            ZombieCatchingContractModel item = _selection.Item;
            ConfirmButton.interactable = item != null && !item.Completed && !item.Selected;
            ConfirmButton.gameObject.SetSafeActive(item == null || !item.Selected);
            CancelButton.gameObject.SetActive(item != null && item.Selected);
        }

        // PORTED_RVA: 0x4f259a8
        private void OnSecondsRateTick()
        {
            _contractsModel.Update();
            Timer.text = TextHelper.ParsTimeWithoutSeconds(_contractsModel.ResetTs - _manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4f26748
        private void OnRefreshButtonClick()
        {
            RefreshButton.interactable = false;
            if (!_skipAction.Check(_manager.Player))
            {
                if (_skipAction.CheckPrice(_manager.Player))
                {
                    return;
                }

                PlayClickSound();
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object>
                {
                    { "category", "money" },
                });
                if (IsShow)
                {
                    Hide();
                }
            }
            else
            {
                _commandModel.OnExecuted += OnActionExecuted;
                _skipAction.Make("refresh_zombie_catching_contracts", _manager.Player);
                _manager.SoundManager.PlaySound("sounds/slot/car_turn_coin");
            }
        }

        // PORTED_RVA: 0x4f26b4c
        private void OnActionExecuted()
        {
            _commandModel.OnExecuted -= OnActionExecuted;
            RefreshButton.interactable = true;
        }

        // PORTED_RVA: 0x4f26c54
        protected override void OnConfirmButtonClick()
        {
            PlayClickSound();
            ZombieCatchingContractModel item = _selection.Item;
            if (item == null || item.Completed || item.Selected)
            {
                return;
            }

            _contractsModel.SelectContract(item);
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f26cdc
        private void OnCancelButtonClick()
        {
            PlayClickSound();
            _contractsModel.CancelSelected();
        }

        // PORTED_RVA: 0x4f26d04
        private void OnCloseButtonClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f26d14
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f25ac8
        private void Attach()
        {
            CloseButton.onClick.AddListener(OnCloseButtonClick);
            RefreshButton.onClick.AddListener(OnRefreshButtonClick);
            CancelButton.onClick.AddListener(OnCancelButtonClick);
            _contractsModel.Changed += OnContractsModelChanged;
            _contractsModel.NewContracts += OnContractsModelNewContracts;
            _selection.Selected += OnSelectionSelected;
        }

        // PORTED_RVA: 0x4f25fb0
        private void Detach()
        {
            CloseButton.onClick.RemoveListener(OnCloseButtonClick);
            RefreshButton.onClick.RemoveListener(OnRefreshButtonClick);
            CancelButton.onClick.RemoveListener(OnCancelButtonClick);
            if (_contractsModel != null)
            {
                _contractsModel.Changed -= OnContractsModelChanged;
                _contractsModel.NewContracts -= OnContractsModelNewContracts;
            }

            if (_selection != null)
            {
                _selection.Selected -= OnSelectionSelected;
            }

            if (_commandModel != null)
            {
                _commandModel.OnExecuted -= OnActionExecuted;
            }

            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4f26d24
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f26db8
        public ZombieCatchingContractsDialog()
        {
        }
    }
}
