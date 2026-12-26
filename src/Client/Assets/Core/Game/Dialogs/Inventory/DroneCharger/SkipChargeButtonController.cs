// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DroneCharger.SkipChargeButtonController
using System;
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerDrone;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.DroneCharger
{
    public class SkipChargeButtonController : ControllerBase
    {
        [SerializeField]
        private GameObject _skipButtonGO;
        [SerializeField]
        private Button _skipButton;
        [SerializeField]
        private CustomText _priceAmount;
        [SerializeField]
        private Image _currencyIcon;
        private GameManager _manager;
        private CharacterModel _character;
        private DroneChargerDialogDescription _description;
        private IInventoryCell _targetCell;
        private ISyncPriceAction _skipTimeAction;
        private int _oldPrice;
        private ConfirmDonateDialog _confirmDialog;
        private PlayerDroneModel _droneModel;

        // PORTED_RVA: 0x50ef5e4
        public void Init(GameManager manager, DroneChargerDialogDescription description, CharacterModel character, IInventoryCell targetCell)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _description = description;
            _character = character;
            _targetCell = targetCell;
            _skipTimeAction = _manager.References.SyncActions[_description.SkipSyncPriceActionId];
            _currencyIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.ServerResourceViewDescriptions[_skipTimeAction.SyncPrice.ResourceId].IconSmall);
            _oldPrice = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _priceAmount.text = _oldPrice.ToString();
            _droneModel = _manager.Player.Drone;
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x50f11d8
        private void Attach()
        {
            _skipButton.onClick.AddListener(OnSkipButtonClick);
            _character.Inventories.InventoryChanged += OnInventoryChanged;
            _character.Equip.InventoryChanged += OnInventoryChanged;
            _targetCell.Changed += OnTargetCellChanged;
            _manager.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x50f14f4
        private void Detach()
        {
            _skipButton.onClick.RemoveListener(OnSkipButtonClick);
            _character.Inventories.InventoryChanged -= OnInventoryChanged;
            _character.Equip.InventoryChanged -= OnInventoryChanged;
            _targetCell.Changed -= OnTargetCellChanged;
            _manager.ModelView.SecondsRate.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x50f1814
        private void OnSkipButtonClick()
        {
            if (!CheckSkip())
            {
                return;
            }
            _confirmDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            int amount = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _confirmDialog.SetText(_description.ConfirmSkipDialogContentId, amount.ToString());
            _confirmDialog.SetResource(_skipTimeAction.SyncPrice.ResourceId);
            _confirmDialog.AddOnConfirm(OnSkipTimeDialogClose);
            _confirmDialog.AddOnConfirm(_ => _confirmDialog = null);
            _confirmDialog.Show();
        }

        // PORTED_RVA: 0x50f1df4
        private void OnSkipTimeDialogClose(bool isUserAgree)
        {
            if (!isUserAgree)
            {
                return;
            }
            if (_skipTimeAction.CheckRequirement(_manager.Player, _manager.EntityContext.Arguments)
                && _skipTimeAction.CheckPrice(_manager.Player, _manager.EntityContext.Arguments))
            {
                if (_targetCell.Stack is IDurabilityInventoryStack stack && !_description.IsCharged(_droneModel, stack))
                {
                    _skipTimeAction.Make(_description.SkipTimerPlaceAnalytics, _manager.Player);
                }
                return;
            }
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                "shop",
                new Dictionary<string, object>
                {
                    { "category", "money" },
                    { "action", (Action)(() => OnShopHide(_manager)) }
                });
        }

        // PORTED_RVA: 0x50f21ec
        private void OnShopHide(GameManager manager)
        {
            manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("drone_charger_dialog"));
        }

        // PORTED_RVA: 0x50f22b4
        private void OnTargetCellChanged(IInventoryCell cell)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50f22b8
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50f22bc
        private void OnTick()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50f1be8
        private bool CheckSkip()
        {
            if (_targetCell.IsEmpty() || !(_targetCell.Stack is IDurabilityInventoryStack stack))
            {
                return false;
            }
            if (_description.IsCharged(_droneModel, stack))
            {
                return false;
            }
            return _skipTimeAction.CheckRequirement(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x50f1190
        private void UpdateView()
        {
            if (CheckSkip())
            {
                _skipButtonGO.SetSafeActive(true);
                UpdatePrice();
            }
            else
            {
                _skipButtonGO.SetSafeActive(false);
            }
            UpdateConfirmDialog();
        }

        // PORTED_RVA: 0x50f2484
        private void UpdateConfirmDialog()
        {
            if (!_confirmDialog)
            {
                return;
            }
            if (_targetCell.Stack is IDurabilityInventoryStack stack && !_description.IsCharged(_droneModel, stack))
            {
                int amount = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
                _confirmDialog.SetText(_description.ConfirmSkipDialogContentId, amount.ToString());
                return;
            }
            _confirmDialog.Hide();
        }

        // PORTED_RVA: 0x50f22c0
        private void UpdatePrice()
        {
            int price = (int)_skipTimeAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            if (price == _oldPrice)
            {
                return;
            }
            _oldPrice = price;
            _priceAmount.text = _oldPrice.ToString();
        }

        // PORTED_RVA: 0x50f2748
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            Detach();
            _confirmDialog = null;
        }

        // PORTED_RVA: 0x50f2780
        public SkipChargeButtonController()
        {
        }
    }
}
