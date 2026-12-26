// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CircularSaw.WorkbenchDragBoxRecipeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.CircularSaw
{
    public class WorkbenchDragBoxRecipeController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly CircularSawDialogContainer _container;
        private readonly IInventoryCell _dragBoxCell;
        private readonly DragBoxWorkbench _workbench;
        private readonly InventoryUiController _inventoryUiController;
        private readonly CircularSawDialogViewDescription _dialogViewDescription;
        private GameObject _recipeInventoryCellPrefab;
        private readonly List<WorkbenchInputInventoryCellController> _recipeInventoryCellsList = new List<WorkbenchInputInventoryCellController>();
        private readonly List<GameObject> _instantiatedPrefabsList = new List<GameObject>();
        private readonly List<IInventories> _attachedInventories = new List<IInventories>();

        // PORTED_RVA: 0x51478d8
        public WorkbenchDragBoxRecipeController(
            GameManager manager,
            CircularSawDialogContainer container,
            IInventoryCell dragBoxCell,
            DragBoxWorkbench workbench,
            InventoryUiController inventoryUiController,
            CircularSawDialogViewDescription dialogViewDescription)
        {
            _manager = manager;
            _container = container;
            _dragBoxCell = dragBoxCell;
            _workbench = workbench;
            _inventoryUiController = inventoryUiController;
            _dialogViewDescription = dialogViewDescription;
        }

        // PORTED_RVA: 0x514c29c
        protected override void OnActivate()
        {
            foreach (IInventoryCell cell in _workbench.InputInventories.Cells)
            {
                if (cell == _dragBoxCell)
                {
                    continue;
                }

                _recipeInventoryCellPrefab = _manager.LoadManager.GetLoader(Any.Addressable.BundleType.Ui).Get<GameObject>("prefab_DragBoxInputInventoryCell");
                GameObject instance = Object.Instantiate(_recipeInventoryCellPrefab, _container.InputInventoryCellsRoot);
                WorkbenchInputInventoryCellController controller = new WorkbenchInputInventoryCellController(
                    _manager,
                    cell,
                    _inventoryUiController,
                    _dragBoxCell,
                    _container,
                    instance.GetComponent<WorkbenchInputInventoryCellContainer>(),
                    _dialogViewDescription);
                controller.Activate();
                _recipeInventoryCellsList.Add(controller);
                _instantiatedPrefabsList.Add(instance);
            }

            UpdateRecipe();
            UpdateAutoFillButton();
            Attach();
        }

        // PORTED_RVA: 0x514d0ac
        protected override void OnDeactivate()
        {
            Detach();
            foreach (WorkbenchInputInventoryCellController controller in _recipeInventoryCellsList)
            {
                controller.Deactivate();
            }
            _recipeInventoryCellsList.Clear();

            foreach (GameObject go in _instantiatedPrefabsList)
            {
                Object.Destroy(go);
            }
            _instantiatedPrefabsList.Clear();
        }

        // PORTED_RVA: 0x514ca64
        private void Attach()
        {
            _dragBoxCell.StackAdded += OnDragBoxStackAddedOrRemoved;
            _dragBoxCell.StackRemoved += OnDragBoxStackAddedOrRemoved;
            _container.AutoFillButton.onClick.AddListener(OnAutoFillClick);
            foreach (CommonInventoriesContext context in _dialogViewDescription.InventoriesGetter.GetInventories(_manager.Player))
            {
                if (context.Inventories == null)
                {
                    continue;
                }
                context.Inventories.InventoryChanged += OnInventoryChanged;
                _attachedInventories.Add(context.Inventories);
            }
        }

        // PORTED_RVA: 0x514d37c
        private void Detach()
        {
            _dragBoxCell.StackAdded -= OnDragBoxStackAddedOrRemoved;
            _dragBoxCell.StackRemoved -= OnDragBoxStackAddedOrRemoved;
            _container.AutoFillButton.onClick.RemoveListener(OnAutoFillClick);
            foreach (IInventories inventories in _attachedInventories)
            {
                inventories.InventoryChanged -= OnInventoryChanged;
            }
            _attachedInventories.Clear();
        }

        // PORTED_RVA: 0x514d770
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateAutoFillButton();
        }

        // PORTED_RVA: 0x514ca34
        private void UpdateAutoFillButton()
        {
            _container.AutoFillButton.interactable = HasNeededStacks();
        }

        // PORTED_RVA: 0x514d774
        private bool HasNeededStacks()
        {
            foreach (CommonInventoriesContext context in _dialogViewDescription.InventoriesGetter.GetInventories(_manager.Player))
            {
                if (context.Inventories == null)
                {
                    continue;
                }
                foreach (WorkbenchInputInventoryCellController cell in _recipeInventoryCellsList)
                {
                    if (!cell.IsReachedMaxAmount && context.Inventories.Contains(cell.StackId))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x514de30
        private void OnAutoFillClick()
        {
            FillRecipe();
        }

        // PORTED_RVA: 0x514de34
        private void FillRecipe()
        {
            foreach (CommonInventoriesContext context in _dialogViewDescription.InventoriesGetter.GetInventories(_manager.Player))
            {
                foreach (WorkbenchInputInventoryCellController cell in _recipeInventoryCellsList)
                {
                    if (context.Inventories == null)
                    {
                        continue;
                    }
                    IInventoryStack[] stacks = context.Inventories.GetStacksById(cell.StackId).ToArray();
                    for (int i = 0; i < stacks.Length; i++)
                    {
                        cell.AddStack(stacks[i]);
                        if (cell.IsReachedMaxAmount)
                        {
                            break;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x514e938
        private void OnDragBoxStackAddedOrRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateRecipe();
        }

        // PORTED_RVA: 0x514c960
        private void UpdateRecipe()
        {
            if (_dragBoxCell.IsEmpty())
            {
                ClearInputCells();
                return;
            }

            IWorkbenchRecipeDescription currentRecipe = _workbench.GetCurrentRecipeByStack();
            UpdateInputCellsByRecipe(currentRecipe);
        }

        // PORTED_RVA: 0x514ea98
        private void UpdateInputCellsByRecipe(IWorkbenchRecipeDescription recipe)
        {
            if (recipe == null)
            {
                return;
            }

            int i;
            for (i = 0; i < recipe.Price.Count - 1 && i < _recipeInventoryCellsList.Count; i++)
            {
                _recipeInventoryCellsList[i].UpdateStackData(recipe.Price[i + 1].Item1, recipe.Price[i + 1].Item2.GetValue());
            }

            for (int j = recipe.Price.Count - 1; j < _recipeInventoryCellsList.Count; j++)
            {
                _recipeInventoryCellsList[j].UpdateStackData(string.Empty, 0);
            }
        }

        // PORTED_RVA: 0x514e93c
        private void ClearInputCells()
        {
            foreach (WorkbenchInputInventoryCellController cell in _recipeInventoryCellsList)
            {
                cell.UpdateStackData(string.Empty, 0);
            }
        }
    }
}
