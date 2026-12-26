// PORTED_CLASS: Assets.Core.Models.Loot.DropEntryDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Loot
{
    public sealed class DropEntryDescription
    {
        public const int UnlimitedCount = 0;
        private const float _fullDurability = 1f;

        // PORTED_RVA: 0x5cd2428
        public string Id { get; }

        // PORTED_RVA: 0x5cd2430
        public float Weight { get; }

        // PORTED_RVA: 0x5cd2438
        public int MinCount { get; }

        // PORTED_RVA: 0x5cd2440
        public int MaxCount { get; }

        // PORTED_RVA: 0x5cd2448
        public int Amount { get; }

        // PORTED_RVA: 0x5cd2450
        public float DurabilityMin { get; }

        // PORTED_RVA: 0x5cd2458
        public float DurabilityMax { get; }

        // PORTED_RVA: 0x5cd2460
        public bool IsUnlimited => MaxCount == 0;

        // PORTED_RVA: 0x5cd2470
        public bool HasDurability { get; }

        // PORTED_RVA: 0x5cd2478
        public DropEntryDescription(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Weight = descrNode.GetFloat("weight", 1f);
            MinCount = descrNode.GetInt("min_count", 0);
            MaxCount = descrNode.GetInt("max_count", 0);
            Amount = descrNode.GetInt("amount", 1);

            if (descrNode.TryGetValue("durability", out object rawDurability) && rawDurability != null)
            {
                HasDurability = true;
                if (rawDurability is IList<object>)
                {
                    List<float> list = descrNode.GetFloatList("durability");
                    if (list.Count > 0)
                    {
                        DurabilityMin = list[0];
                        DurabilityMax = list.Count > 1 ? list[1] : DurabilityMin;
                        return;
                    }
                }
                else
                {
                    float durability = descrNode.GetFloat("durability", 1f);
                    DurabilityMin = durability;
                    DurabilityMax = durability;
                    return;
                }
            }

            DurabilityMin = 1f;
            DurabilityMax = 1f;
        }

        // PORTED_RVA: 0x5cd2704
        public static Dictionary<string, DropEntryDescription> CreateEntries(IDictionary<string, object> rawEntries)
        {
            Dictionary<string, DropEntryDescription> result = new Dictionary<string, DropEntryDescription>(rawEntries.Count);
            foreach (string key in rawEntries.Keys)
            {
                result.Add(key, new DropEntryDescription(key, rawEntries.GetNode(key)));
            }

            return result;
        }
    }
}
