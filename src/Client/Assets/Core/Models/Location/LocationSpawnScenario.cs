// PORTED_CLASS: Assets.Core.Models.Location.LocationSpawnScenario
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.Transport;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class LocationSpawnScenario : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cfdbc0
        public bool IsOverride { get; }
        // PORTED_RVA: 0x5cfdbc8
        public string[] Overrides { get; }
        // PORTED_RVA: 0x5cfdbd0
        public bool HasResourceObjects { get; }
        // PORTED_RVA: 0x5cfdbd8
        public bool HasLocationObjects { get; }
        // PORTED_RVA: 0x5cfdbe0
        public bool HasLootObjects { get; }
        // PORTED_RVA: 0x5cfdbe8
        public bool HasDragBoxes { get; }
        // PORTED_RVA: 0x5cfdbf0
        public bool HasDecorObjects { get; }
        // PORTED_RVA: 0x5cfdbf8
        public bool HasAvatarsObjects { get; }
        // PORTED_RVA: 0x5cfdc00
        public bool HasSpawnZones { get; }
        // PORTED_RVA: 0x5cfdc08
        public bool HasTransports { get; }
        // PORTED_RVA: 0x5cfdc10
        public bool HasEvents { get; }
        // PORTED_RVA: 0x5cfdc18
        public bool HasEntranceSlots { get; }
        // PORTED_RVA: 0x5cfdc20
        public bool HasEntranceHeights { get; }
        // PORTED_RVA: 0x5cfdc28
        public Dictionary<string, SimpleObjectGenerateDescription> ResourceObjects { get; }
        // PORTED_RVA: 0x5cfdc30
        public Dictionary<string, LocationObjectGenerateDescription> LocationObjects { get; }
        // PORTED_RVA: 0x5cfdc38
        public Dictionary<string, LootObjectGenerateDescription> LootObjects { get; }
        // PORTED_RVA: 0x5cfdc40
        public Dictionary<string, SimpleObjectGenerateDescription> DragBoxObjects { get; }
        // PORTED_RVA: 0x5cfdc48
        public Dictionary<string, SimpleObjectGenerateDescription> DecorObjects { get; }
        // PORTED_RVA: 0x5cfdc50
        public List<LocationCharacterDescription> Avatars { get; }
        // PORTED_RVA: 0x5cfdc58
        public Dictionary<string, SpawnZoneDescription> SpawnZones { get; }
        // PORTED_RVA: 0x5cfdc60
        public Dictionary<string, LocationTransportDescription> Transports { get; }
        // PORTED_RVA: 0x5cfdc68
        public Dictionary<string, ILocationEventDescription> Events { get; }
        // PORTED_RVA: 0x5cfdc70
        public Dictionary<string, Vector3> EntranceSlots { get; }
        // PORTED_RVA: 0x5cfdc78
        public Dictionary<string, IAmount> EntranceHeights { get; }
        // PORTED_RVA: 0x5cfdc80
        public IReward SpawnReward { get; }

        // PORTED_RVA: 0x5cfdc88
        public LocationSpawnScenario(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IsOverride = descrNode.GetBool("is_override", false);
            Overrides = descrNode.GetStringList("overrides").ToArray();
            HasResourceObjects = Overrides.Contains("resource_objects");
            HasLocationObjects = Overrides.Contains("location_objects");
            HasLootObjects = Overrides.Contains("loot_objects");
            HasDragBoxes = Overrides.Contains("drag_box_objects");
            HasDecorObjects = Overrides.Contains("decor_objects");
            HasAvatarsObjects = Overrides.Contains("avatars");
            HasSpawnZones = Overrides.Contains("spawn_zones");
            HasTransports = Overrides.Contains("transports");
            HasEvents = Overrides.Contains("events");
            HasEntranceSlots = Overrides.Contains("entrance_slots");
            HasEntranceHeights = Overrides.Contains("entrance_heights");
            ResourceObjects = BuildSimpleObjects(descrNode.TryGetNode("resource_objects"));
            LocationObjects = BuildLocationObjects(descrNode.TryGetNode("location_objects"));
            LootObjects = BuildLootObjects(descrNode.TryGetNode("loot_objects"));
            DragBoxObjects = BuildSimpleObjects(descrNode.TryGetNode("drag_box_objects"));
            DecorObjects = BuildSimpleObjects(descrNode.TryGetNode("decor_objects"));
            Avatars = LocationCharacterDescriptions.BuildAll(descrNode.TryGetNode("avatars"));
            SpawnZones = BuildSpawnZones(descrNode.TryGetNode("spawn_zones"));
            Transports = BuildDictionaryDescription<LocationTransportDescription>(descrNode.TryGetNode("transports"));
            Events = BuildTypedDictionaryDescription<ILocationEventDescription>(descrNode.TryGetNode("events"));
            EntranceSlots = descrNode.GetDictionaryStringVector3("entrance_slots");
            EntranceHeights = BuildEntranceHeights(descrNode.TryGetNode("entrance_heights"));
            SpawnReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("spawn_reward"));
        }

        // PORTED_RVA: 0x5cfec10
        private static Dictionary<string, SpawnZoneDescription> BuildSpawnZones(IDictionary<string, object> rawData)
        {
            Dictionary<string, SpawnZoneDescription> result = new Dictionary<string, SpawnZoneDescription>(rawData.Count);
            foreach (KeyValuePair<string, object> kvp in rawData)
            {
                result.Add(kvp.Key, new SpawnZoneDescription(rawData.GetNode(kvp.Key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5cfe52c
        private static Dictionary<string, LocationObjectGenerateDescription> BuildLocationObjects(IDictionary<string, object> rawData)
        {
            Dictionary<string, LocationObjectGenerateDescription> result = new Dictionary<string, LocationObjectGenerateDescription>();
            foreach (KeyValuePair<string, object> kvp in rawData)
            {
                result.Add(kvp.Key, new LocationObjectGenerateDescription(kvp.Key, rawData.GetNode(kvp.Key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5cfe1b8
        private static Dictionary<string, SimpleObjectGenerateDescription> BuildSimpleObjects(IDictionary<string, object> rawData)
        {
            Dictionary<string, SimpleObjectGenerateDescription> result = new Dictionary<string, SimpleObjectGenerateDescription>();
            foreach (KeyValuePair<string, object> kvp in rawData)
            {
                result.Add(kvp.Key, new SimpleObjectGenerateDescription(kvp.Key, rawData.GetNode(kvp.Key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5cfe89c
        private static Dictionary<string, LootObjectGenerateDescription> BuildLootObjects(IDictionary<string, object> rawData)
        {
            Dictionary<string, LootObjectGenerateDescription> result = new Dictionary<string, LootObjectGenerateDescription>();
            foreach (KeyValuePair<string, object> kvp in rawData)
            {
                result.Add(kvp.Key, new LootObjectGenerateDescription(kvp.Key, rawData.GetNode(kvp.Key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5cfeff8
        private static Dictionary<string, IAmount> BuildEntranceHeights(IDictionary<string, object> rawData)
        {
            Dictionary<string, IAmount> result = new Dictionary<string, IAmount>();
            foreach (string key in rawData.Keys)
            {
                result[key] = FactoryManager.Factory.Build<IAmount>(rawData.GetValue<object>(key, 0));
            }
            return result;
        }
    }
}
