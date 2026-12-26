// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.InventoryCategoryController
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class InventoryCategoryController : BaseBuilderCategoryController
    {
        // PORTED_RVA: 0x4cb1354
        public InventoryCategoryController(GameManager manager, BattleController battleController, IBuilderCategoryDescription description, string subsectionsType)
            : base(manager, battleController, description, subsectionsType)
        {
        }

        // PORTED_RVA: 0x4cb1358
        protected override BuilderItemsSortedCollection PrepareCategoryBuilderItemsData()
        {
            BuilderItemsSortedCollection result = new BuilderItemsSortedCollection();
            foreach (IInventoryCell cell in _manager.Player.Character.Inventories.Cells)
            {
                cell.StackAdded += OnStackAdded;
                cell.StackRemoved += OnStackRemoved;
                TryAddBuilderItem(result, cell, cell.Stack);
            }
            return result;
        }

        // PORTED_RVA: 0x4cb1c78
        private void OnStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            TryAddBuilderItem(BuilderItemsData, cell, stack);
        }

        // PORTED_RVA: 0x4cb1c8c
        private void OnStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            TryRemoveBuilderItem(cell);
        }

        // PORTED_RVA: 0x4cb18a8
        private void TryAddBuilderItem(BuilderItemsSortedCollection builderItemsData, IInventoryCell cell, IInventoryStack stack)
        {
            if (cell.IsEmpty())
            {
                return;
            }

            if (!cell.Stack.GetDescription().Tags.Contains("furniture"))
            {
                return;
            }

            if (!CategoryDescription.ContainsBuilding(cell.Stack.Id))
            {
                return;
            }

            builderItemsData.Add(cell.CellIndex, CreateBuilderItemDataProvider().WithInventoryStack(stack));
        }

        // PORTED_RVA: 0x4cb1c90
        private void TryRemoveBuilderItem(IInventoryCell cell)
        {
            if (BuilderItemsData.ContainsKey(cell.CellIndex))
            {
                BuilderItemsData.RemoveAtKey(cell.CellIndex);
                SelectedBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4cb1e04
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            foreach (IInventoryCell cell in _manager.Player.Character.Inventories.Cells)
            {
                cell.StackAdded -= OnStackAdded;
                cell.StackRemoved -= OnStackRemoved;
            }
        }
    }
}
