// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingRewardsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.EventCalendar.Core.Models.Items;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Client.Game.Dialogs.EventCalendar.Events.ZombieHunting;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public class ZombieHuntingRewardsDialog : ModalDialogController
    {
        [SerializeField]
        private ZombieHuntingRewardsContainer _container;
        private ZombieHuntingRewardsDescription _description;
        private ZombieHuntingEventCalendarItemModel _eventModel;
        private ResourceViewController _firstCurrencyController;
        private ResourceViewController _secondCurrencyController;
        private List<ZombieHuntingCardController> _cardControllers;
        private IList<RewardCell> _rewardCells;

        // PORTED_RVA: 0x5122710
        protected override void OnInit()
        {
            OverlayDialogDescription dialogDescription = _manager.References.OverlayDialogs[Id];
            _description = new ZombieHuntingRewardsDescription(string.Empty, dialogDescription.Params);
            _eventModel = (ZombieHuntingEventCalendarItemModel)_manager.Player.EventCalendar.GetModel(_description.EventModelId);

            IResource firstCurrency = _manager.Player.Resources.Get<IResource>(_description.FirstCurrencyId);
            _firstCurrencyController = new ResourceViewController(
                _manager,
                _container.FirstCurrencyView,
                new SimpleResourceViewFormatter(),
                firstCurrency.AsResourceProvider());
            _firstCurrencyController.Activate();

            IResource secondCurrency = _manager.Player.Resources.Get<IResource>(_description.SecondCurrencyId);
            _secondCurrencyController = new ResourceViewController(
                _manager,
                _container.SecondCurrencyView,
                new SimpleResourceViewFormatter(),
                secondCurrency.AsResourceProvider());
            _secondCurrencyController.Activate();

            int count = Math.Min(_description.CardDescriptions.Count, _container.Cards.Count);
            _cardControllers = new List<ZombieHuntingCardController>(count);
            for (int i = 0; i < count; i++)
            {
                ZombieHuntingCardController controller = new ZombieHuntingCardController(
                    _manager,
                    _description.CardDescriptions[i],
                    _container.Cards[i],
                    OnBackgroundButtonClick);
                controller.Activate();
                _cardControllers.Add(controller);
            }

            DrawPremiumRewards();
            UpdatePremiumState();
            _manager.AnalyticsManager.SendWeatherZombieWindowOpen(Id);
            Attach();
        }

        // PORTED_RVA: 0x512312c
        protected override void OnShow()
        {
            _description.OpenReward.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x5122f80
        private void Attach()
        {
            _container.BuyFirstCurrencyButton.onClick.AddListener(OnFirstCurrencyBuyClicked);
            _container.BuySecondCurrencyButton.onClick.AddListener(OnSecondCurrencyBuyClicked);
            _container.BuyPremiumButton.onClick.AddListener(OnBuyPremiumButtonClicked);
            _eventModel.Changed += OnEventChanged;
        }

        // PORTED_RVA: 0x5123218
        private void Detach()
        {
            _container.BuyFirstCurrencyButton.onClick.RemoveListener(OnFirstCurrencyBuyClicked);
            _container.BuySecondCurrencyButton.onClick.RemoveListener(OnSecondCurrencyBuyClicked);
            _container.BuyPremiumButton.onClick.RemoveListener(OnBuyPremiumButtonClicked);
            _eventModel.Changed -= OnEventChanged;
        }

        // PORTED_RVA: 0x51233c4
        private void OnFirstCurrencyBuyClicked()
        {
            ShowBuyCurrencyPack(_description.FirstCurrencyBuyPackId);
        }

        // PORTED_RVA: 0x5123494
        private void OnSecondCurrencyBuyClicked()
        {
            ShowBuyCurrencyPack(_description.SecondCurrencyBuyPackId);
        }

        // PORTED_RVA: 0x51233dc
        private void ShowBuyCurrencyPack(string packId)
        {
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop")
                .OpenShopPackDialog(packId);
        }

        // PORTED_RVA: 0x51234ac
        private void OnBuyPremiumButtonClicked()
        {
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop")
                .OpenShopPackDialog(_description.PremiumPackId, source: "from_section");
        }

        // PORTED_RVA: 0x512357c
        private void OnEventChanged(IEventCalendarItemModel _)
        {
            UpdatePremiumState();
        }

        // PORTED_RVA: 0x5122da0
        private void DrawPremiumRewards()
        {
            if (_eventModel.HasPremium)
            {
                return;
            }

            IEnumerable<SingleRewardInfo> rewardInfos = _description.PremiumRewardsProvider.GetRewards(_manager, "");
            _rewardCells = RewardsDrawer.CreateAndDrawRewards<RewardCell>(
                _manager,
                rewardInfos,
                _container.RewardsRoot,
                new Left<string, GameObject>("prefab_ZombieHuntPremiumItemCell"));
        }

        // PORTED_RVA: 0x5122f40
        private void UpdatePremiumState()
        {
            _container.BuyPremiumState.State = _eventModel.HasPremium ? 1 : 0;
        }

        // PORTED_RVA: 0x5123580
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x5123590
        private void InnerDispose()
        {
            Detach();
            _firstCurrencyController.Deactivate();
            _secondCurrencyController.Deactivate();
            foreach (ZombieHuntingCardController cardController in _cardControllers)
            {
                cardController.Deactivate();
            }

            if (_rewardCells == null)
            {
                return;
            }

            foreach (RewardCell rewardCell in _rewardCells)
            {
                rewardCell.Dispose();
                UnityEngine.Object.Destroy(rewardCell.gameObject);
            }

            _rewardCells.Clear();
        }

        // PORTED_RVA: 0x5123a28
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5123abc
        protected override void OnHide()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5123ac0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x5123ac4
        public ZombieHuntingRewardsDialog()
        {
        }
    }
}
