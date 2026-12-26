// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.JanitorBuyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class JanitorBuyController : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Dialogs.Inventory.Containers.JanitorBuyControllerContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Trader.IPlayerTraderModel _traderModel;
        private global::Assets.Core.Game.Dialogs.Inventory.JanitorDialogViewDescription _viewDescription;
        private global::Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices.ISyncPriceAction _buyActionDescription;
        private global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> _currentTraderItemOrder;
        private long _purchaseTs;
        private const string NotEnoughSpaceString = "ui_notify_inventory_is_full";
        private const string ActionExchange = "trader_exchange";
        private const string ActionPurchase = "trader_purchase";
        // PORTED_RVA: 0x5065b6c
        public event global::System.Action CommandCompleted;

        // PORTED_RVA: 0x5065ca4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Trader.IPlayerTraderModel tradeModel, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<int> currentTraderItemOrder, global::Assets.Core.Game.Dialogs.Inventory.JanitorDialogViewDescription dialogViewDescription)
        {
            _manager = manager;
            _traderModel = tradeModel;
            _currentTraderItemOrder = currentTraderItemOrder;
            _viewDescription = dialogViewDescription;
            string coinPriceActionId = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item].CoinPriceActionId;
            _buyActionDescription = _manager.References.SyncActions[coinPriceActionId];
            Container.TradeButton.onClick.AddListener(OnTradeButtonClick);
            Container.BuyButton.onClick.AddListener(OnPurchaseButtonClick);
            Container.BuyButton.enabled = true;
        }

        // PORTED_RVA: 0x5065f98
        public void UpdateView(bool enabled)
        {
            string coinPriceActionId = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item].CoinPriceActionId;
            _buyActionDescription = _manager.References.SyncActions[coinPriceActionId];
            int amount = (int)_buyActionDescription.SyncPrice.GetAmount(_manager.Player);
            Container.BuyButtonText.text = amount.ToString();
            bool canBuy = !_traderModel.PurchasedItemsList.Contains(_currentTraderItemOrder.Item) || _traderModel.Trader.IsInfinityReward;
            if (_traderModel.Trader.RewardBuyLimitCount > 0 && !_traderModel.Trader.IsInfinityReward)
            {
                canBuy &= _traderModel.PurchasedItemsList.Count < _traderModel.Trader.RewardBuyLimitCount;
            }
            Container.BuyButton.interactable = canBuy && enabled && _manager.Player.ServerCommandModel.IsEmpty;
            Container.TradeButton.interactable = canBuy && IsCanToTrade();
        }

        // PORTED_RVA: 0x5066a04
        public void OnTradeButtonClick()
        {
            if (_traderModel.IsRecipeLocked(_currentTraderItemOrder.Item))
            {
                return;
            }
            if (!CheckHaveEnoughCells())
            {
                Container.Notify.Show(global::I2.Loc.LocalizationManager.GetTranslation(NotEnoughSpaceString));
                return;
            }
            if (!IsCanToTrade())
            {
                return;
            }
            var (reward, _) = GetTradeRecipeItem();
            var recipe = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item];
            _manager.AnalyticsManager.SendJanitorTrader(_traderModel.Trader.AnalyticsCategory, ActionExchange, string.Empty, reward != null ? (int)reward.Amount : 0, recipe.Id);
            Buy(true);
        }

        // PORTED_RVA: 0x50667a8
        public bool IsCanToTrade()
        {
            if (_traderModel.IsRecipeLocked(_currentTraderItemOrder.Item))
            {
                return false;
            }
            var (reward, priceItems) = GetTradeRecipeItem();
            if (reward == null || priceItems == null)
            {
                return false;
            }
            var items = new global::System.ValueTuple<string, int>[priceItems.Length];
            for (int i = 0; i < priceItems.Length; i++)
            {
                items[i] = new global::System.ValueTuple<string, int>(priceItems[i].StackId, priceItems[i].Amount);
            }
            return _traderModel.CheckTrade(_manager.Player, reward, items);
        }

        // PORTED_RVA: 0x5067894
        private void OnPurchaseButtonClick()
        {
            if (_buyActionDescription == null)
            {
                return;
            }
            if (!CheckHaveEnoughCells())
            {
                Container.Notify.Show(global::I2.Loc.LocalizationManager.GetTranslation(NotEnoughSpaceString));
                return;
            }
            var dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Inventory.ConfirmDonateDialog>("confirm_donate");
            var args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("player", _manager.Player);
            int priceAmount = (int)_buyActionDescription.SyncPrice.GetAmount(_manager.Player);
            dialog.SetText(_viewDescription.ConfirmPurchaseContentViewId, priceAmount.ToString());
            dialog.SetResource(_buyActionDescription.SyncPrice.ResourceId);
            dialog.AddOnConfirm(OnPurchaseConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x5067cd8
        private void OnPurchaseConfirm(bool result)
        {
            if (!result || _buyActionDescription == null)
            {
                return;
            }
            if (!_manager.Player.ServerCommandModel.IsEmpty)
            {
                return;
            }
            if (!_buyActionDescription.CheckRequirement(_manager.Player))
            {
                return;
            }
            if (!_buyActionDescription.CheckPrice(_manager.Player))
            {
                return;
            }
            PurchaseAttachCallbacks();
            _purchaseTs = (long)_manager.Player.TsNow.Now;
            _buyActionDescription.Make(_viewDescription.TraderName, _manager.Player);
            var (reward, _) = GetTradeRecipeItem();
            var recipe = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item];
            _manager.AnalyticsManager.SendJanitorTrader(_traderModel.Trader.AnalyticsCategory, ActionPurchase, string.Empty, reward != null ? (int)reward.Amount : 0, recipe.Id);
            UpdateView(false);
        }

        // PORTED_RVA: 0x506858c
        private void OnPurchaseCommandClear()
        {
            PurchaseDetachCallbacks();
            CallCommandCompleted();
        }

        // PORTED_RVA: 0x506878c
        private void OnPurchaseCommandSuccess()
        {
            SendPurchaseCoinsTrack();
            Buy(false);
        }

        // PORTED_RVA: 0x50687a8
        private void SendPurchaseCoinsTrack()
        {
            var recipe = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item];
            int priceAmount = (int)_buyActionDescription.SyncPrice.GetAmount(_manager.Player);
            _manager.AnalyticsManager.SpendGoldEvent(_purchaseTs, _buyActionDescription.GetCurrency(), _viewDescription.TraderName, recipe.Id, priceAmount, string.Empty);
            _purchaseTs = 0;
        }

        // PORTED_RVA: 0x5068770
        private void CallCommandCompleted()
        {
            CommandCompleted?.Invoke();
        }

        // PORTED_RVA: 0x50683d8
        private void PurchaseAttachCallbacks()
        {
            _manager.Player.ServerCommandModel.OnExecuted += OnPurchaseCommandSuccess;
            _manager.Player.ServerCommandModel.OnActionClear += OnPurchaseCommandClear;
        }

        // PORTED_RVA: 0x50685bc
        private void PurchaseDetachCallbacks()
        {
            _manager.Player.ServerCommandModel.OnExecuted -= OnPurchaseCommandSuccess;
            _manager.Player.ServerCommandModel.OnActionClear -= OnPurchaseCommandClear;
        }

        // PORTED_RVA: 0x5067418
        private void Buy(bool needTakeItems)
        {
            var recipe = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item];
            _traderModel.Trade(_manager.Player, recipe.Id, needTakeItems);
            _traderModel.SetPurchasedItem(_currentTraderItemOrder.Item);
            if (_traderModel.Trader.ReloadAfterBuyRequirement.Check(_manager.Player, _manager.Player.Context.Arguments))
            {
                _traderModel.ReloadTrader();
            }
        }

        // PORTED_RVA: 0x5066e1c
        private bool CheckHaveEnoughCells()
        {
            var (reward, _) = GetTradeRecipeItem();
            var character = _manager.Player.Character;
            int required = global::Assets.Core.Models.InventoryModels.InventoriesHelper.GetCountNecessaryFreeCellsForStack(character, character.Inventories, reward.Id, (int)reward.Amount);
            return required <= character.Inventories.FreeCellsCount();
        }

        // PORTED_RVA: 0x5066f6c
        private global::System.ValueTuple<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo, global::Assets.Core.Models.Trader.TraderRecipeItemDescription[]> GetTradeRecipeItem()
        {
            if (_currentTraderItemOrder.Item >= _traderModel.RecipeDescriptionList.Count)
            {
                return new global::System.ValueTuple<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo, global::Assets.Core.Models.Trader.TraderRecipeItemDescription[]>(null, null);
            }
            var recipe = _traderModel.RecipeDescriptionList[_currentTraderItemOrder.Item];
            var rewardInfo = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo>(recipe.Reward.Type, new object[] { _manager, recipe.Reward });
            var firstReward = global::System.Linq.Enumerable.First(global::RewardInfoCalculator.GetInfo(rewardInfo, false));
            return new global::System.ValueTuple<global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo, global::Assets.Core.Models.Trader.TraderRecipeItemDescription[]>(firstReward, recipe.PriceItems);
        }

        // PORTED_RVA: 0x5068afc
        public void Dispose()
        {
            PurchaseDetachCallbacks();
            Container.TradeButton.onClick.RemoveListener(OnTradeButtonClick);
            Container.BuyButton.onClick.RemoveListener(OnPurchaseButtonClick);
        }

        // PORTED_RVA: 0x5068bfc
        public JanitorBuyController()
        {
        }
    }
}
