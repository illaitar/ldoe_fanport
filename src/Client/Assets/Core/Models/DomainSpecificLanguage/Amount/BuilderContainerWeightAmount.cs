// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BuilderContainerWeightAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class BuilderContainerWeightAmount : Amount
    {
        private readonly int _defaultLootWeight;
        private readonly IDictionary<string, int> _lootWeight;

        // PORTED_RVA: 0x47c9b8c
        public BuilderContainerWeightAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _defaultLootWeight = descrNode.GetInt("default_loot_weight", 0);
            _lootWeight = BuildDictionaryStringInt(descrNode.GetNode("loot_weight"));
        }

        // PORTED_RVA: 0x47c9c34
        private IDictionary<string, int> BuildDictionaryStringInt(IDictionary<string, object> descrNode)
        {
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            foreach (string key in descrNode.Keys)
            {
                dictionary.Add(key, descrNode.GetInt(key, 0));
            }
            return dictionary;
        }

        // PORTED_RVA: 0x47c9fd0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            IInventories inventories = entity.Get<IInventories>("inventories");
            double result = 0.0;
            foreach (IInventory part in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        IInventoryStack stack = cell.Stack;
                        int weight = _lootWeight.ContainsKey(stack.Id) ? _lootWeight[stack.Id] : _defaultLootWeight;
                        result += stack.GetAmount() * weight;
                    }
                }
            }
            return result;
        }
    }
}
