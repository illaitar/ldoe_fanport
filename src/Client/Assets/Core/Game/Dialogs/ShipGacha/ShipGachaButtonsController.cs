// PORTED_CLASS: Assets.Core.Game.Dialogs.ShipGacha.ShipGachaButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Shop.ShopGacha;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ShipGacha
{
    public class ShipGachaButtonsController : ControllerBase
    {
        [SerializeField]
        private ShipGachaButtonsContainer _container;

        private GameManager _manager;
        private IServerCommandModel _commandModel;
        private IShopDotaGachaControllerProvider _dataProvider;
        private ISyncPriceAction _buyGachasAction;
        private IReward _buyGachasNextButtonReward;
        private Arguments _arguments;
        private ShipGachaDescription _viewDescription;

        // PORTED_RVA: 0x4e284dc
        // PORTED_RVA: 0x4e28578
        public event Action UserNeedMoreCoins;

        // PORTED_RVA: 0x4e28614
        // PORTED_RVA: 0x4e286b0
        public event Action NextGachaSelected;

        // PORTED_RVA: 0x4e2874c
        public void Init(
            GameManager manager,
            IShopDotaGachaControllerProvider dataProvider,
            ISyncPriceAction buyGachasAction,
            IReward buyGachasNextButtonReward,
            ShipGachaDescription viewDescription)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _commandModel = _manager.Player.ServerCommandModel;
            _dataProvider = dataProvider;
            _buyGachasAction = buyGachasAction;
            _buyGachasNextButtonReward = buyGachasNextButtonReward;
            _viewDescription = viewDescription;
            _arguments = new Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.AddEntity("character", _manager.Player.Character);
            _arguments.AddEntity("location", _manager.LocationsManager.Current);
            AddListeners();
        }

        // PORTED_RVA: 0x4e28a90
        public void UpdateView()
        {
            _container.SetButtonsPanelState(_dataProvider.Check() ? ButtonsPanelState.GachaReadyToOpen : ButtonsPanelState.ThereIsNotGachaToOpen);
            double coinsAmount = _buyGachasAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo rewardInfo = _buyGachasAction.GetRewardInfo(_manager).GetInfo().FirstOrDefault();
            _container.FillBuyGachasButtonLabels(coinsAmount, rewardInfo.Amount);
        }

        // PORTED_RVA: 0x4e28940
        private void AddListeners()
        {
            _container.OpenButton.onClick.AddListener(OnOpenButtonClick);
            _container.NextButton.onClick.AddListener(OnNextButtonClick);
            _container.BuyButton.onClick.AddListener(OnBuyButtonClick);
        }

        // PORTED_RVA: 0x4e28d5c
        private void OnOpenButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (!_dataProvider.Check())
            {
                return;
            }

            if (_dataProvider.MandatorySyncResources.Count > 0)
            {
                if (!_commandModel.IsEmpty)
                {
                    return;
                }

                ShopDotaGachaSyncResource mandatory = _dataProvider.MandatorySyncResources[0];
                GetResourceCausedByGachaCommand command = new GetResourceCausedByGachaCommand(
                    _manager.Player,
                    _dataProvider.GachaViewDescription.Id,
                    mandatory.Resource,
                    mandatory.Amount);
                _commandModel.OnFailExecuted += OnCommandFailExecuted;
                _commandModel.AddAction(command);
            }
            else
            {
                _dataProvider.AwardGachaRewards();
            }

            _container.SetButtonsPanelState(ButtonsPanelState.GachaBeganToOpen);
        }

        // PORTED_RVA: 0x4e292b4
        private void OnCommandFailExecuted()
        {
            _commandModel.OnFailExecuted -= OnCommandFailExecuted;
            _container.SetButtonsPanelState(ButtonsPanelState.GachaOpeningCompleted);
        }

        // PORTED_RVA: 0x4e293c8
        public void OnOpenAnimationCompleted()
        {
            _container.SetButtonsPanelState(ButtonsPanelState.GachaOpeningCompleted);
            _container.ShowItemsSendMessage();
        }

        // PORTED_RVA: 0x4e29404
        private void OnNextButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            _container.SetButtonsPanelState(_dataProvider.Check() ? ButtonsPanelState.GachaReadyToOpen : ButtonsPanelState.ThereIsNotGachaToOpen);
            _container.HideItemsSendMessage();
            _buyGachasNextButtonReward.Award(_manager.Player, _arguments);
            NextGachaSelected?.Invoke();
        }

        // PORTED_RVA: 0x4e295d4
        private void OnBuyButtonClick()
        {
            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            double coinsAmount = _buyGachasAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            dialog.SetText(_viewDescription.ConfirmPaymentDialogContentViewId, ((int)coinsAmount).ToString());
            dialog.SetResource(_buyGachasAction.SyncPrice.ResourceId);
            dialog.AddOnConfirm(OnConfirmDialogClosed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4e2992c
        private void OnConfirmDialogClosed(bool isUserAgree)
        {
            if (!isUserAgree)
            {
                return;
            }

            if (!_buyGachasAction.Check(_manager.Player))
            {
                UserNeedMoreCoins?.Invoke();
                return;
            }

            _manager.SoundManager.PlaySound("sounds_other_coin");
            _buyGachasAction.Make(_viewDescription.BuyGachaActionAnalyticsLabel, _manager.Player, OnBuyGachaActionFinish, OnBuyGachaActionFinish);
        }

        // PORTED_RVA: 0x4e29b80
        private void OnBuyGachaActionFinish()
        {
            _container.SetButtonsPanelState(_dataProvider.Check() ? ButtonsPanelState.GachaReadyToOpen : ButtonsPanelState.ThereIsNotGachaToOpen);
        }

        // PORTED_RVA: 0x4e29c4c
        private void RemoveListeners()
        {
            _commandModel.OnFailExecuted -= OnCommandFailExecuted;
            _container.OpenButton.onClick.RemoveListener(OnOpenButtonClick);
            _container.NextButton.onClick.RemoveListener(OnNextButtonClick);
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClick);
        }

        // PORTED_RVA: 0x4e29e5c
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _container.ResetItemsSendMessage();
            RemoveListeners();
        }

        // PORTED_RVA: 0x4e29e98
        public ShipGachaButtonsController()
        {
        }
    }
}
