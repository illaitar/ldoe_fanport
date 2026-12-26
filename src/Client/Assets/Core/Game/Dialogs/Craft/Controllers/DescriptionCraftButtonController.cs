// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionCraftButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;
using UnityEngine.EventSystems;
using I2.Loc;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Assets.Core.Models.DomainSpecificLanguage.Price.PriceObserver;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionCraftButtonController : ControllerBase
    {
        public DescriptionCraftButtonContainer Container;
        private GameManager _manager;
        private Selection<RecipeDescription> _selection;
        private RecipeDescription _recipe;
        private IPriceObserver _priceObserver;
        private bool _priceCheck;
        private IAwaiter<IEither<IValue, IValue>> _craftProgress;
        private CraftViewModel _craftViewModel;
        private IResearch _research;
        private InventoryStackView _invenoryStackView;
        private BattleController _battleController;
        private const string NotEnoughSpaceString = "ui_notify_inventory_is_full";
        private const string NotEnoughMaterials = "build_button_not_enough_materials";
        private bool _isShown;

        // PORTED_RVA: 0x5219ab8
        public void Init(GameManager manager, IMainSceneController sceneController, CraftViewModel craftViewModel)
        {
            SetSceneController(sceneController);
            _craftViewModel = craftViewModel;
            _manager = manager;
            _selection = craftViewModel.RecipeSelection;
            _selection.Selected += OnSelectionChanged;
            UpdateButton(_selection.Item);
            Container.Button.onClick.AddListener(OnButtonClick);
            Container.ShortcutTip.Init(_manager.InputController.InputSource, string.Empty);
            _manager.Context.InputModel.GeneralUI.Submit.ButtonUpEventSource.Callback += OnUseButtonPressed;
        }

        // PORTED_RVA: 0x52155a0
        public void SetSceneController(IMainSceneController sceneController)
        {
            _battleController = sceneController as BattleController;
        }

        // PORTED_RVA: 0x521a5a8
        public void OnShow()
        {
            _isShown = true;
            UpdateButton(_selection.Item);
        }

        // PORTED_RVA: 0x521a5fc
        public void OnHide()
        {
            _isShown = false;
            Detach();
        }

        // PORTED_RVA: 0x521a8d0
        private void OnUseButtonPressed(PointerEventData data)
        {
            if (Container.RootGo.activeInHierarchy && !_manager.Context.InputModel.IsSubmitCommited)
            {
                _manager.Context.InputModel.CommitSubmit();
                OnButtonClick();
            }
        }

        // PORTED_RVA: 0x521a934
        private async void OnButtonClick()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_recipe == null)
            {
                return;
            }
            CrashlyticsManager.TryToCraftLog(_recipe);
            int craftAmount = _craftViewModel.CraftAmount;
            var reward = _recipe.Reward;
            var inventories = _manager.Player.Get<IEntity>("character").Get<IInventories>("inventories");
            int desiredCells = InventoriesHelper.GetDesireFreeCellsForReward(_manager.Player, inventories, reward, craftAmount);
            if (inventories.FreeCellsCount() < desiredCells)
            {
                _craftViewModel.Notify.Item = LocalizationManager.GetTermTranslation(NotEnoughSpaceString);
                return;
            }
            if (!_recipe.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _craftViewModel.Notify.Item = LocalizationManager.GetTermTranslation(NotEnoughSpaceString);
                return;
            }
            if (!_recipe.Price.Check(_manager.Player, _manager.EntityContext.Arguments, craftAmount))
            {
                _craftViewModel.Notify.Item = LocalizationManager.GetTermTranslation(NotEnoughMaterials);
                return;
            }
            if (_craftProgress != null && !_craftProgress.IsCompleted)
            {
                return;
            }
            if (!_recipe.LimitRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }
            var location = _battleController != null ? _battleController.Location : null;
            _craftProgress = _recipe.Make(_manager.Player, location, craftAmount);
            var result = await _craftProgress;
            if (result.IsLeft)
            {
                _craftViewModel.Notify.Item = LocalizationManager.GetTermTranslation(_recipe.CraftFailTerm);
                return;
            }
            _craftViewModel.CraftReward.Award(_manager.Player);
            var sounds = _invenoryStackView.CraftCompleteSound;
            if (sounds.Count > 0)
            {
                _manager.SoundManager.PlaySound(sounds[Random.Range(0, sounds.Count)]);
            }
            _craftViewModel.AnimateSelection?.Invoke(_recipe);
            _craftViewModel.CallRecipeCrafted(_recipe.Id);
            _manager.GameEventsManager?.TriggerEvent(new CraftCompletedEventData(_recipe.Id));
            _manager.AnalyticsManager.CraftCreateItem(_recipe.Id);
        }

        // PORTED_RVA: 0x521a9dc
        private void OnSelectionChanged(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            if (oldItem != newItem)
            {
                UpdateButton(newItem);
            }
        }

        // PORTED_RVA: 0x5219d08
        private void UpdateButton(RecipeDescription newItem)
        {
            if (newItem == null || !_isShown)
            {
                return;
            }
            _recipe = newItem;
            Detach();
            var price = _recipe.Price;
            var recipeView = _manager.References.RecipesView[_recipe.Id];
            _research = _manager.Player.Researches[_recipe.Research];
            _invenoryStackView = recipeView.StackViewDescription;
            var player = _manager.Player;
            _priceObserver = FactoryManager.Factory.Build<IPriceObserver>(price.Type, new object[] { player, price });
            _priceObserver.Completed += OnPriceCompleted;
            _priceObserver.Incompleted += OnPriceIncompleted;
            _priceObserver.Attach();
            _priceCheck = _priceObserver.Check();
            Container.Button.interactable = _priceCheck;
            _research.OnDiscover += OnResearched;
            bool active = _research.Discovered
                && _research.Description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments)
                && _recipe.LimitRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            Container.RootGo.SetActive(active);
        }

        // PORTED_RVA: 0x521a9f0
        private void OnResearched(IResearch research)
        {
            Container.RootGo.SetActive(_research.Description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x521abe8
        private void OnPriceCompleted(IPriceObserver observer)
        {
            _priceCheck = true;
            Container.Button.interactable = true;
        }

        // PORTED_RVA: 0x521ac18
        private void OnPriceIncompleted(IPriceObserver observer)
        {
            _priceCheck = false;
            Container.Button.interactable = false;
        }

        // PORTED_RVA: 0x521a604
        private void Detach()
        {
            if (_research != null)
            {
                _research.OnDiscover -= OnResearched;
            }
            if (_priceObserver != null)
            {
                _priceObserver.Completed -= OnPriceCompleted;
                _priceObserver.Incompleted -= OnPriceIncompleted;
                _priceObserver.Detach();
            }
        }

        // PORTED_RVA: 0x521ac44
        public override void Dispose()
        {
            Detach();
            _isShown = false;
            _manager.Context.InputModel.GeneralUI.Submit.ButtonUpEventSource.Callback -= OnUseButtonPressed;
            Container.Button.onClick.RemoveListener(OnButtonClick);
            Container.ShortcutTip.Dispose();
            _selection.Selected -= OnSelectionChanged;
        }

        // PORTED_RVA: 0x521adfc
        public DescriptionCraftButtonController()
        {
        }
    }
}
