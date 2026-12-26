// PORTED_CLASS: Assets.Core.Models.Location.ContainerBuildingFurnitureLocationDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class ContainerBuildingFurnitureLocationDescription : BuildingFurnitureLocationDescription
    {
        private readonly List<InventoryStackInitData> _stacks;
        private readonly string _colorId;
        private readonly string _lootPool;

        // PORTED_RVA: 0x5cef558
        public IReadOnlyList<InventoryStackInitData> Stacks => _stacks;

        // PORTED_RVA: 0x5cef560
        public string ColorId => _colorId;

        // PORTED_RVA: 0x5cef568
        public string LootPool => _lootPool;

        // PORTED_RVA: 0x5ceebf4
        public ContainerBuildingFurnitureLocationDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stacks = new List<InventoryStackInitData>();
            IList<IDictionary<string, object>> stacksNode = descrNode.GetNodeList("stacks");
            for (int i = 0; i < stacksNode.Count; i++)
            {
                InventoryStackInitData stackInitData = BuildStackInitData(stacksNode[i]);
                if (stackInitData != null)
                {
                    _stacks.Add(stackInitData);
                }
            }
            _colorId = descrNode.GetString("color_id", string.Empty);
            _lootPool = descrNode.GetString("loot_pool", string.Empty);
        }

        // PORTED_RVA: 0x5ceeebc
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
            float probability = stackNode.GetFloat("probability", 1f);
            IDictionary<string, object> stackData = stackNode.GetNode("stack");
            Dictionary<string, IAmount> amounts = new Dictionary<string, IAmount>(stackData.Count);
            foreach (string key in stackData.Keys)
            {
                IDictionary<string, object> node = stackData.GetNode(key);
                string type = node.GetString("type", string.Empty);
                amounts.Add(key, FactoryManager.Factory.Build<IAmount>(type, node));
            }
            return new InventoryStackInitData(stackId, amounts, probability);
        }
    }
}
