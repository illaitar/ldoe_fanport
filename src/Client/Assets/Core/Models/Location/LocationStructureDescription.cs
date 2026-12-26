// PORTED_CLASS: Assets.Core.Models.Location.LocationStructureDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Location.GeneratorController;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class LocationStructureDescription : global::Assets.Core.Models.Description.Description
    {
        public const float DefaultCeilingHeight = 4f;

        // PORTED_RVA: 0x5d09130
        // PORTED_RVA: 0x5d09138
        public GeneratorLocationType Type { get; set; }
        // PORTED_RVA: 0x5d09140
        // PORTED_RVA: 0x5d09148
        public int Seed { get; set; }
        // PORTED_RVA: 0x5d09150
        // PORTED_RVA: 0x5d09158
        public Vector2 LocationSize { get; set; }
        // PORTED_RVA: 0x5d09160
        // PORTED_RVA: 0x5d09168
        public int ChunkSize { get; set; }
        // PORTED_RVA: 0x5d09170
        // PORTED_RVA: 0x5d09178
        public int ChunkResolution { get; set; }
        // PORTED_RVA: 0x5d09180
        // PORTED_RVA: 0x5d09188
        public int ScreeningMargin { get; set; }
        // PORTED_RVA: 0x5d09190
        // PORTED_RVA: 0x5d09198
        public float CeilingHeight { get; set; } = DefaultCeilingHeight;
        // PORTED_RVA: 0x5d091a0
        // PORTED_RVA: 0x5d091ac
        public Vector4 HeightMapWeights { get; set; }
        // PORTED_RVA: 0x5d091b8
        // PORTED_RVA: 0x5d091c0
        public string LocationAssetPackAddressable { get; set; }
        // PORTED_RVA: 0x5d091c8
        // PORTED_RVA: 0x5d091d0
        public AssetPackScope AssetPackScope { get; set; }
        // PORTED_RVA: 0x5d091d8
        // PORTED_RVA: 0x5d091e0
        public IList<EntitySlotDescription> EntitySlots { get; set; }
        // PORTED_RVA: 0x5d091e8
        // PORTED_RVA: 0x5d091f0
        public IList<RoadDescription> Roads { get; set; }
        // PORTED_RVA: 0x5d091f8
        // PORTED_RVA: 0x5d09200
        public IList<SimpleZoneDescription> SimpleZones { get; set; }
        // PORTED_RVA: 0x5d09208
        // PORTED_RVA: 0x5d09210
        public IList<HeightZoneDescription> HeightZones { get; set; }
        // PORTED_RVA: 0x5d09218
        // PORTED_RVA: 0x5d09220
        public IList<BumpersZoneDescription> BumperZones { get; set; }
        // PORTED_RVA: 0x5d09228
        // PORTED_RVA: 0x5d09230
        public IList<PlacementZoneDescription> PlacementZones { get; set; }
        // PORTED_RVA: 0x5d09238
        // PORTED_RVA: 0x5d09240
        public IList<PoiGroupDescription> PoiGroups { get; set; }

        // PORTED_RVA: 0x5d09248
        public LocationStructureDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Type = descrNode.GetEnum<GeneratorLocationType>("type").AssertIsTrue($"Type must be specified for LSD location {id}");
            Seed = descrNode.GetInt("seed", 0);
            LocationSize = descrNode.GetVector2("location_size");
            ChunkSize = descrNode.GetInt("chunk_size", 0);
            ChunkResolution = descrNode.GetInt("chunk_resolution", 0);
            ScreeningMargin = descrNode.GetInt("screening_margin", 0);
            CeilingHeight = descrNode.GetFloat("ceiling_height", DefaultCeilingHeight);
            HeightMapWeights = descrNode.GetVector4("height_map_weights");
            LocationAssetPackAddressable = descrNode.GetString("location_asset_pack_addressable", string.Empty);
            AssetPackScope = descrNode.GetEnum<AssetPackScope>("asset_pack_scope", AssetPackScope.Everywhere).Value;
            EntitySlots = CreateDescriptionList<EntitySlotDescription>(descrNode.GetNodeList("entity_slots"));
            Roads = CreateDescriptionList<RoadDescription>(descrNode.GetNodeList("roads"));
            SimpleZones = CreateDescriptionList<SimpleZoneDescription>(descrNode.GetNodeList("simple_zones"));
            HeightZones = CreateDescriptionList<HeightZoneDescription>(descrNode.GetNodeList("height_zones"));
            BumperZones = CreateDescriptionList<BumpersZoneDescription>(descrNode.GetNodeList("bumper_zones"));
            PlacementZones = CreateDescriptionList<PlacementZoneDescription>(descrNode.GetNodeList("placement_zones"));
            PoiGroups = CreateDescriptionList<PoiGroupDescription>(descrNode.GetNodeList("poi_groups"));
        }

        // PORTED_RVA: 0x5d0979c
        public LocationStructureDescription()
            : base(string.Empty, null)
        {
            EntitySlots = new List<EntitySlotDescription>();
            Roads = new List<RoadDescription>();
            SimpleZones = new List<SimpleZoneDescription>();
            BumperZones = new List<BumpersZoneDescription>();
            PlacementZones = new List<PlacementZoneDescription>();
            HeightZones = new List<HeightZoneDescription>();
            PoiGroups = new List<PoiGroupDescription>();
        }
    }
}
