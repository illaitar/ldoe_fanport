// PORTED_CLASS: Assets.Core.Models.Loot.LootExtraBudget
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Kefir.Runtime.Utility;

namespace Assets.Core.Models.Loot
{
    public static class LootExtraBudget
    {
        private const string _rollChannel = "loot_extra_budget_roll";
        private const string _fillChannel = "loot_extra_budget_fill";

        // PORTED_RVA: 0x5cd5c94
        public static bool TryRoll(LootPoolDescription pool, int placeSeed, IEntity entity, IArguments arguments, out double budget, out Random random, bool force = false)
        {
            budget = 0d;
            random = null;
            if (pool == null || pool.ExtraBudget == null)
            {
                return false;
            }

            LootExtraBudgetDescription extra = pool.ExtraBudget;
            if (extra.Entries.Count == 0 || float.IsNaN(extra.Probability))
            {
                return false;
            }

            if (!force)
            {
                if (extra.Probability <= 0f || SeedHash.Unit(_rollChannel, placeSeed) > extra.Probability)
                {
                    return false;
                }
            }

            int seed = SeedHash.Of(_fillChannel, placeSeed);
            using (new RandomScope(seed))
            {
                budget = extra.Budget.Generate(entity, arguments);
            }

            random = new Random(seed);
            return true;
        }

        // PORTED_RVA: 0x5cd6000
        public static int Fill(LootPoolDescription pool, IDictionary<string, float> prices, IDictionary<string, StackDropListDescription> dropLists, double budget, Random random, List<LootFillItem> result, LootCellCost cellCost, int maxCells, LootFiller.Outcome outcome = default)
        {
            if (pool == null || pool.ExtraBudget == null)
            {
                return 0;
            }

            LootFiller.Fill(pool.ExtraBudget.Entries, prices, dropLists, budget, random, result, cellCost, maxCells, outcome, 0d);
            if (cellCost == null)
            {
                return CountCellsWithoutCost(result);
            }

            int used = cellCost.Used;
            cellCost.KeepPlaced();
            return used;
        }

        // PORTED_RVA: 0x5cd6114
        private static int CountCellsWithoutCost(List<LootFillItem> result)
        {
            if (result == null || result.Count < 1)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < result.Count; i++)
            {
                total += result[i].Amount;
            }

            return total;
        }
    }
}
