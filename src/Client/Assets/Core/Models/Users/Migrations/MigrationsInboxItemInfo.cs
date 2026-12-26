// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationsInboxItemInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public struct MigrationsInboxItemInfo
    {
        public string Id { get; }
        public long Count { get; }
        public string Slots { get; }
        public string GenerationData { get; }

        // PORTED_RVA: 0x5fe1ff0
        public MigrationsInboxItemInfo(string id, long count, string slots, string generationData)
        {
            Id = id;
            Count = count;
            Slots = slots;
            GenerationData = generationData;
        }

        // PORTED_RVA: 0x5ff1454
        public MigrationsInboxItemInfo(IDictionary<string, object> node)
        {
            Id = node.GetString("id", "");
            Count = node.GetLong("count", 0L);
            Slots = node.GetString("slots", "");
            GenerationData = node.GetString("generation_data", "");
        }
    }
}
