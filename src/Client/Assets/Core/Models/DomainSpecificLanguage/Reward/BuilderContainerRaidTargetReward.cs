// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.BuilderContainerRaidTargetReward
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Tuple;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class BuilderContainerRaidTargetReward : Reward
    {
        private readonly string _weightPowerArgument;
        private readonly int _defaultLootPriority;
        private readonly IDictionary<string, int> _lootPriority;
        private readonly int _defaultLootWeight;
        private readonly IDictionary<string, int> _lootWeight;
        private readonly IList<string> _notNeededLoot;

        // PORTED_RVA: 0x46d6808
        public BuilderContainerRaidTargetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _weightPowerArgument = descrNode.GetString("weight_power_argument", "");
            _defaultLootPriority = descrNode.GetInt("default_loot_priority");
            _lootPriority = BuildDictionaryStringInt(descrNode.GetNode("loot_priority"));
            _defaultLootWeight = descrNode.GetInt("default_loot_weight");
            _lootWeight = BuildDictionaryStringInt(descrNode.GetNode("loot_weight"));
            _notNeededLoot = descrNode.GetStringList("not_needed_loot");
        }

        // PORTED_RVA: 0x46d69b4
        private IDictionary<string, int> BuildDictionaryStringInt(IDictionary<string, object> descrNode)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (string key in descrNode.Keys)
            {
                result.Add(key, descrNode.GetInt(key));
            }
            return result;
        }

        // PORTED_RVA: 0x46d6d50
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Get<IInventories>("inventories");
            double weightPower = arguments.GetDouble(_weightPowerArgument);
            List<CustomTuple<string, int>> stacks = new List<CustomTuple<string, int>>();

            foreach (IInventory inventory in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        IInventoryStack stack = cell.Stack;
                        string stackId = stack.Id;
                        if (!_notNeededLoot.Contains(stackId))
                        {
                            stacks.Add(new CustomTuple<string, int>(stackId, stack.GetAmount()));
                        }
                    }
                }
            }

            stacks.Sort(InventoryStackComparator);

            List<CustomTuple<string, int>> toRemove = new List<CustomTuple<string, int>>();
            foreach (CustomTuple<string, int> stack in stacks)
            {
                string stackId = stack.Item1;
                int weight = _lootWeight.ContainsKey(stackId) ? _lootWeight[stackId] : _defaultLootWeight;
                int count = weight == 0 ? int.MaxValue : (int)(long)(weightPower / weight);
                int removeAmount = Math.Min(count, stack.Item2);
                toRemove.Add(new CustomTuple<string, int>(stackId, removeAmount));
                weightPower -= removeAmount * weight;
                if (weightPower <= 0.0)
                {
                    break;
                }
            }

            foreach (CustomTuple<string, int> stack in toRemove)
            {
                inventories.RemoveStackAmount(stack.Item1, stack.Item2);
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46d7ae8
        private int InventoryStackComparator(CustomTuple<string, int> a, CustomTuple<string, int> b)
        {
            int priorityA = _lootPriority.ContainsKey(a.Item1) ? _lootPriority[a.Item1] : _defaultLootPriority;
            int priorityB = _lootPriority.ContainsKey(b.Item1) ? _lootPriority[b.Item1] : _defaultLootPriority;
            if (priorityA < priorityB)
            {
                return 1;
            }
            if (priorityB < priorityA)
            {
                return -1;
            }
            return 0;
        }
    }
}
