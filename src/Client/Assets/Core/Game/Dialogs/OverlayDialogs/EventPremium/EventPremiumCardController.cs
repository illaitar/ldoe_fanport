// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.EventPremiumCardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions;
using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.View;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.PackLogic;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Packs.Logic;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.Shop.Model;
using Assets.Core.Factory;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium
{
    public sealed class EventPremiumCardController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly EventPremiumCardContainer _container;
        private readonly EventPremiumCardDescription _description;
        private readonly IPayment _payment;
        private readonly ShopPackViewDescription _shopPackViewDescription;
        private readonly ShopPacksLogicSupervisor _logicSupervisor;
        private readonly string _premiumCardRewardsGroupId;
        private readonly IShopPackModel _shopPackModel;
        private IList<RewardCell> _rewardCells;

        // PORTED_RVA: 0x4f8e5ac
        // PORTED_RVA: 0x4f8e5bc
        public event PaymentCompleteHandler PaymentComplete;

        // PORTED_RVA: 0x4f8e5dc
        public EventPremiumCardController(
            GameManager manager,
            EventPremiumCardContainer container,
            EventPremiumCardDescription description,
            IPayment payment,
            ShopPackViewDescription shopPackViewDescription,
            string premiumCardRewardsGroupId)
        {
            _manager = manager;
            _container = container;
            _description = description;
            _payment = payment;
            _shopPackViewDescription = shopPackViewDescription;
            _shopPackModel = _manager.Player.ShopModel.GetPackModel<DefaultShopPackModel>(_shopPackViewDescription.Id);
            IDictionary<string, ShopPackLogicViewDescription> logics = _description.GetLogicsFromPack
                ? _shopPackViewDescription.Logics
                : _description.Logics;
            _logicSupervisor = new ShopPacksLogicSupervisor(_manager, logics, _container, _shopPackModel);
            _premiumCardRewardsGroupId = premiumCardRewardsGroupId;
        }

        // PORTED_RVA: 0x4f8e778
        protected override void OnActivate()
        {
            InitPrice();
            InitLogicSupervisor();
            if (_description.ShowVipPoints)
            {
                ShopUtility.UpdateVipPoints(_payment, _container);
            }

            InitView();
            Attach();
        }

        // PORTED_RVA: 0x4f8ea30
        private void Attach()
        {
            _container.BuyButton.onClick.AddListener(OnBuyButtonClicked);
            _payment.Complete += CallPaymentComplete;
        }

        // PORTED_RVA: 0x4f8e938
        private void InitLogicSupervisor()
        {
            _logicSupervisor.OnStateChanged += OnLogicsSupervisorStateChanged;
            _logicSupervisor.Init();
        }

        // PORTED_RVA: 0x4f8e7c8
        private void InitPrice()
        {
            if (_payment.PriceReady)
            {
                SetPrice(_payment);
            }
            else
            {
                _payment.OnPriceReady += OnPriceReady;
            }
        }

        // PORTED_RVA: 0x4f8eecc
        private void OnPriceReady(IPayment payment)
        {
            _payment.OnPriceReady -= OnPriceReady;
            SetPrice(payment);
        }

        // PORTED_RVA: 0x4f8eb90
        private void SetPrice(IPayment payment)
        {
            _container.SetBuyButtonInteractable(payment.Check());
            if (_shopPackViewDescription is ShopPackWithPriceStatesViewDescription priceStatesView && priceStatesView.PriceMultiplier > 1f)
            {
                string oldPrice = _payment.FormatPrice(_payment.PriceAmount * priceStatesView.PriceMultiplier);
                _container.SetPrice(_payment.FormatPrice(), oldPrice);
                _container.SetProfit(_shopPackViewDescription.Profit);
            }
            else
            {
                _container.SetPrice(_payment.FormatPrice());
                _container.HideProfit();
            }
        }

        // PORTED_RVA: 0x4f8efd0
        private void OnLogicsSupervisorStateChanged(IShopPackLogic logic)
        {
            _container.BuyButton.interactable = _payment.Check();
        }

        // PORTED_RVA: 0x4f8f094
        private void OnBuyButtonClicked()
        {
            if (_payment.CheckPrice(_manager.Player))
            {
                ShopPackPaymentSessionData sessionData = new ShopPackPaymentSessionData(_shopPackModel);
                PaymentsManagerModel paymentsModel = _manager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel");
                paymentsModel.PaymentSession.Dispose();
                paymentsModel.PaymentSession.RegisterSession(sessionData);
                _payment.Pay();
                return;
            }

            ShopUtility.ShowBuyCoinsDialog(_manager, _payment.PriceAmount);
        }

        // PORTED_RVA: 0x4f8f254
        private void CallPaymentComplete(string actionId)
        {
            PaymentComplete?.Invoke(actionId);
        }

        // PORTED_RVA: 0x4f8e9d8
        private void InitView()
        {
            _container.SetTitle(_description.TitleTerm);
            InitProfit();
            InitRewards();
            _container.SetDivideRewardsByAvailabilityState(_description.AdditionalRewards != null);
        }

        // PORTED_RVA: 0x4f8f270
        private void InitProfit()
        {
            (ProfitVisibilityState visibilityState, ProfitLayoutState layoutState) = _description.GetProfitStates(_manager.Player);
            _container.SetProfit(visibilityState, layoutState);
            if (_description.Profit == null)
            {
                return;
            }

            _container.SetProfitPrimaryText(_description.Profit.PrimaryDescriptionTerm);
            FactoryManager.Factory.Build<IEventPremiumSecondaryProfitView>(_description.Profit.SecondaryProfit.Type, _description.Profit.SecondaryProfit).Draw(_manager, _container);
        }

        // PORTED_RVA: 0x4f8f4d8
        private void InitRewards()
        {
            _container.SetRewardsVisibilityState(_description.Rewards == null ? RewardsVisibilityState.Disabled : RewardsVisibilityState.Enabled);
            if (_description.Rewards == null)
            {
                return;
            }

            string label = _description.Rewards.Label.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            IEnumerable<SingleRewardInfo> rewardInfos = _description.Rewards.RewardsProvider.GetRewards(_manager, _premiumCardRewardsGroupId);
            Left<string, GameObject> prefabInfo = new Left<string, GameObject>("prefab_EventPremiumRewardCell");
            if (_description.AdditionalRewards == null)
            {
                _container.SetRewardsLabel(label);
                _rewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(_manager, rewardInfos, _container.RewardsRoot, prefabInfo);
                return;
            }

            List<SingleRewardInfo> additionalRewards = _description.AdditionalRewards.RewardsProvider.GetRewards(_manager, _premiumCardRewardsGroupId).ToList();
            _rewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(_manager, rewardInfos, _container.AvailableRewardsRoot, prefabInfo);
            _container.SetUnavailableRewardsState(additionalRewards.Count > 0);
            if (additionalRewards.Count <= 0)
            {
                return;
            }

            IList<RewardCell> additionalCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(_manager, additionalRewards, _container.UnavailableRewardsRoot, prefabInfo);
            _rewardCells.AddRange(additionalCells);
        }

        // PORTED_RVA: 0x4f8fa5c
        public void Update()
        {
            _logicSupervisor.Update();
        }

        // PORTED_RVA: 0x4f8fa74
        private void DisposePrice()
        {
            _payment.OnPriceReady -= OnPriceReady;
        }

        // PORTED_RVA: 0x4f8fbcc
        private void DisposeLogicSupervisor()
        {
            _logicSupervisor.OnStateChanged -= OnLogicsSupervisorStateChanged;
            _logicSupervisor.Dispose();
        }

        // PORTED_RVA: 0x4f8fc6c
        private void DisposeRewardCells()
        {
            foreach (RewardCell profitCell in _container.ProfitRewardCells)
            {
                profitCell.Dispose();
            }

            if (_rewardCells != null)
            {
                foreach (RewardCell rewardCell in _rewardCells)
                {
                    rewardCell.Dispose();
                    Object.Destroy(rewardCell.gameObject);
                }

                _rewardCells.Clear();
            }
        }

        // PORTED_RVA: 0x4f901ec
        private void Detach()
        {
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClicked);
            _payment.Complete -= CallPaymentComplete;
        }

        // PORTED_RVA: 0x4f9034c
        protected override void OnDeactivate()
        {
            Detach();
            DisposePrice();
            DisposeLogicSupervisor();
            DisposeRewardCells();
        }
    }
}
