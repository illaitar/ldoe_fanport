// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchProductionController
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class WorkbenchProductionController : WorkbenchStructureController
    {
        private IInventories _inputInventories;
        private IInventories _outputInventories;
        private WorkbenchProductionContainer _container;

        // PORTED_RVA: 0x4c59164
        private IInventoryCell InputInventoryCell => _inputInventories.InventoryParts[0].Cells[0];

        // PORTED_RVA: 0x4c592c8
        private IInventoryStack InputInventoryStack => InputInventoryCell?.Stack;

        // PORTED_RVA: 0x4c5937c
        private IInventoryCell OutputInventoryCell => _outputInventories.InventoryParts[0].Cells[0];

        // PORTED_RVA: 0x4c594e0
        private IInventoryStack OutputInventoryStack => OutputInventoryCell?.Stack;

        // PORTED_RVA: 0x4c59594
        protected override void OnInit()
        {
            base.OnInit();
            _container = (WorkbenchProductionContainer)Container;
        }

        // PORTED_RVA: 0x4c59624
        protected override void OnAttach()
        {
            base.OnAttach();
            _inputInventories = WorkbenchFurniture.Workbench.InputInventories;
            _outputInventories = WorkbenchFurniture.Workbench.OutputInventories;
            WorkbenchFurniture.Workbench.InventoriesChanged += OnInventoriesChanged;
            _inputInventories.InventoryChanged += OnInventoriesChanged;
            _outputInventories.InventoryChanged += OnInventoriesChanged;
            WorkbenchChanged();
        }

        // PORTED_RVA: 0x4c5a298
        public override void Dispose()
        {
            base.Dispose();
            if (_container != null)
            {
                _container.ResetProductionState();
            }

            if (WorkbenchFurniture == null)
            {
                return;
            }

            WorkbenchFurniture.Workbench.InventoriesChanged -= OnInventoriesChanged;
            _inputInventories.InventoryChanged -= OnInventoriesChanged;
            _outputInventories.InventoryChanged -= OnInventoriesChanged;
        }

        // PORTED_RVA: 0x4c5a54c
        private void OnInventoriesChanged(IInventories inventories)
        {
            WorkbenchChanged();
        }

        // PORTED_RVA: 0x4c5a54c
        private void OnInventoriesChanged(IWorkbench workbench)
        {
            WorkbenchChanged();
        }

        // PORTED_RVA: 0x4c59978
        private void WorkbenchChanged()
        {
            string inputStackId = string.Empty;
            string outputStackId = string.Empty;
            int inputCount = 0;
            int outputCount = 0;
            var inputStack = InputInventoryStack;
            var outputStack = OutputInventoryStack;

            foreach (var recipeId in WorkbenchFurniture.Workbench.Description.Recipes.Keys)
            {
                var recipe = References.Instance.WorkbenchRecipes[recipeId];
                var price = recipe.Price[0];
                var reward = recipe.RewardStack;

                if (inputStack != null && inputStack.Id == price.Item1)
                {
                    int amount = inputStack.GetAmount();
                    int rewardAmount = reward.Item2.GetValue();
                    int priceAmount = price.Item2.GetValue();
                    inputCount = priceAmount != 0 ? rewardAmount * amount / priceAmount : 0;
                    inputStackId = inputStack.Id;
                }

                if (outputStack != null && outputStack.Id == reward.Item1)
                {
                    outputCount = outputStack.GetAmount();
                    outputStackId = outputStack.Id;
                }
            }

            ChangeView(inputCount, outputCount, inputStackId, outputStackId);
        }

        // PORTED_RVA: 0x4c5a550
        private void ChangeView(int inputCount, int outputCount, string inputStackId, string outputStackId)
        {
            _container.UpdateProductionState(
                inputCount,
                outputCount,
                string.IsNullOrEmpty(outputStackId) ? inputStackId : outputStackId,
                () => UpdateBrokenState(Building.IsBroken, true));
        }

        // PORTED_RVA: 0x4c5a620
        public override void BlueprintViewChanded(bool selectable)
        {
            if (selectable)
            {
                WorkbenchChanged();
            }
        }

        // PORTED_RVA: 0x4c5a62c
        public void OnDrawGizmos()
        {
            if (_container == null)
            {
                return;
            }

            foreach (var bed in _container.GardenBeds)
            {
                bed.DrawGizmos();
            }
        }

        // PORTED_RVA: 0x4c5a7a8
        public WorkbenchProductionController()
        {
        }
    }
}
