// PORTED_CLASS: Assets.Core.Manager.RaidStatsAnalyticsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Manager
{
    public sealed class RaidStatsAnalyticsDescription : Description
    {
        public sealed class ToolUsageDescription : Description
        {
            // PORTED_RVA: 0x5785944
            public IList<string> Stacks { get; }

            // PORTED_RVA: 0x578594c
            public int DurabilityPrice { get; }

            // PORTED_RVA: 0x5785954
            public bool UseDurability => DurabilityPrice > 0;

            // PORTED_RVA: 0x5785964
            public bool SpentOnUnlock { get; }

            // PORTED_RVA: 0x578596c
            public bool CountDestroyedWalls { get; }

            // PORTED_RVA: 0x5785974
            public bool TrackedByInventory => !SpentOnUnlock && !CountDestroyedWalls;

            // PORTED_RVA: 0x5785810
            public ToolUsageDescription(IDictionary<string, object> descrNode)
                : base(string.Empty, descrNode)
            {
                Stacks = descrNode.GetStringList("stacks");
                DurabilityPrice = descrNode.GetInt("durability_price", 0);
                CountDestroyedWalls = descrNode.GetBool("count_destroyed_walls", false);
                SpentOnUnlock = !CountDestroyedWalls && descrNode.GetBool("spent_on_unlock", true);
            }
        }

        // PORTED_RVA: 0x578528c
        public bool SendToDevToDev { get; }

        // PORTED_RVA: 0x5785294
        public bool SendToFluent { get; }

        // PORTED_RVA: 0x578529c
        public string Category { get; }

        // PORTED_RVA: 0x57852a4
        public HashSet<string> GlobalMapLocations { get; }

        // PORTED_RVA: 0x57852ac
        public string InventoriesGetter { get; }

        // PORTED_RVA: 0x57852b4
        public Dictionary<string, ToolUsageDescription> ToolUsagesByField { get; }

        // PORTED_RVA: 0x57852bc
        public RaidStatsAnalyticsDescription(IDictionary<string, object> descrNode)
            : base("halloween_26_raid_stats", descrNode)
        {
            SendToDevToDev = descrNode.GetBool("send_to_dev_to_dev", true);
            SendToFluent = descrNode.GetBool("send_to_fluent", true);
            Category = descrNode.GetString("category", "halloween_26_raid_stats");
            GlobalMapLocations = descrNode.GetHashSetString("global_map_locations");
            InventoriesGetter = descrNode.GetString("inventories_getter", "inventories_for_player_and_bike_and_dog_inventories");
            ToolUsagesByField = new Dictionary<string, ToolUsageDescription>();
            IDictionary<string, object> toolUsagesNode = descrNode.TryGetNode("tool_usages");
            foreach (string key in toolUsagesNode.Keys)
            {
                ToolUsagesByField[key] = new ToolUsageDescription(toolUsagesNode.GetNode(key));
            }
        }
    }
}
