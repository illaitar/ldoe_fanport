// PORTED_CLASS: Assets.Core.Models.Loot.LootBudgetQuantileHelper
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location;

namespace Assets.Core.Models.Loot
{
    public static class LootBudgetQuantileHelper
    {
        private const string _rankChannel = "loot_budget_rank";
        private const string _swapChannel = "loot_budget_rank_swap";
        private const string _jitterChannel = "loot_budget_jitter";
        private const double _unassigned = -1d;

        // PORTED_RVA: 0x5cd2b58
        public static int RankSeed(string poolId, string channelTail, int locationSeed)
        {
            int salt = SeedHash.Of(_rankChannel, locationSeed);
            return SeedHash.Of(poolId, channelTail, salt);
        }

        // PORTED_RVA: 0x5cd2bc8
        public static void ShuffleRanks(int count, int seed, List<int> ranks)
        {
            if (ranks == null)
            {
                return;
            }

            ranks.Clear();
            for (int i = 0; i < count; i++)
            {
                ranks.Add(i);
            }

            for (int i = 0; i < count - 1; i++)
            {
                int remaining = count - i;
                int swapIndex = i + SeedHash.Of(_swapChannel, seed ^ i) % remaining;
                int temp = ranks[swapIndex];
                ranks[swapIndex] = ranks[i];
                ranks[i] = temp;
            }
        }

        // PORTED_RVA: 0x5cd2d80
        public static void AssignQuantiles(List<LootFillEntry> entries, int locationSeed, List<int> ranks)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                SetQuantile(entries, i, _unassigned);
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i].Quantile != _unassigned)
                {
                    continue;
                }

                LootFillEntry first = entries[i];
                int stratumCount = 0;
                for (int j = i; j < entries.Count; j++)
                {
                    if (IsSameStratum(first, entries[j]))
                    {
                        stratumCount++;
                    }
                }

                int seed = RankSeed(first.Pool.Id, first.ChannelTail, locationSeed);
                ShuffleRanks(stratumCount, seed, ranks);

                int rankIndex = 0;
                for (int j = i; j < entries.Count; j++)
                {
                    if (IsSameStratum(first, entries[j]))
                    {
                        double quantile = stratumCount < 2
                            ? double.NaN
                            : Quantile(ranks[rankIndex], stratumCount, entries[j].PlaceSeed);
                        SetQuantile(entries, j, quantile);
                        rankIndex++;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5cd3188
        public static double Quantile(int rank, int count, int placeSeed)
        {
            if (count < 1)
            {
                return double.NaN;
            }

            float jitter = SeedHash.Unit(_jitterChannel, placeSeed);
            return (rank + (double)jitter) / count;
        }

        // PORTED_RVA: 0x5cd3034
        private static void SetQuantile(List<LootFillEntry> entries, int index, double quantile)
        {
            LootFillEntry entry = entries[index];
            entry.Quantile = quantile;
            entries[index] = entry;
        }

        // PORTED_RVA: 0x5cd30f8
        private static bool IsSameStratum(LootFillEntry first, LootFillEntry second)
        {
            if (first.Pool.Id != second.Pool.Id)
            {
                return false;
            }

            return string.Equals(first.ChannelTail ?? string.Empty, second.ChannelTail ?? string.Empty, StringComparison.Ordinal);
        }
    }
}
