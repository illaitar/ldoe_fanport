// PORTED_CLASS: Assets.Core.Models.Location.FurniturePoolSamplingCopy
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Location
{
    public sealed class FurniturePoolSamplingCopy : ISlotSamplingEntry
    {
        // PORTED_RVA: 0x5cf174c
        public FurniturePoolEntryDescription Entry { get; }

        // PORTED_RVA: 0x5cf1754
        public string Id => Entry.Id;

        // PORTED_RVA: 0x5cf176c
        public float Weight => Entry.Weight;

        // PORTED_RVA: 0x5cf1784
        public int SamplingMin { get; }

        // PORTED_RVA: 0x5cf178c
        public string AvailableRequirementId => Entry.AvailableRequirementId;

        // PORTED_RVA: 0x5cf17a4
        public int RelatedSlotIndex { get; }

        // PORTED_RVA: 0x5cf17ac
        public string RelatedSlotRequirementId => null;

        // PORTED_RVA: 0x5cf17b4
        public int FallbackSamplingMin => 0;

        // PORTED_RVA: 0x5cf17bc
        private FurniturePoolSamplingCopy(FurniturePoolEntryDescription entry, int copyIndex, int relatedSlotIndex)
        {
            Entry = entry;
            SamplingMin = copyIndex < entry.SamplingMin ? 1 : 0;
            RelatedSlotIndex = relatedSlotIndex;
        }

        // PORTED_RVA: 0x5cf1818
        public static void Expand(FurniturePoolDescription pool, IReadOnlyList<FurnitureSlotDescription> slots, Func<string, bool> isRequirementMet, List<FurniturePoolSamplingCopy> copies)
        {
            foreach (FurniturePoolEntryDescription entry in pool.Entries)
            {
                if (!TryResolvePins(entry.Id, slots, isRequirementMet, out int pinnedCount))
                {
                    continue;
                }
                int targetCount = Math.Max(entry.ResolveCopiesCount(slots.Count), pinnedCount);
                int added = 0;
                for (int i = 0; i < slots.Count && added < pinnedCount; i++)
                {
                    if (slots[i].PinnedEntry == entry.Id && IsPinHonoured(slots[i], isRequirementMet))
                    {
                        copies.Add(new FurniturePoolSamplingCopy(entry, added, i));
                        added++;
                    }
                }
                while (added < targetCount)
                {
                    copies.Add(new FurniturePoolSamplingCopy(entry, added, -1));
                    added++;
                }
            }
        }

        // PORTED_RVA: 0x5cf1ebc
        private static bool TryResolvePins(string entryId, IReadOnlyList<FurnitureSlotDescription> slots, Func<string, bool> isRequirementMet, out int pinnedCount)
        {
            pinnedCount = 0;
            foreach (FurnitureSlotDescription slot in slots)
            {
                if (slot.PinnedEntry != entryId)
                {
                    continue;
                }
                if (IsPinHonoured(slot, isRequirementMet))
                {
                    pinnedCount++;
                }
                else if (slot.PinFallback != SlotPinFallback.Draw)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5cf21c8
        private static bool IsPinHonoured(FurnitureSlotDescription slot, Func<string, bool> isRequirementMet)
        {
            return string.IsNullOrEmpty(slot.PinRequirementId) || isRequirementMet(slot.PinRequirementId);
        }
    }
}
