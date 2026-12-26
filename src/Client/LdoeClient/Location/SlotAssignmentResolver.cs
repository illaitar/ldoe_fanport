// PORTED_CLASS: LdoeClient.Location.SlotAssignmentResolver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Location;
using UnityEngine.Pool;

namespace LdoeClient.Location
{
    public static class SlotAssignmentResolver
    {
        private enum Category
        {
            PinUnconditional = 0,
            PinConditionalHigh = 1,
            RequiredUnrelated = 2,
            PinConditionalLow = 3,
            OptionalUnrelated = 4,
        }

        private readonly struct CategorizedEntry
        {
            public readonly ISlotSamplingEntry Entry;
            public readonly Category Category;

            // PORTED_RVA: 0x511001c
            public CategorizedEntry(ISlotSamplingEntry entry, Category category)
            {
                Entry = entry;
                Category = category;
            }
        }

        private static readonly Comparison<CategorizedEntry> ByCategoryPriority;

        // PORTED_RVA: 0x510ff4c
        static SlotAssignmentResolver()
        {
            ByCategoryPriority = (a, b) => a.Category - b.Category;
        }

        // PORTED_RVA: 0x685259c
        public static PooledObject<List<SlotAssignment>> Resolve<TEntry>(Func<string, bool> isRequirementMet, IList<TEntry> entries, int slotsCount, Random random, out List<SlotAssignment> assignments) where TEntry : ISlotSamplingEntry
        {
            using (CollectionPool<HashSet<int>, int>.Get(out HashSet<int> reservedForOptionalPin))
            using (Categorize(isRequirementMet, entries, slotsCount, reservedForOptionalPin, out List<CategorizedEntry> categorizedEntries))
            {
                SortByCategoryPriority(categorizedEntries);
                return BuildAssignments(categorizedEntries, slotsCount, reservedForOptionalPin, random, out assignments);
            }
        }

        // PORTED_RVA: 0x510eb7c
        private static void SortByCategoryPriority(List<CategorizedEntry> categorizedEntries)
        {
            categorizedEntries.Sort(ByCategoryPriority);
        }

        // PORTED_RVA: 0x685101c
        private static PooledObject<List<CategorizedEntry>> Categorize<TEntry>(Func<string, bool> isRequirementMet, IList<TEntry> entries, int slotsCount, HashSet<int> reservedForOptionalPin, out List<CategorizedEntry> categorizedEntries) where TEntry : ISlotSamplingEntry
        {
            PooledObject<List<CategorizedEntry>> pooled = CollectionPool<List<CategorizedEntry>, CategorizedEntry>.Get(out categorizedEntries);
            foreach (TEntry entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.AvailableRequirementId) && !isRequirementMet(entry.AvailableRequirementId))
                {
                    continue;
                }
                if (entry.RelatedSlotIndex >= 0 && entry.RelatedSlotIndex < slotsCount)
                {
                    if (string.IsNullOrEmpty(entry.RelatedSlotRequirementId))
                    {
                        categorizedEntries.Add(new CategorizedEntry(entry, Category.PinUnconditional));
                    }
                    else if (isRequirementMet(entry.RelatedSlotRequirementId))
                    {
                        if (entry.FallbackSamplingMin > 0)
                        {
                            categorizedEntries.Add(new CategorizedEntry(entry, Category.PinConditionalHigh));
                        }
                        else
                        {
                            categorizedEntries.Add(new CategorizedEntry(entry, Category.PinConditionalLow));
                            reservedForOptionalPin.Add(entry.RelatedSlotIndex);
                        }
                    }
                    else
                    {
                        categorizedEntries.Add(new CategorizedEntry(entry, entry.FallbackSamplingMin > 0 ? Category.RequiredUnrelated : Category.OptionalUnrelated));
                    }
                }
                else
                {
                    categorizedEntries.Add(new CategorizedEntry(entry, entry.SamplingMin > 0 ? Category.RequiredUnrelated : Category.OptionalUnrelated));
                }
            }
            return pooled;
        }

        // PORTED_RVA: 0x510ebfc
        private static PooledObject<List<SlotAssignment>> BuildAssignments(List<CategorizedEntry> categorizedEntries, int slotsCount, HashSet<int> reservedForOptionalPin, Random random, out List<SlotAssignment> assignments)
        {
            PooledObject<List<SlotAssignment>> pooled = CollectionPool<List<SlotAssignment>, SlotAssignment>.Get(out assignments);
            using (CollectionPool<List<int>, int>.Get(out List<int> availableSlots))
            {
                availableSlots.Capacity = slotsCount;
                for (int i = 0; i < slotsCount; i++)
                {
                    availableSlots.Add(i);
                }
                using (CollectionPool<List<(string, double)>, (string, double)>.Get(out List<(string, double)> optionalPool))
                {
                    foreach (CategorizedEntry item in categorizedEntries)
                    {
                        switch (item.Category)
                        {
                            case Category.PinUnconditional:
                            case Category.PinConditionalHigh:
                                if (availableSlots.Remove(item.Entry.RelatedSlotIndex))
                                {
                                    assignments.Add(new SlotAssignment(item.Entry.RelatedSlotIndex, item.Entry.Id, true));
                                }
                                break;
                            case Category.RequiredUnrelated:
                            {
                                int slot = ExtractPreferredSlotIndex(availableSlots, reservedForOptionalPin, random);
                                if (slot >= 0)
                                {
                                    assignments.Add(new SlotAssignment(slot, item.Entry.Id, true));
                                }
                                break;
                            }
                            case Category.PinConditionalLow:
                                if (availableSlots.Remove(item.Entry.RelatedSlotIndex))
                                {
                                    assignments.Add(new SlotAssignment(item.Entry.RelatedSlotIndex, item.Entry.Id, false));
                                }
                                else
                                {
                                    optionalPool.Add((item.Entry.Id, item.Entry.Weight));
                                }
                                break;
                            case Category.OptionalUnrelated:
                                optionalPool.Add((item.Entry.Id, item.Entry.Weight));
                                break;
                            default:
                                throw new ArgumentOutOfRangeException();
                        }
                    }
                    while (availableSlots.Count > 0)
                    {
                        int slot = ExtractRandomSlot(availableSlots, random);
                        if (!random.TryExtractRandomElement(optionalPool, out string entryId))
                        {
                            break;
                        }
                        assignments.Add(new SlotAssignment(slot, entryId, false));
                    }
                }
            }
            return pooled;
        }

        // PORTED_RVA: 0x510fa7c
        private static int ExtractPreferredSlotIndex(List<int> pool, HashSet<int> reserved, Random random)
        {
            if (pool.Count == 0)
            {
                return -1;
            }
            using (CollectionPool<List<int>, int>.Get(out List<int> unreserved))
            {
                unreserved.Capacity = pool.Count;
                foreach (int slot in pool)
                {
                    if (!reserved.Contains(slot))
                    {
                        unreserved.Add(slot);
                    }
                }
                List<int> source = unreserved.Count > 0 ? unreserved : pool;
                int chosen = source[random.Next(source.Count)];
                pool.Remove(chosen);
                return chosen;
            }
        }

        // PORTED_RVA: 0x510fe4c
        private static int ExtractRandomSlot(List<int> pool, Random random)
        {
            int idx = random.Next(pool.Count);
            int slot = pool[idx];
            pool[idx] = pool[pool.Count - 1];
            pool.RemoveAt(pool.Count - 1);
            return slot;
        }
    }
}
