// PORTED_CLASS: Assets.Core.Models.Location.WorkbenchBuildingFurnitureLocationDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class WorkbenchBuildingFurnitureLocationDescription : BuildingFurnitureLocationDescription
    {
        private readonly InventoryStackInitData _inputStack;
        private readonly InventoryStackInitData _outputStack;
        private readonly InventoryStackInitData _fuelStack;
        private readonly string _inputLootPool;
        private readonly string _outputLootPool;
        private readonly string _fuelLootPool;

        // PORTED_RVA: 0x5d143dc
        public InventoryStackInitData InputStack => _inputStack;
        // PORTED_RVA: 0x5d143e4
        public InventoryStackInitData OutputStack => _outputStack;
        // PORTED_RVA: 0x5d143ec
        public InventoryStackInitData FuelStack => _fuelStack;
        // PORTED_RVA: 0x5d143f4
        public string InputLootPool => _inputLootPool;
        // PORTED_RVA: 0x5d143fc
        public string OutputLootPool => _outputLootPool;
        // PORTED_RVA: 0x5d14404
        public string FuelLootPool => _fuelLootPool;

        // PORTED_RVA: 0x5d13bb0
        public WorkbenchBuildingFurnitureLocationDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inputStack = BuildStackInitData(descrNode.TryGetNode("input_stack"));
            _outputStack = BuildStackInitData(descrNode.TryGetNode("output_stack"));
            _fuelStack = BuildStackInitData(descrNode.TryGetNode("fuel_stack"));
            _inputLootPool = descrNode.GetString("input_loot_pool", string.Empty);
            _outputLootPool = descrNode.GetString("output_loot_pool", string.Empty);
            _fuelLootPool = descrNode.GetString("fuel_loot_pool", string.Empty);
        }

        // PORTED_RVA: 0x5d13d70
        private static InventoryStackInitData BuildStackInitData(IDictionary<string, object> stackNode)
        {
            if (stackNode == null || stackNode.Count == 0)
            {
                return null;
            }
            string stackId = stackNode.GetString("stack_id", string.Empty);
            if (string.IsNullOrEmpty(stackId))
            {
                return null;
            }
            IDictionary<string, object> stackDict = stackNode.GetNode("stack");
            Dictionary<string, IAmount> amounts = new Dictionary<string, IAmount>(stackDict.Count);
            foreach (string key in stackDict.Keys)
            {
                IDictionary<string, object> entryNode = stackDict.GetNode(key);
                amounts.Add(key, FactoryManager.Factory.Build<IAmount>(entryNode.GetString("type", string.Empty), entryNode));
            }
            return new InventoryStackInitData(stackId, amounts, 1f);
        }
    }
}
