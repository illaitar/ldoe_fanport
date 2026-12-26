// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TradeDialog
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Trader;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class TradeDialog : DialogController, ICancelHandler, IEventSystemHandler, ISubmitHandler
    {
        public InventoryUiController InventoryUiController;
        private const string TradeNothingKey = "ui_inventory_trader_message_no";
        private TradeContainer _container;
        private InventoryViewModel _inventoryViewModel;
        private InventoryTradeButtonsHandler _buttonsHandler;
        private IPlayerTraderModel _traderModel;
        private IInventories _characterInventories;
        private SingleRewardInfo _rewardInfo;

        public override string DialogId
        {
            // PORTED_RVA: 0x507f614
            get => "trade";
        }

        // PORTED_RVA: 0x507f654
        protected override void OnInit()
        {
            _inventoryViewModel = InventoryUiController.InventoryViewModel;
        }

        // PORTED_RVA: 0x507f670
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x507f688
        private void OnTradeButtonClick()
        {
            if (!_traderModel.CheckTrade(Manager.Player, _rewardInfo))
            {
                return;
            }
            _traderModel.Trade(Manager.Player, GetSelectedPriceId(), true);
            Manager.AnalyticsManager.SendTraderBuy(_rewardInfo.Id, (int)_rewardInfo.Amount, _traderModel.RecipeId);
            UpdatePriceInfo();
        }

        // PORTED_RVA: 0x507f8bc
        private string GetSelectedPriceId()
        {
            foreach (ITraderRecipeDescription recipe in _traderModel.RecipeDescriptionList)
            {
                IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(recipe.Reward.Type, new object[] { Manager, recipe.Reward });
                SingleRewardInfo first = rewardInfo.GetInfo().First();
                if (first.Id == _rewardInfo.Id)
                {
                    return recipe.Id;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x507fe18
        private void UpdatePriceInfo()
        {
            _container.TradeButton.interactable = _traderModel.CheckTrade(Manager.Player, _rewardInfo);
            _container.TraderMessageLabel.text = LocalizationManager.GetTermTranslation(TradeNothingKey);
            _container.ProductInfoController.SetActive(false);
            _container.ProductInfoController.SetAmount(string.Empty);
        }

        // PORTED_RVA: 0x507ffd4
        protected override void OnShow()
        {
            _traderModel = Manager.Player.PlayerTraderModels.GetTrader(GetParam<string>("trader_name"));
            _container = InventoryUiController.Container.Get<TradeContainer>("trade");
            _container.TradeButton.onClick.AddListener(OnTradeButtonClick);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            InventoryUiController.Container.Root.gameObject.SetActive(true);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(true);
            _container.Root.SetActive(true);
            int count = _traderModel.RecipeDescriptionList.Count;
            for (int i = 0; i < count; i++)
            {
                _container.PriceObject[i].SetSafeActive(true);
            }
            for (int i = count; i < _container.PriceCell.Count; i++)
            {
                _container.PriceObject[i].SetSafeActive(false);
            }
            _characterInventories = Player.Get<CharacterModel>("character").Inventories;
            _characterInventories.InventoryChanged += PlayerOnInventoryChanged;
            try
            {
                ITraderRecipeDescription recipe = _traderModel.RecipeDescriptionList[0];
                IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(recipe.Reward.Type, new object[] { Manager, recipe.Reward });
                _rewardInfo = rewardInfo.GetInfo().First();
                InventoryStackView stackView = Manager.References.InventoryStackViews[_rewardInfo.Id];
                _container.ProductInfoController.Init(Manager, _inventoryViewModel, stackView);
                if (_rewardInfo.Amount > 1.0)
                {
                    _container.ProductInfoController.SetAmount(_rewardInfo.Amount.ToString());
                }
                UpdatePriceInfo();
                _buttonsHandler = new InventoryTradeButtonsHandler(Manager, SceneController, InventoryUiController, UiController, _traderModel);
                _inventoryViewModel.CurrentDragBegin.Selected += OnDragBegin;
                _inventoryViewModel.CurrentDragEnd.Selected += OnDragEnd;
            }
            catch
            {
                OnHide();
                throw;
            }
        }

        // PORTED_RVA: 0x5080980
        protected override void OnHide()
        {
            _characterInventories.InventoryChanged -= PlayerOnInventoryChanged;
            InventoryUiController.Hide();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _inventoryViewModel.CurrentDragBegin.Selected -= OnDragBegin;
            _inventoryViewModel.CurrentDragEnd.Selected -= OnDragEnd;
            _container.ProductInfoController.Dispose();
            _buttonsHandler.Dispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.Root.gameObject.SetActive(false);
            InventoryUiController.Container.EquipSlotsController.Container.Root.SetActive(false);
            _container.Root.SetActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x5080c80
        private void InnerDispose()
        {
            if (_container == null)
            {
                return;
            }
            _container.TradeButton.onClick.RemoveListener(OnTradeButtonClick);
            _container = null;
        }

        // PORTED_RVA: 0x5080d80
        private void OnDragBegin(Selection<IInventoryCell> selection, IInventoryCell inventoryCell, IInventoryCell cell)
        {
            for (int i = 0; i < _container.PriceInfoController.Count; i++)
            {
                _container.PriceInfoController[i].Container.CanvasGroup.blocksRaycasts = false;
            }
        }

        // PORTED_RVA: 0x5080e28
        private void OnDragEnd(Selection<IInventoryCell> selection, IInventoryCell inventoryCell, IInventoryCell cell)
        {
            UpdatePriceInfo();
        }

        // PORTED_RVA: 0x5080e2c
        private void PlayerOnInventoryChanged(IInventories inventories)
        {
            UpdatePriceInfo();
        }

        // PORTED_RVA: 0x5080e30
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5080e38
        public void OnSubmit(BaseEventData eventData)
        {
            if (!IsShow)
            {
                return;
            }
            OnTradeButtonClick();
        }

        // PORTED_RVA: 0x5080e48
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5080e50
        protected override void OnDispose()
        {
            if (_characterInventories != null)
            {
                _characterInventories.InventoryChanged -= PlayerOnInventoryChanged;
            }
            InnerDispose();
        }

        // PORTED_RVA: 0x5080f48
        public TradeDialog()
        {
            _traderModel = PlayerTraderModels.EmptyTrader;
        }
    }
}
