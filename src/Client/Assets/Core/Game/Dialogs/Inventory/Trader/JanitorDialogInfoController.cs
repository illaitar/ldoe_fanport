// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.JanitorDialogInfoController
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Trader;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class JanitorDialogInfoController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IPlayerTraderModel _traderModel;
        private readonly JanitorDialogViewDescription _viewDescription;
        private readonly JanitorContainer _container;
        private readonly Selection<int> _selectedRewardItem = new Selection<int>();
        private readonly IRequirement _availableRequirement;
        private readonly InventoryTradeButtonsHandler _buttonsHandler;
        private const string TradeNothingKey = "laboratory_janitor_trade_description_2";
        protected readonly List<TraderRewardCell> _rewardCellsList = new List<TraderRewardCell>();
        protected readonly List<RewardCell> _recipeCellsList = new List<RewardCell>();
        private readonly List<IRequirementObserver> _lockObservers = new List<IRequirementObserver>();
        private bool _hasAvailableToBuyItems;

        // PORTED_RVA: 0x508fbf8
        public JanitorDialogInfoController(GameManager manager, IPlayerTraderModel traderModel, IMainSceneController sceneController, InventoryUiController inventoryUiController, IUiController uiController, JanitorDialogViewDescription viewDescription, JanitorContainer container)
        {
            _manager = manager;
            _traderModel = traderModel;
            _viewDescription = viewDescription;
            _availableRequirement = _manager.References.Requirements[_viewDescription.AvailableRequirementId].Requirement;
            _container = container;
            _buttonsHandler = new InventoryTradeButtonsHandler(_manager, sceneController, inventoryUiController, uiController, traderModel);
        }

        // PORTED_RVA: 0x508ff08
        protected override void OnActivate()
        {
            _traderModel.TryToReload();
            InitControllers();
            UpdateView();
            Attach();
        }

        // PORTED_RVA: 0x508ffc4
        private void InitControllers()
        {
            InitRewardItems();
            _container.BuyController.Init(_manager, _traderModel, _selectedRewardItem, _viewDescription);
        }

        // PORTED_RVA: 0x50904b4
        private void InitRewardItems()
        {
            _selectedRewardItem.Item = 0;
        }

        // PORTED_RVA: 0x5090508
        private void UpdateRecipeItems()
        {
            DisposeRecipeItems();
            IInventories inventories = _manager.Player.Get<CharacterModel>("character").Inventories;
            List<ITraderRecipeDescription> recipes = _traderModel.RecipeDescriptionList;
            for (int i = 0; i < recipes.Count; i++)
            {
                ITraderRecipeDescription recipe = recipes[i];
                if (i != _selectedRewardItem.Item)
                {
                    continue;
                }
                foreach (TraderRecipeItemDescription priceItem in recipe.PriceItems)
                {
                    InventoryStackView stackView = _manager.References.InventoryStackViews[priceItem.StackId];
                    SingleRewardInfo rewardInfo = new SingleRewardInfo(priceItem.StackId, stackView.Sprite, priceItem.Amount, string.Empty, string.Empty);
                    TraderRecipeCell cell = Object.Instantiate(_container.RecipeCellPrefab, _container.RecipeCellsContainer);
                    cell.Init(_manager, rewardInfo);
                    cell.Draw();
                    cell.SetCurrentRecipeAmount(inventories.GetStackAmount(priceItem.StackId));
                    _recipeCellsList.Add(cell);
                }
                return;
            }
        }

        // PORTED_RVA: 0x509098c
        private void DisposeRecipeItems()
        {
            foreach (RewardCell cell in _recipeCellsList)
            {
                cell.Dispose();
                Object.Destroy(cell.gameObject);
            }
            _recipeCellsList.Clear();
        }

        // PORTED_RVA: 0x5090c38
        private void UpdateRewardItems()
        {
            if (_rewardCellsList.Count > 0)
            {
                return;
            }
            List<ITraderRecipeDescription> recipes = _traderModel.RecipeDescriptionList;
            for (int i = 0; i < recipes.Count; i++)
            {
                int index = i;
                ITraderRecipeDescription recipe = recipes[i];
                IRewardInfo factoryInfo = FactoryManager.Factory.Build<IRewardInfo>(recipe.Reward.Type, new object[] { _manager, recipe.Reward });
                SingleRewardInfo rewardInfo = factoryInfo.GetInfo().First();
                TraderRewardCell cell = Object.Instantiate(_container.RewardCellPrefab, _container.RewardCellsContainer);
                cell.Init(_manager, rewardInfo);
                cell.gameObject.AddComponent<UIElementObject>().ChangeUIId(GetCellTutorialId(index));
                cell.ClickEvent += (sender, args) =>
                {
                    SelectRewardItem(index);
                    UpdateView();
                };
                cell.Draw();
                _rewardCellsList.Add(cell);
                if (i == _selectedRewardItem.Item)
                {
                    _manager.Player.AddStateTrigger(GetCellTutorialId(i));
                }
            }
            if (_traderModel.Trader.ShowLockedRecipes)
            {
                AttachLockObservers();
            }
        }

        // PORTED_RVA: 0x5091354
        private void AttachLockObservers()
        {
            ITraderDescription trader = _traderModel.Trader;
            if (!trader.ShowLockedRecipes)
            {
                return;
            }
            foreach (ITraderRecipeDescription recipe in _traderModel.RecipeDescriptionList)
            {
                foreach (IRequirement requirement in trader.GetRecipeRequirements(recipe.Id))
                {
                    IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Type, new object[] { _manager.Player, requirement });
                    observer.Changed += OnLockRequirementChanged;
                    observer.Attach();
                    _lockObservers.Add(observer);
                }
            }
        }

        // PORTED_RVA: 0x5091cf4
        private void DetachLockObservers()
        {
            foreach (IRequirementObserver observer in _lockObservers)
            {
                observer.Changed -= OnLockRequirementChanged;
                observer.Detach();
            }
            _lockObservers.Clear();
        }

        // PORTED_RVA: 0x5091f90
        private void OnLockRequirementChanged(IRequirementObserver observer)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5091f94
        private void SelectRewardItem(int itemIndex)
        {
            if (_selectedRewardItem.Item != itemIndex)
            {
                _manager.Player.RemoveStateTrigger(GetCellTutorialId(_selectedRewardItem.Item));
                _manager.Player.AddStateTrigger(GetCellTutorialId(itemIndex));
            }
            _selectedRewardItem.Item = itemIndex;
        }

        // PORTED_RVA: 0x5091244
        private static string GetCellTutorialId(int itemIndex)
        {
            return string.Format("tutorial_trader_panel_item_cell_{0}", itemIndex);
        }

        // PORTED_RVA: 0x508fffc
        private void UpdateView()
        {
            UpdateRewardItems();
            UpdateMarkState();
            UpdateRecipeItems();
            UpdateState();
            UpdateSelection();
        }

        // PORTED_RVA: 0x5092074
        private void UpdateMarkState()
        {
            List<int> purchased = _traderModel.PurchasedItemsList;
            List<ITraderRecipeDescription> recipes = _traderModel.RecipeDescriptionList;
            bool hasAvailable = false;
            for (int i = 0; i < recipes.Count; i++)
            {
                TraderRewardCell cell = _rewardCellsList[i];
                bool isPurchased = purchased.Contains(i);
                cell.SetMark(isPurchased && !_traderModel.Trader.IsInfinityReward);
                cell.SetLock(_traderModel.IsRecipeLocked(i));
                hasAvailable |= !isPurchased;
            }
            _hasAvailableToBuyItems = hasAvailable;
        }

        // PORTED_RVA: 0x5092cb4
        private void UpdateSelection()
        {
            List<ITraderRecipeDescription> recipes = _traderModel.RecipeDescriptionList;
            for (int i = 0; i < recipes.Count; i++)
            {
                TraderRewardCell cell = _rewardCellsList[i];
                cell.SetSelection(i == _selectedRewardItem.Item);
                if (i == _selectedRewardItem.Item)
                {
                    RectTransform rect = _container.SelectorTransform as RectTransform;
                    if (rect == null)
                    {
                        return;
                    }
                    rect.SetParent(cell.transform);
                    rect.anchoredPosition = _container.SelectorOffset;
                }
            }
        }

        // PORTED_RVA: 0x50923dc
        private void UpdateState()
        {
            ITraderDescription trader = _traderModel.Trader;
            bool enabled = (_availableRequirement.Check(_manager.Player, _manager.EntityContext.Arguments) && _hasAvailableToBuyItems) || trader.IsInfinityReward;
            if (!trader.IsInfinityReward && trader.RewardBuyLimitCount > 0)
            {
                enabled &= _traderModel.PurchasedItemsList.Count < trader.RewardBuyLimitCount;
            }
            _container.WindowState.State = enabled ? 0 : 1;
            _container.BuyController.UpdateView(enabled);
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(_traderModel.Trader.TraderNameTerm);
            SetDescriptionText(enabled);
            _container.TopSeperatorGroup.State = _container.BuyController.IsCanToTrade() ? 0 : 1;
            if (!enabled)
            {
                _container.BottomState.State = _traderModel.HasTimer ? 3 : 2;
            }
            else if (_traderModel.IsRecipeLocked(_selectedRewardItem.Item))
            {
                _container.BottomState.State = _traderModel.HasTimer ? 5 : 4;
                SetLockTerm();
            }
            else
            {
                _container.BottomState.State = _traderModel.HasTimer ? 1 : 0;
            }
            if (_traderModel.HasTimer)
            {
                UpdateTimer(_traderModel.GetRemainingTimeSpan(_manager.Player.TsNow).TotalSeconds);
            }
        }

        // PORTED_RVA: 0x509339c
        private void SetLockTerm()
        {
            string lockTerm = _traderModel.RecipeDescriptionList[_selectedRewardItem.Item].LockTerm;
            if (!string.IsNullOrEmpty(lockTerm))
            {
                _container.DescriptionLocalize.SetTerm(lockTerm);
            }
        }

        // PORTED_RVA: 0x5093008
        private void SetDescriptionText(bool enabled)
        {
            if (!enabled)
            {
                _container.TraderMessageLabel.text = LocalizationManager.GetTermTranslation(TradeNothingKey);
            }
            else
            {
                string term = string.IsNullOrEmpty(_traderModel.Trader.MessageTerm) ? _traderModel.Trader.Id : _traderModel.Trader.MessageTerm;
                _container.TraderMessageLabel.text = LocalizationManager.GetTermTranslation(term);
            }
        }

        // PORTED_RVA: 0x50935c0
        private void OnCommandCompleted()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50935c4
        private void OnTraderRecipeRewardItemsChanged()
        {
        }

        // PORTED_RVA: 0x50935c8
        private void OnTraderDescriptionChanged()
        {
            DisposeRewardItems();
            _selectedRewardItem.Item = 0;
            UpdateView();
        }

        // PORTED_RVA: 0x5093880
        private void OnTraderChanged()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5093884
        private void OnSecondRateTick()
        {
            if (_traderModel.HasTimer)
            {
                UpdateTimer(_traderModel.GetRemainingTimeSpan(_manager.Player.TsNow).TotalSeconds);
            }
        }

        // PORTED_RVA: 0x5093528
        private void UpdateTimer(double timeLeftInSeconds)
        {
            _container.Timer.text = TextHelper.ParsTime(Mathf.Max((float)timeLeftInSeconds, 0f));
        }

        // PORTED_RVA: 0x509002c
        private void Attach()
        {
            _manager.Player.Get<CharacterModel>("character").Inventories.InventoryChanged += OnPlayerInventoryChanged;
            _container.BuyController.CommandCompleted += OnCommandCompleted;
            _traderModel.Changed += OnTraderChanged;
            _traderModel.RecipeRewardItemsChanged += OnTraderRecipeRewardItemsChanged;
            _traderModel.TraderDescriptionChanged += OnTraderDescriptionChanged;
            _traderModel.TraderBlockStateChanged += OnTraderBlockStateChanged;
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x50939fc
        private void Detach()
        {
            if (_container != null)
            {
                _container.BuyController.CommandCompleted -= OnCommandCompleted;
            }
            if (_traderModel != null)
            {
                _traderModel.Changed -= OnTraderChanged;
                _traderModel.RecipeRewardItemsChanged -= OnTraderRecipeRewardItemsChanged;
                _traderModel.TraderDescriptionChanged -= OnTraderDescriptionChanged;
                _traderModel.TraderBlockStateChanged -= OnTraderBlockStateChanged;
            }
            _manager.Player.Get<CharacterModel>("character").Inventories.InventoryChanged -= OnPlayerInventoryChanged;
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }

        // PORTED_RVA: 0x5093ec4
        private void OnPlayerInventoryChanged(IInventories inventories)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x5093ec8
        private void OnTraderBlockStateChanged(bool state)
        {
            if (state)
            {
                UpdateState();
                return;
            }
            _container.WindowState.State = 1;
            _container.BuyController.UpdateView(false);
        }

        // PORTED_RVA: 0x509362c
        private void DisposeRewardItems()
        {
            DetachLockObservers();
            _manager.Player.RemoveStateTrigger(GetCellTutorialId(_selectedRewardItem.Item));
            if (_container == null)
            {
                return;
            }
            _container.SelectorTransform.SetParent(_container.SelectorRootTransform);
            foreach (TraderRewardCell cell in _rewardCellsList)
            {
                cell.Dispose();
                Object.Destroy(cell.gameObject);
            }
            _rewardCellsList.Clear();
        }

        // PORTED_RVA: 0x5093f24
        private void DisposeControllers()
        {
            if (_container != null)
            {
                _container.BuyController.Dispose();
            }
            DisposeRewardItems();
            DisposeRecipeItems();
            _buttonsHandler.Dispose();
        }

        // PORTED_RVA: 0x5093fcc
        protected override void OnDeactivate()
        {
            Detach();
            DisposeControllers();
        }
    }
}
