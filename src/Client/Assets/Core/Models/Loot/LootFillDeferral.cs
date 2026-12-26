// PORTED_CLASS: Assets.Core.Models.Loot.LootFillDeferral
using System;
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.Loot
{
    public sealed class LootFillDeferral : IDisposable
    {
        private readonly List<LootFillEntry> _entries = new List<LootFillEntry>();
        private readonly List<int> _ranks = new List<int>();
        private LootFillDeferral _previous;
        private int _locationSeed;
        private bool _isActive;

        // PORTED_RVA: 0x5cd6368
        // PORTED_RVA: 0x5cd63b0
        public static LootFillDeferral Current { get; private set; }

        // PORTED_RVA: 0x5cd6408
        public LootFillDeferral Begin(int locationSeed)
        {
            if (_isActive)
            {
                throw new InvalidOperationException("Loot fill deferral is already collecting");
            }

            _locationSeed = locationSeed;
            _isActive = true;
            _previous = Current;
            _entries.Clear();
            Current = this;
            return this;
        }

        // PORTED_RVA: 0x5cd6558
        public static bool TryDefer(ILootFillTarget target, IInventories inventories, LootPoolDescription pool, string channelTail, int placeSeed)
        {
            LootFillDeferral current = Current;
            if (target == null || current == null || pool == null)
            {
                return false;
            }

            current._entries.Add(new LootFillEntry(target, inventories, pool, channelTail, placeSeed));
            return true;
        }

        // PORTED_RVA: 0x5cd6748
        public void Dispose()
        {
            if (!_isActive)
            {
                return;
            }

            _isActive = false;
            Current = _previous;
            _previous = null;
            try
            {
                AssignQuantiles();
                for (int i = 0; i < _entries.Count; i++)
                {
                    LootFillEntry entry = _entries[i];
                    entry.Target.FillLoot(entry.Inventories, entry.Pool, entry.ChannelTail, entry.PlaceSeed, entry.Quantile);
                }
            }
            finally
            {
                _entries.Clear();
                _ranks.Clear();
            }
        }

        // PORTED_RVA: 0x5cd6a78
        private void AssignQuantiles()
        {
            LootBudgetQuantileHelper.AssignQuantiles(_entries, _locationSeed, _ranks);
        }

        // PORTED_RVA: 0x5cd6be4
        public LootFillDeferral()
        {
        }
    }
}
