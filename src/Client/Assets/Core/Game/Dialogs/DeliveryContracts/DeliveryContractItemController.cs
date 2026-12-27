// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Client.UI.Common.ToolTip;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractItemController
    {
        private IRequirement _contractIsNotUsedRequirement;
        private readonly GameManager _manager;
        private readonly ActionModel<string> _selection;
        private readonly DeliveryContractsViewModel _viewModel;
        private readonly DeliveryContractItemContainer _container;
        private readonly DeliveryContractViewDescription _viewDescription;
        private readonly DeliveryViewDescription _deliveryViewDescription;
        private readonly ToolTipController _rewardResourceToolTip;
        private IPayment _refreshPayment;

        // PORTED_RVA: 0x51f9f3c
        public DeliveryContractItemController(GameManager manager, DeliveryContractsViewModel viewModel, ActionModel<string> selection, DeliveryContractViewDescription viewDescription, DeliveryContractItemContainer container)
        {
            _manager = manager;
            _viewModel = viewModel;
            _container = container;
            _selection = selection;
            _viewDescription = viewDescription;
            _deliveryViewDescription = _viewModel.ViewDescription;
            _rewardResourceToolTip = new ToolTipController(_manager.ModelView.TooltipModelView, _container.RewardGuiClickController, (RectTransform)_container.RewardGuiClickController.transform);
        }

        // PORTED_RVA: 0x51fa0c0
        public void Init()
        {
            _container.Transform.gameObject.SetSafeActive(true);
            ResourceViewDescription rewardView = _manager.References.ResourceViewDescriptions[_viewDescription.RewardResourceId];
            _container.RewardIcon.sprite = _manager.LoadManager.GetSprite(rewardView.Icon);
            if (!string.IsNullOrEmpty(_viewDescription.AdditionalRewardResourceId))
            {
                ResourceViewDescription addRewardView = _manager.References.ResourceViewDescriptions[_viewDescription.AdditionalRewardResourceId];
                _container.AdditionalRewardIcon.sprite = _manager.LoadManager.GetSprite(addRewardView.Icon);
            }
            _container.DifficultyStateGroup.State = _viewDescription.Difficulty;
            _container.PremiumStateGroup.State = _viewDescription.IsPremium ? 1 : 0;
            _container.CaptionLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.Caption, true);
            _container.DescriptionLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.Description, true);
            _container.PossibleRewardsButton.gameObject.SetSafeActive(false);
            _container.RewardCounter.Label.text = _deliveryViewDescription.ShowMinMaxPossibleReputation
                ? GetRewardAmountLabel()
                : _viewDescription.RewardAmountLabel.ToString();
            _container.AdditionalRewardCounter.Label.text = _viewDescription.AdditionalRewardAmountLabel.ToString();
            _container.Icon.sprite = _manager.LoadManager.GetSprite(_viewDescription.Icon);
            _contractIsNotUsedRequirement = _manager.References.Requirements[_viewDescription.IsNotUsedRequirementId].Requirement;
            for (int i = 0; i < _viewDescription.PossibleRewards.Count; i++)
            {
                _container.PossibleRewards[i].Init(_manager, _viewDescription.PossibleRewards[i]);
            }
            InitPayment(_viewDescription.RefreshPayment);
            UpdateView();
            _rewardResourceToolTip.SetResourceInfo(_viewDescription.RewardResourceId);
            _rewardResourceToolTip.Activate();
            Attach();
        }

        // PORTED_RVA: 0x51fafd0
        private void InitPayment(PaymentDescription paymentDescription)
        {
            if (paymentDescription == null)
            {
                return;
            }
            _refreshPayment = FactoryManager.Factory.Build<IPayment>(paymentDescription.Type, _manager, paymentDescription);
            _refreshPayment.Init();
            _container.RefreshPrice.text = ((int)_refreshPayment.PriceAmount).ToString();
            _container.RefreshPriceIcon.sprite = _manager.LoadManager.GetSprite(_refreshPayment.PriceIcon);
        }

        // PORTED_RVA: 0x51fb658
        private void BuyRefresh()
        {
            if (_refreshPayment == null)
            {
                return;
            }
            if (!_refreshPayment.CheckPrice(_manager.Player))
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object> { { "category", "money" } });
                return;
            }
            if (!_refreshPayment.Check())
            {
                return;
            }
            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            int priceAmount = (int)_refreshPayment.PriceAmount;
            SyncActionPaymentDescription syncDesc = (SyncActionPaymentDescription)_viewDescription.RefreshPayment;
            dialog.SetText(_manager.References.DeliveryContractsView.ConfirmRefreshContentViewId, priceAmount.ToString());
            dialog.SetResource(syncDesc.PriceAction(_manager).SyncPrice.ResourceId);
            dialog.AddOnConfirm(OnRefreshConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x51fbb58
        private async void OnRefreshConfirm(bool result)
        {
            if (!result || _refreshPayment == null)
            {
                return;
            }
            if (_contractIsNotUsedRequirement.Check(_manager.Player))
            {
                return;
            }
            if (!_refreshPayment.Check() || !_refreshPayment.CheckPrice(_manager.Player))
            {
                return;
            }
            if (await _refreshPayment.PayAsync(null, EmptyPaymentSessionData.Instance, _manager.Player))
            {
                if (_viewDescription.RefreshPayment is SyncActionPaymentDescription syncDesc)
                {
                    SendRefreshPaymentAnalytics(syncDesc);
                }
            }
            _manager.SoundManager.PlaySound("audio_sounds_season12_genesis_token");
            UpdateView();
        }

        // PORTED_RVA: 0x51fbc10
        private void SendRefreshPaymentAnalytics(SyncActionPaymentDescription syncActionPaymentDescription)
        {
            ISyncPriceAction priceAction = syncActionPaymentDescription.PriceAction(_manager);
            double amount = priceAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            _manager.AnalyticsManager.CustomTrack(true, true, priceAction.SyncPrice.ResourceId, "deliveries_refresh", _viewDescription.Id, (int)amount, _viewModel.ViewDescription.AnalyticsCategory);
        }

        // PORTED_RVA: 0x51fa614
        private string GetRewardAmountLabel()
        {
            IReward startReward = _manager.References.Rewards[_viewDescription.StartRewardId].Reward;
            int startAmount = FactoryManager.Factory.Build<IRewardInfo>(startReward.Type, _manager, startReward)
                .GetInfo()
                .Where(info => info.Id == _viewDescription.RewardResourceId)
                .Sum(info => (int)info.Amount);
            int minSum = 0;
            int maxSum = startAmount;
            foreach (string boxId in _viewDescription.CargoAssociations)
            {
                if (boxId == _deliveryViewDescription.CargoPremiumBoxId)
                {
                    continue;
                }
                IReward boxReward = _manager.References.Rewards[_deliveryViewDescription.CargoBox[boxId].RewardId].Reward;
                int boxAmount = FactoryManager.Factory.Build<IRewardInfo>(boxReward.Type, _manager, boxReward)
                    .GetInfo()
                    .Where(info => info.Id == _viewDescription.RewardResourceId)
                    .Sum(info => (int)info.Amount);
                maxSum += boxAmount;
                if (minSum == 0 || boxAmount <= minSum)
                {
                    minSum = boxAmount;
                }
            }
            return string.Format("{0}-{1}", startAmount + minSum, maxSum);
        }

        // PORTED_RVA: 0x51fb2f8
        private void UpdateView()
        {
            bool isNotUsed = _contractIsNotUsedRequirement.Check(_manager.Player);
            bool canRefresh = _refreshPayment != null && _refreshPayment.CheckRequirement();
            int state = isNotUsed ? 1 : (canRefresh ? 0 : 2);
            _container.ButtonsStateGroup.State = state;
            _container.RewardsQuantityGroup.State = _viewDescription.AdditionalRewardAmountLabel != 0 ? 1 : 0;
            if (!isNotUsed && _deliveryViewDescription.ShowActiveContractsFirst && _viewModel.CurrentContract != _viewDescription.Id)
            {
                _container.Transform.SetAsLastSibling();
            }
            _container.RefreshButton.interactable = canRefresh;
        }

        // PORTED_RVA: 0x51fbee4
        private void OnAcceptButtonClick()
        {
            _selection.CallAction(_viewDescription.Id);
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
        }

        // PORTED_RVA: 0x51fbf70
        private void ViewModelOnStateChanged(DeliveryContractsState state)
        {
            if (state == DeliveryContractsState.Selection)
            {
                UpdateView();
            }
        }

        // PORTED_RVA: 0x51fb508
        private void Attach()
        {
            _viewModel.StateChanged += ViewModelOnStateChanged;
            _container.AcceptButton.onClick.AddListener(OnAcceptButtonClick);
            _container.RefreshButton.onClick.AddListener(BuyRefresh);
        }

        // PORTED_RVA: 0x51fc02c
        private void Detach()
        {
            _viewModel.StateChanged -= ViewModelOnStateChanged;
            _container.AcceptButton.onClick.RemoveListener(OnAcceptButtonClick);
            _container.RefreshButton.onClick.RemoveListener(BuyRefresh);
        }

        // PORTED_RVA: 0x51fc22c
        public void Dispose()
        {
            foreach (DeliveryContractPossibleRewardController reward in _container.PossibleRewards)
            {
                reward.Dispose();
            }
            _refreshPayment?.Dispose();
            _rewardResourceToolTip.Deactivate();
            _container.Transform.gameObject.SetSafeActive(false);
            Detach();
        }
    }
}
