// PORTED_CLASS: Assets.Core.Models.Users.Migrations.StacksMaxDurabilityMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class StacksMaxDurabilityMigration : InventoriesMigration
    {
        private readonly Descriptions<InventoryStackDescription> _inventoryStack;
        private readonly Dictionary<string, int> _stacksInfo;

        // PORTED_RVA: 0x6033dd0
        public StacksMaxDurabilityMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _stacksInfo = new Dictionary<string, int>();
            _inventoryStack = context.References.InventoryStacks;
            IList<IDictionary<string, object>> stacks = node.GetNodeList("stacks");
            for (int i = 0; i < stacks.Count; i++)
            {
                IDictionary<string, object> stack = stacks[i];
                _stacksInfo.Add(stack.GetString("stack_id", ""), stack.GetInt("previous_max_duration", 0));
            }
        }

        // PORTED_RVA: 0x60341cc
        protected override int MigrateCell(IDictionary<string, object> cellNode)
        {
            string stackId = cellNode.GetString("stack_id", "");
            if (_stacksInfo.TryGetValue(stackId, out int prevMax))
            {
                IDictionary<string, object> stack = cellNode.GetOrCreateNode("stack");
                if (stack.ContainsKey("durability") && stack.GetInt("durability", 0) >= prevMax)
                {
                    stack["durability"] = ((DurabilityInventoryStackDescription)_inventoryStack[stackId]).MaxDurability;
                    cellNode["stack"] = stack;
                }
            }

            return 0;
        }

        // PORTED_RVA: 0x60344d4
        protected override int MigrateInbox(IDictionary<string, object> node)
        {
            return 0;
        }

        // PORTED_RVA: 0x60344dc
        protected override void Compensate(IDictionary<string, object> node, int migratedCellsCount)
        {
        }
    }
}
