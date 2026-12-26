// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Views.PriceView;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionPanelController : ControllerBase
    {
        public DescriptionPanelContainer Container;
        private const int MaxCraftItemsCountAtOnce = 20;
        private const int MaxCraftCountForServerItems = 1;
        private GameManager _manager;
        private Selection<RecipeDescription> _selection;
        private IPriceView _priceView;
        private Player _player;
        private CraftViewModel _craftViewModel;

        // PORTED_RVA: 0x5214be0
        public void Init(GameManager manager, IMainSceneController battleController, CraftViewModel craftViewModel)
        {
            _manager = manager;
            _player = _manager.Player;
            _craftViewModel = craftViewModel;
            _selection = _craftViewModel.RecipeSelection;
            _selection.Selected += OnChangeSelection;
            _craftViewModel.OnAmountChanged += CraftViewModelOnAmountChanged;
            Container.ResourceCostsController.Init(manager);
            Container.RequirementPanelController.Init(manager, craftViewModel);
            Container.CraftButtonController.Init(manager, battleController, craftViewModel);
            Container.CraftCountSliderController.Init(manager, battleController, craftViewModel);
            Container.BuyButtonController.Init(manager, craftViewModel);
            Container.StatsPanelController.Init(manager, craftViewModel);
        }

        // PORTED_RVA: 0x521c360
        private void CraftViewModelOnAmountChanged(int amount)
        {
            _priceView?.UpdateWithCount(amount);
        }

        // PORTED_RVA: 0x5216244
        public void Show()
        {
            Container.BuyButtonController.Show();
            UpdateDescriptionView(_selection.Item);
            UpdatePriceView(_selection.Item);
            Container.CraftButtonController.OnShow();
            Container.RequirementPanelController.OnShow();
            UpdatePlayerTrigger(GetTriggerName(_selection.Item), GetTriggerName(_selection.Item));
        }

        // PORTED_RVA: 0x5216674
        public void Hide()
        {
            Container.CraftButtonController.OnHide();
            Container.BuyButtonController.Hide();
        }

        // PORTED_RVA: 0x521c7a0
        private void OnChangeSelection(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            if (oldItem == newItem)
            {
                return;
            }
            UpdateDescriptionView(newItem);
            UpdatePriceView(newItem);
            UpdatePlayerTrigger(GetTriggerName(oldItem), GetTriggerName(newItem));
        }

        // PORTED_RVA: 0x521c6f0
        private string GetTriggerName(RecipeDescription recipe)
        {
            return recipe == null ? string.Empty : "craft_dialog_" + recipe.Id;
        }

        // PORTED_RVA: 0x521c760
        private void UpdatePlayerTrigger(string oldTrigger, string newTrigger)
        {
            _player.RemoveStateTrigger(oldTrigger);
            _player.AddStateTrigger(newTrigger);
        }

        // PORTED_RVA: 0x521c414
        private void UpdateDescriptionView(RecipeDescription item)
        {
            var recipeView = _manager.References.RecipesView[item.Id].StackViewDescription;
            var researchDescr = _manager.References.Researches[item.Research];
            Container.SetupBlueprintIcon(_manager.LoadManager.GetSprite(recipeView.Sprite));
            Container.TitleLocalize.Term = recipeView.Name;
            Container.TextLocalize.Term = recipeView.Description;
            Container.LabelAboveButtons.text = researchDescr.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                ? item.LimitLabel.GetLabel(_manager.Player, _manager.EntityContext.Arguments)
                : string.Empty;
        }

        // PORTED_RVA: 0x5216ef8
        public void UpdatePriceView(RecipeDescription descr)
        {
            _priceView?.Destroy();
            _priceView = FactoryManager.Factory.Build<IPriceView>(descr.Price.Type, new object[]
            {
                _manager.Player,
                descr.Price,
                Container.ResourceCostsController.Container
            });
            _priceView.Init();
            var research = _manager.Player.Researches[descr.Research];
            if (research.Discovered
                && research.Description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                && descr.LimitRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                var reward = descr.Reward;
                var inventories = _manager.Player.Get<IEntity>("character").Get<IInventories>("inventories");
                int freeCells = inventories.FreeCellsCount();
                int desireMax = InventoriesHelper.GetDesireMaxCountForReward(_manager.Player, inventories, reward);
                int desireWithMerge = InventoriesHelper.GetDesireMaxCountWithMergeForReward(_manager.Player, inventories, reward);
                int desireForMerge = InventoriesHelper.GetDesireMaxCountForMergeReward(_manager.Player, inventories, reward);
                int maxCount;
                if (descr.IsRequireServerCheck)
                {
                    maxCount = MaxCraftCountForServerItems;
                }
                else
                {
                    int byCells = desireForMerge * freeCells;
                    if (byCells <= desireMax)
                    {
                        desireMax = byCells;
                    }
                    int total = desireMax + desireWithMerge;
                    maxCount = _priceView.MaxCount <= total ? _priceView.MaxCount : total;
                }
                if (maxCount >= MaxCraftItemsCountAtOnce)
                {
                    maxCount = MaxCraftItemsCountAtOnce;
                }
                Container.CraftCountSliderController.SetMaxCraftCount(maxCount);
            }
            else
            {
                Container.CraftCountSliderController.ShowSlider(false);
            }
        }

        // PORTED_RVA: 0x521c860
        public override void Dispose()
        {
            _priceView?.Destroy();
            _priceView = null;
            UpdatePlayerTrigger(GetTriggerName(_selection.Item), string.Empty);
            _manager.ModelView.TooltipModelView.HideTooltip();
            _selection.Selected -= OnChangeSelection;
            _craftViewModel.OnAmountChanged -= CraftViewModelOnAmountChanged;
            Container.ResourceCostsController.Dispose();
            Container.RequirementPanelController.Dispose();
            Container.CraftButtonController.Dispose();
            Container.CraftCountSliderController.Dispose();
            Container.BuyButtonController.Dispose();
            Container.StatsPanelController.Dispose();
        }

        // PORTED_RVA: 0x521cb10
        public DescriptionPanelController()
        {
        }
    }
}
