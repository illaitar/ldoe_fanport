// PORTED_CLASS: Assets.Core.Models.Producers.IndependentEventCatalog
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Producers
{
    public static class IndependentEventCatalog
    {
        public readonly struct Definition
        {
            public readonly string Name;
            public readonly string FilterKey;

            // PORTED_RVA: 0x5c81320
            public bool RequiresFilter => !string.IsNullOrEmpty(FilterKey);

            // PORTED_RVA: 0x5c81340
            public bool RequiresLocation => FilterKey == "location_id";

            // PORTED_RVA: 0x5c812f0
            public Definition(string name, string filterKey = null)
            {
                Name = name;
                FilterKey = filterKey;
            }
        }

        public const string GameReady = "game_ready";
        public const string LocationReady = "location_ready";
        public const string LocationLeaving = "location_leaving";
        public const string GlobalRoute = "$global";

        // PORTED_RVA: 0x5c81080
        private static readonly Dictionary<string, Definition> Definitions = new Dictionary<string, Definition>(StringComparer.Ordinal)
        {
            [GameReady] = new Definition("On Game Ready"),
            [LocationReady] = new Definition("On Location Ready", "location_id"),
            [LocationLeaving] = new Definition("On Location Leaving", "location_id"),
        };

        // PORTED_RVA: 0x5c80c2c
        public static IEnumerable<string> EventIds => Definitions.Keys;

        // PORTED_RVA: 0x5c80ca4
        public static bool TryGet(string id, out Definition definition)
        {
            if (string.IsNullOrEmpty(id))
            {
                definition = default;
                return false;
            }

            return Definitions.TryGetValue(id, out definition);
        }

        // PORTED_RVA: 0x5c80d50
        public static void Register(string id, Definition definition)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Event id is required", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(definition.Name))
            {
                throw new ArgumentException("Event name is required", nameof(definition));
            }

            if (Definitions.TryGetValue(id, out Definition existing))
            {
                if (existing.Name == definition.Name && existing.FilterKey == definition.FilterKey)
                {
                    return;
                }

                throw new InvalidOperationException("Event " + id + " is already registered with a different definition");
            }

            Definitions.Add(id, definition);
        }

        // PORTED_RVA: 0x5c80f80
        public static Definition Get(string id)
        {
            if (!string.IsNullOrEmpty(id) && Definitions.TryGetValue(id, out Definition definition))
            {
                return definition;
            }

            throw new ArgumentException("Unknown independent event: " + id);
        }
    }
}
