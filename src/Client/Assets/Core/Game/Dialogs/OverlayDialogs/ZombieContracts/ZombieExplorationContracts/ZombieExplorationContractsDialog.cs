// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.ZombieExplorationContractsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.Descriptions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts
{
    public class ZombieExplorationContractsDialog : ModalDialogController
    {
        public GameObject ExplorationPanelGo;
        public GameObject BottomContainerGo;

        [Space]
        public CanvasGroup Group;

        [Space]
        public CustomText Timer;
        public CustomText Price;

        [Space]
        public Button CloseButton;
        public Button CancelButton;
        public Button RefreshButton;

        [Space]
        public ZombieExplorationPanel ZombieExploration;
        public AlphaAnimation ZombieExplorationAnimation;

        [Space]
        public ZombieContractsReputationAnimation ReputationAnimation;

        [Space]
        public ZombieContractItemContainer[] Items;

        private ISyncPriceAction _skipAction;
        private IServerCommandModel _commandModel;
        private ZombieExplorationContractsModel _contractsModel;
        private ZombieExplorationContractsDialogViewDescription _description;
        private readonly List<ZombieExplorationContractItem> _contracts = new List<ZombieExplorationContractItem>();
        private readonly Selection<ZombieExplorationContractModel> _selection = new Selection<ZombieExplorationContractModel>();

        // PORTED_RVA: 0x4f211bc
        protected override void OnShow()
        {
            base.OnShow();
            _commandModel = _manager.Player.ServerCommandModel;
            _contractsModel = _manager.Player.ZombieExplorationContracts;
            _description = new ZombieExplorationContractsDialogViewDescription(_manager.References.ContentViews["zombie_exploration_contracts_dialog"].ParamsNode);
            ReputationAnimation.Init(_manager, _description);
            _skipAction = _manager.References.SyncActions[_description.PriceActionId];
            Price.text = _skipAction.SyncPrice.GetAmount(_manager.Player).ToString(CultureInfo.InvariantCulture);
            RefreshButton.interactable = true;
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            OnSecondsRateTick();
            for (int i = 0; i < _contractsModel.ActiveContracts.Count; i++)
            {
                ZombieExplorationContractItem item = new ZombieExplorationContractItem(_manager, _description, Items[i], _selection, _contractsModel.ActiveContracts[i]);
                item.Init(_description.CountResourceId, false);
                _contracts.Add(item);
            }

            Attach();
            OnContractsModelChanged();
            foreach (ZombieExplorationContractItem contract in _contracts)
            {
                if (contract.Model.Selected)
                {
                    AnimateContracts(true, true, false);
                    ZombieExploration.Init(_manager, _description, contract.Model);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4f22778
        protected override void OnHidden()
        {
            base.OnHidden();
            Detach();
            DisposeContracts();
            ReputationAnimation.Dispose();
            ZombieExploration.Dispose();
            ZombieExplorationAnimation.Stop();
            ZombieExploration.ExploreAnimation.Stop();
        }

        // PORTED_RVA: 0x4f22b88
        private void DisposeContracts()
        {
            foreach (ZombieExplorationContractItem contract in _contracts)
            {
                contract.Dispose();
            }

            _contracts.Clear();
        }

        // PORTED_RVA: 0x4f21ef0
        private void AnimateContracts(bool forward, bool immediately, bool exploration)
        {
            foreach (ZombieExplorationContractItem contract in _contracts)
            {
                contract.Animate(forward, immediately, exploration);
            }

            BottomContainerGo.SetSafeActive(!forward);
            BackgroundButton.interactable = false;
            Group.interactable = false;
            if (exploration && !forward)
            {
                ZombieExplorationAnimation.Delay = 4f;
                ZombieExploration.AnimateExploration();
            }
            else
            {
                ZombieExplorationAnimation.Delay = 0f;
            }

            if (!forward)
            {
                ZombieExplorationAnimation.AddOnFinish(_ =>
                {
                    ExplorationPanelGo.SetSafeActive(false);
                    BackgroundButton.interactable = true;
                    Group.interactable = true;
                });
                ZombieExplorationAnimation.PlayInvert(immediately);
            }
            else
            {
                ExplorationPanelGo.SetSafeActive(true);
                ZombieExplorationAnimation.StopAndReset();
                ZombieExplorationAnimation.Delay += 0.3f;
                ZombieExplorationAnimation.AddOnFinish(_ =>
                {
                    BackgroundButton.interactable = true;
                    Group.interactable = true;
                });
                ZombieExplorationAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4f21c58
        private void OnContractsModelChanged()
        {
            ZombieExplorationContractModel selected = null;
            foreach (ZombieExplorationContractModel contract in _contractsModel.ActiveContracts)
            {
                if (contract.Selected)
                {
                    selected = contract;
                    break;
                }
            }

            foreach (ZombieExplorationContractItem contractItem in _contracts)
            {
                contractItem.UpdateContract(selected);
            }

            CancelButton.gameObject.SetSafeActive(selected != null && selected.Selected);
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f22e6c
        private void OnContractsModelExplore()
        {
            ZombieExploration.Dispose();
            AnimateContracts(false, false, true);
            _contractsModel.CancelSelected();
        }

        // PORTED_RVA: 0x4f22eb4
        private void OnContractsModelNewContracts()
        {
            _selection.Item = null;
            DisposeContracts();
            for (int i = 0; i < _contractsModel.ActiveContracts.Count; i++)
            {
                ZombieExplorationContractItem item = new ZombieExplorationContractItem(_manager, _description, Items[i], _selection, _contractsModel.ActiveContracts[i]);
                item.Init(_description.CountResourceId, true);
                _contracts.Add(item);
            }
        }

        // PORTED_RVA: 0x4f23094
        private void OnSelectionSelected(Selection<ZombieExplorationContractModel> self, ZombieExplorationContractModel oldItem, ZombieExplorationContractModel newItem)
        {
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f22db8
        private void UpdateButtons()
        {
            ZombieExplorationContractModel item = _selection.Item;
            ConfirmButton.interactable = item != null && !item.Completed && !item.Selected;
            ConfirmButton.gameObject.SetActive(item == null || !item.Selected);
        }

        // PORTED_RVA: 0x4f218a4
        private void OnSecondsRateTick()
        {
            _contractsModel.Update();
            Timer.text = TextHelper.ParsTimeWithoutSeconds(_contractsModel.ResetTs - _manager.TsNow.Now);
        }

        // PORTED_RVA: 0x4f23098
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

        // PORTED_RVA: 0x4f2349c
        private void OnActionExecuted()
        {
            _commandModel.OnExecuted -= OnActionExecuted;
            RefreshButton.interactable = true;
        }

        // PORTED_RVA: 0x4f235a4
        protected override void OnConfirmButtonClick()
        {
            PlayClickSound();
            ZombieExplorationContractModel item = _selection.Item;
            if (item == null || item.Completed || item.Selected)
            {
                return;
            }

            _contractsModel.SelectContract(item);
            ZombieExploration.Init(_manager, _description, _selection.Item);
            AnimateContracts(true, false, false);
            _selection.Item = null;
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f23688
        private void OnCancelButtonClick()
        {
            PlayClickSound();
            AnimateContracts(false, false, false);
            _contractsModel.CancelSelected();
            ZombieExploration.Dispose();
        }

        // PORTED_RVA: 0x4f236d8
        private void OnCloseButtonClick()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f236e8
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f219c4
        private void Attach()
        {
            CloseButton.onClick.AddListener(OnCloseButtonClick);
            RefreshButton.onClick.AddListener(OnRefreshButtonClick);
            CancelButton.onClick.AddListener(OnCancelButtonClick);
            _contractsModel.Changed += OnContractsModelChanged;
            _contractsModel.Explore += OnContractsModelExplore;
            _contractsModel.NewContracts += OnContractsModelNewContracts;
            _selection.Selected += OnSelectionSelected;
        }

        // PORTED_RVA: 0x4f227f0
        private void Detach()
        {
            CloseButton.onClick.RemoveListener(OnCloseButtonClick);
            RefreshButton.onClick.RemoveListener(OnRefreshButtonClick);
            CancelButton.onClick.RemoveListener(OnCancelButtonClick);
            if (_contractsModel != null)
            {
                _contractsModel.Changed -= OnContractsModelChanged;
                _contractsModel.Explore -= OnContractsModelExplore;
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

        // PORTED_RVA: 0x4f236f8
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f2378c
        public ZombieExplorationContractsDialog()
        {
        }
    }
}
