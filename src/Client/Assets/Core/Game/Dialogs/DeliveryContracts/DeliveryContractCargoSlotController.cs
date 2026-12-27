// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractCargoSlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractCargoSlotController : ControllerBase, IPointerClickHandler, IEventSystemHandler
    {
        [Space]
        public Image Icon;
        [Space]
        public StateGroup StateGroup;
        [Space]
        public CustomText UnavailabilityTextLabel;
        private bool _isSlotFull;
        private IRequirement _slotAvailabilityRequirement;
        private IRequirement _requirement;
        private ISyncPriceAction _buyBoxPriceAction;
        private GameManager _manager;
        private InventoryStackView _stackView;
        private DeliveryContractsViewModel _viewModel;
        private DeliveryContractCargoSlotViewDescription _slotViewDescription;
        private DeliveryContractCargoBoxViewDescription _boxViewDescription;

        // PORTED_RVA: 0x51f3480
        public void Init(GameManager manager, DeliveryContractsViewModel viewModel, DeliveryContractCargoSlotViewDescription slotViewDescription, DeliveryContractCargoBoxViewDescription boxViewDescription)
        {
            _manager = manager;
            _viewModel = viewModel;
            _slotViewDescription = slotViewDescription;
            _boxViewDescription = boxViewDescription;
            _isSlotFull = _viewModel.Slots[_slotViewDescription.Index];
            _slotAvailabilityRequirement = _manager.References.Requirements[_slotViewDescription.AvailabilityRequirementId].Requirement;
            _requirement = _manager.References.Requirements[_boxViewDescription.RequirementId].Requirement;
            _buyBoxPriceAction = !string.IsNullOrEmpty(_slotViewDescription.BuyBoxPriceActionId)
                ? _manager.References.SyncActions[_slotViewDescription.BuyBoxPriceActionId]
                : null;
            _stackView = _manager.References.InventoryStackViews[_boxViewDescription.StackId];
            Icon.sprite = _manager.LoadManager.GetSprite(_stackView.Sprite);
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x51f3b4c
        private void OnUpdateSlots()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x51f37e8
        private void UpdateView()
        {
            if (_isSlotFull)
            {
                StateGroup.State = 4;
                return;
            }
            if (!_slotAvailabilityRequirement.Check(_manager.Player))
            {
                UnavailabilityTextLabel.text = string.Format(
                    LocalizationManager.GetTermTranslation(_slotViewDescription.UnavailabilityText, true),
                    _slotViewDescription.UnavailabilityTextQuantity);
                StateGroup.State = 3;
                return;
            }
            if (_requirement.Check(_manager.Player))
            {
                StateGroup.State = 2;
                return;
            }
            if (!_requirement.Check(_manager.Player) && _slotViewDescription.BoxIsBuyable)
            {
                StateGroup.State = 1;
                return;
            }
            StateGroup.State = 0;
        }

        // PORTED_RVA: 0x51f3b50
        public void OnPointerClick(PointerEventData eventData)
        {
            if (_isSlotFull)
            {
                return;
            }
            IEntity player = _manager.Player;
            bool hasBox = _requirement.Check(player);
            bool slotAvailable = _slotAvailabilityRequirement.Check(player);
            if (hasBox && slotAvailable)
            {
                SetBoxIntoSlot();
                return;
            }
            if (!hasBox && _slotViewDescription.BoxIsBuyable && slotAvailable && _manager.Player.ServerCommandModel.IsEmpty)
            {
                ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
                Arguments args = new Arguments();
                args.AddEntity("player", _manager.Player);
                double amount = _buyBoxPriceAction.SyncPrice.GetAmount(_manager.Player, args);
                dialog.SetText(_slotViewDescription.ConfirmPaymentDialogContentViewId, amount.ToString());
                dialog.SetResource(_buyBoxPriceAction.SyncPrice.ResourceId);
                dialog.AddOnConfirm(OnBuyPremiumCargoDialogClose);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x51f40b4
        private void SetBoxIntoSlot(int syncPriceAmount = 0)
        {
            _manager.References.Rewards[_boxViewDescription.RewardId].Reward.Award(_manager.Player);
            _isSlotFull = true;
            _viewModel.SetBox(_slotViewDescription.Index, syncPriceAmount);
            _manager.SoundManager.PlaySound("sounds_other_chest_zombie_drop_to_chopper");
        }

        // PORTED_RVA: 0x51f4294
        private void OnBuyPremiumCargoDialogClose(bool result)
        {
            if (!result || _buyBoxPriceAction == null)
            {
                return;
            }
            if (!_buyBoxPriceAction.CheckRequirement(_manager.Player) || !_buyBoxPriceAction.CheckPrice(_manager.Player))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object> { { "category", "money" } });
                return;
            }
            int syncPriceAmount = (int)_buyBoxPriceAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _buyBoxPriceAction.Make(
                _buyBoxPriceAction.Id,
                _manager.Player,
                () => OnBuyBoxCommandSuccess(syncPriceAmount),
                OnBuyBoxCommandFail);
        }

        // PORTED_RVA: 0x51f47f0
        private void OnBuyBoxCommandFail()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x51f47f4
        private void OnBuyBoxCommandSuccess(int syncPriceAmount)
        {
            UpdateView();
            IEntity player = _manager.Player;
            if (_requirement.Check(player) && _slotAvailabilityRequirement.Check(player))
            {
                SetBoxIntoSlot(syncPriceAmount);
            }
            if (_buyBoxPriceAction != null)
            {
                DeliveryContractViewDescription contract = _viewModel.ViewDescription.Contracts[_viewModel.CurrentContract];
                _manager.AnalyticsManager.CustomTrack(true, true, _buyBoxPriceAction.SyncPrice.ResourceId, "deliveries_premium", contract.Id, syncPriceAmount, _viewModel.ViewDescription.AnalyticsCategory);
            }
        }

        // PORTED_RVA: 0x51f3abc
        private void Attach()
        {
            _viewModel.SlotsChanged += OnUpdateSlots;
        }

        // PORTED_RVA: 0x51f4adc
        private void Detach()
        {
            if (_viewModel != null)
            {
                _viewModel.SlotsChanged -= OnUpdateSlots;
            }
        }

        // PORTED_RVA: 0x51f4b6c
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x51f4b70
        public DeliveryContractCargoSlotController() { }
    }
}
