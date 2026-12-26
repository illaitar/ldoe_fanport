// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LootTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LootTreeNodeDescription : BehaviourTreeNodeDescription<LootTreeNode>
    {
        private readonly HashSet<string> _avoidsToLoot;

        // PORTED_RVA: 0x469764c
        public int Amount { get; }

        // PORTED_RVA: 0x4697654
        public LootTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Amount = descrNode.GetInt("amount", 0);
            HashSet<string> defaults = new HashSet<string>
            {
                "drag_box",
                "engine_good_portable",
                "engine_bad_portable",
            };
            _avoidsToLoot = descrNode.GetHashSetString("avoids_to_loot", defaults);
        }

        // PORTED_RVA: 0x4697318
        public bool CheckAllowToLoot(IInventoryStack stack)
        {
            if (stack == null)
            {
                return false;
            }

            return !_avoidsToLoot.Contains(stack.GetDescription().Id);
        }
    }
}
