// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchDragBoxButtonsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.Conversion.RecipesDialog;
using Assets.Core.Game.Dialogs.OverlayDialogs.WarningWithCheckbox;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchDragBoxButtonsController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly CircularSawDialogContainer _container;
        private readonly DragBoxWorkbench _workbench;
        private readonly InventoryButtonsHandler _buttonsHandler;
        private readonly IInventoryCell _dragBoxCell;
        private readonly DragBoxOpenWorkbenchBuilding _furnitureStructureController;
        private readonly CircularSawDialogViewDescription _dialogViewDescription;

        // PORTED_RVA: 0x5148a40
        // PORTED_RVA: 0x5148adc
        public event Action OnDragBoxTaken;

        // PORTED_RVA: 0x5147a88
        public WorkbenchDragBoxButtonsController(
            GameManager manager,
            CircularSawDialogContainer container,
            DragBoxWorkbench workbench,
            InventoryButtonsHandler buttonsHandler,
            IInventoryCell dragBoxCell,
            DragBoxOpenWorkbenchBuilding furnitureStructureController,
            CircularSawDialogViewDescription dialogViewDescription)
        {
            _manager = manager;
            _container = container;
            _workbench = workbench;
            _buttonsHandler = buttonsHandler;
            _dragBoxCell = dragBoxCell;
            _furnitureStructureController = furnitureStructureController;
            _dialogViewDescription = dialogViewDescription;
        }

        // PORTED_RVA: 0x5149dd8
        protected override void OnActivate()
        {
            _container.NotificationAnimation.Play(true);
            Attach();
        }

        // PORTED_RVA: 0x5149fbc
        protected override void OnDeactivate()
        {
            _container.NotificationAnimation.Stop();
            Detach();
        }

        // PORTED_RVA: 0x5149e14
        private void Attach()
        {
            _container.StartButton.onClick.AddListener(OnStartClick);
            _container.TakeAllButton.onClick.AddListener(OnTakeAllClick);
            _container.TakeDragBoxButton.onClick.AddListener(OnTakeDragBoxClick);
            _container.RecipesButton.onClick.AddListener(OnRecipesButtonClick);
        }

        // PORTED_RVA: 0x5149fec
        private void Detach()
        {
            _container.StartButton.onClick.RemoveListener(OnStartClick);
            _container.TakeAllButton.onClick.RemoveListener(OnTakeAllClick);
            _container.TakeDragBoxButton.onClick.RemoveListener(OnTakeDragBoxClick);
            _container.RecipesButton.onClick.RemoveListener(OnRecipesButtonClick);
        }

        // PORTED_RVA: 0x514a194
        private async void OnStartClick()
        {
            if (Utils.LdoePlayerPrefs.GetInt("autofilling_drag_box_workbench_notify") != 0)
            {
                StartRecipe();
                return;
            }

            CancellationToken token = _container.destroyCancellationToken;
            WarningWithCheckboxDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<WarningWithCheckboxDialog>("event_reputation_autofill_notify");
            await AsyncExtensions.WaitForConditionAsync(() => !dialog.IsAnimate && !dialog.IsShow);
            if (token.IsCancellationRequested)
            {
                return;
            }

            dialog.SetupParams(new Dictionary<string, object>
            {
                { "description", _dialogViewDescription.WarningDescriptionId }
            });
            dialog.Show();
            (bool confirmed, bool doNotShowAgain) result = await dialog.WaitAnswerWithAdditionalResult();
            if (!token.IsCancellationRequested && result.confirmed)
            {
                if (result.doNotShowAgain)
                {
                    Utils.LdoePlayerPrefs.SetInt("autofilling_drag_box_workbench_notify", 1);
                }
                StartRecipe();
            }
        }

        // PORTED_RVA: 0x514a23c
        private void StartRecipe()
        {
            if (!_workbench.CheckRecipeReady())
            {
                return;
            }

            IWorkbenchRecipeDescription recipe = _workbench.GetCurrentRecipeByStack();
            _workbench.StartWorkbench();
            _manager.AnalyticsManager.CustomTrack(
                true,
                true,
                _workbench.Description.AnalyticsCategory,
                "input",
                _workbench.Description.Id,
                1,
                recipe.Id);
        }

        // PORTED_RVA: 0x514a398
        private void OnTakeAllClick()
        {
            _buttonsHandler.TakeAll();
        }

        // PORTED_RVA: 0x514a3b0
        private void OnTakeDragBoxClick()
        {
            if (!CanPlaceStackToPlayerInventory())
            {
                ShowNotify();
                return;
            }

            MovePartsToPlayerInventory();
            TakeDragBox();
        }

        // PORTED_RVA: 0x514a554
        private void ShowNotify()
        {
            _container.NotificationLabel.Term = _dialogViewDescription.InventoryFullNotificationTerm;
            _container.NotificationAnimation.Play();
        }

        // PORTED_RVA: 0x514ad1c
        private void OnRecipesButtonClick()
        {
            List<string> recipes = _workbench.Description.Recipes.Keys.ToList();
            ConversionRecipesDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConversionRecipesDialog>("conversion_recipes");
            dialog.Setup(recipes, _workbench, _dialogViewDescription.InventoriesGetter, true);
            dialog.Show();
        }

        // PORTED_RVA: 0x514a3e0
        private bool CanPlaceStackToPlayerInventory()
        {
            if (!_manager.Player.Character.DragBox.IsEmpty())
            {
                return false;
            }

            int countNecessaryFreeCells = GetCountNecessaryFreeCells(GetAllInputInventoriesStacks());
            return countNecessaryFreeCells <= _manager.Player.Character.Inventories.FreeCellsCount();
        }

        // PORTED_RVA: 0x514ae88
        private IEnumerable<IInventoryStack> GetAllInputInventoriesStacks()
        {
            foreach (IInventoryCell cell in _workbench.InputInventories.Cells)
            {
                if (cell != _dragBoxCell && !cell.IsEmpty())
                {
                    yield return cell.Stack;
                }
            }
        }

        // PORTED_RVA: 0x514af08
        private int GetCountNecessaryFreeCells(IEnumerable<IInventoryStack> stacks)
        {
            IInventories inventories = _manager.Player.Character.Inventories;
            int total = 0;
            foreach (IInventoryStack stack in stacks)
            {
                total += InventoriesHelper.GetCountNecessaryFreeCellsForStack(_manager.Player, inventories, stack.Id, stack.GetAmount());
            }
            return total;
        }

        // PORTED_RVA: 0x514a5ac
        private void MovePartsToPlayerInventory()
        {
            foreach (IInventoryCell cell in _workbench.InputInventories.Cells)
            {
                if (cell != _dragBoxCell && !cell.IsEmpty())
                {
                    _manager.Player.Character.Inventories.Add(cell.Stack);
                    cell.Clear();
                }
            }
        }

        // PORTED_RVA: 0x514aae4
        private void TakeDragBox()
        {
            if (_manager.LocationsManager.Current == null)
            {
                return;
            }

            ILocationActionResolver resolver = _manager.References.LocationActionResolversDescriptions[_dialogViewDescription.TakeDragBoxResolverId];
            if (resolver.Check(_manager.LocationsManager.Current.BattleContext, _manager.Player.Character, _furnitureStructureController, new Reasoner()))
            {
                resolver.Resolve(_manager.LocationsManager.Current.BattleContext, _manager.Player.Character, _furnitureStructureController);
            }
            OnDragBoxTaken?.Invoke();
        }
    }
}
