// PORTED_CLASS: Assets.Core.Models.Location.MajorMinorPointOfInterestDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class MajorMinorPointOfInterestDescription : global::Assets.Core.Models.Description.Description
    {
        public enum Size
        {
            Major = 0,
            Minor = 1,
        }

        public enum Loot
        {
            Food = 0,
            Medicament = 1,
            Spares = 2,
        }

        public enum FoundationSource
        {
            Decor = 0,
            LocationObject = 1,
        }

        public readonly struct Circle
        {
            public readonly Vector3 Origin;
            public readonly float Radius;

            // PORTED_RVA: 0x5d12ff0
            public Circle(IDictionary<string, object> descrNode)
            {
                Origin = descrNode.GetVector3("origin", Vector3.zero);
                Radius = descrNode.GetFloat("radius", 1f);
            }
        }

        // PORTED_RVA: 0x5d127d4
        public Size SizeType { get; }
        // PORTED_RVA: 0x5d127dc
        public Loot LootType { get; }
        // PORTED_RVA: 0x5d127e4
        public bool Checkpoint { get; }
        // PORTED_RVA: 0x5d127ec
        public bool ExcludePlacementByBoundingCircle { get; }
        // PORTED_RVA: 0x5d127f4
        public List<float> DesiredRotations { get; }
        // PORTED_RVA: 0x5d127fc
        public float RotationTolerance { get; }
        // PORTED_RVA: 0x5d12804
        public Circle BoundingCircle { get; }
        // PORTED_RVA: 0x5d12810
        public IReward EnterReward { get; }
        // PORTED_RVA: 0x5d12818
        public IReward ExitReward { get; }
        // PORTED_RVA: 0x5d12820
        public string PointerAddressable { get; }
        // PORTED_RVA: 0x5d12828
        public List<LocationSpawnScenarioRule> LocationScenarioSpawnRules { get; }
        // PORTED_RVA: 0x5d12830
        public string TitleTerm { get; }
        // PORTED_RVA: 0x5d12838
        public string EntranceTerm { get; }
        // PORTED_RVA: 0x5d12840
        public string CompleteTerm { get; }
        // PORTED_RVA: 0x5d12848
        public string SurfaceMaskAddressable { get; }
        // PORTED_RVA: 0x5d12850
        public Vector2 SurfaceMaskSize { get; }
        // PORTED_RVA: 0x5d12858
        public Vector2 SurfaceMaskShift { get; }
        // PORTED_RVA: 0x5d12860
        public FoundationSource FoundationSourceType { get; }
        // PORTED_RVA: 0x5d12868
        public Dictionary<string, List<Vector3>> SpawnPoints { get; }
        // PORTED_RVA: 0x5d12870
        public IList<HeightZoneDescription> HeightZones { get; }

        // PORTED_RVA: 0x5d12878
        // PORTED_RVA: 0x5d130fc
        public MajorMinorPointOfInterestDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SizeType = descrNode.GetEnum<Size>("size_type").AssertIsTrue("[POI] Size type is not specified for point of interest '{0}'", id);
            LootType = descrNode.GetEnum<Loot>("loot_type").AssertIsTrue("[POI] Loot type is not specified for point of interest '{0}'", id);
            Checkpoint = descrNode.GetBool("checkpoint", true);
            ExcludePlacementByBoundingCircle = descrNode.GetBool("exclude_placement_by_bounding_circle", true);
            DesiredRotations = descrNode.GetFloatList("desired_rotations");
            RotationTolerance = descrNode.GetFloat("rotation_tolerance", 15f);
            BoundingCircle = new Circle(descrNode.GetNode("bounding_circle"));
            EnterReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("enter_reward"));
            ExitReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("exit_reward"));
            PointerAddressable = descrNode.GetString("pointer_addressable", "prefab_point_of_interest");
            LocationScenarioSpawnRules = descrNode.GetNodeList("location_scenario_spawn_rules").Select(rawItem => new LocationSpawnScenarioRule(rawItem)).ToList();
            TitleTerm = descrNode.GetString("title_term", "poi_title_term");
            EntranceTerm = descrNode.GetString("entrance_term", "poi_entrance_term");
            CompleteTerm = descrNode.GetString("complete_term", "poi_complete_term");
            SurfaceMaskAddressable = descrNode.GetString("surface_mask_addressable", string.Empty);
            SurfaceMaskSize = descrNode.GetVector2("surface_mask_size");
            SurfaceMaskShift = descrNode.GetVector2("surface_mask_shift");
            FoundationSourceType = descrNode.GetEnum<FoundationSource>("foundation_source_type", FoundationSource.Decor).AssertIsTrue("[POI] Foundation source type is not specified for point of interest '{0}'", id);
            SpawnPoints = descrNode.GetDictionaryListVector3("spawn_points");
            HeightZones = CreateDescriptionList<HeightZoneDescription>(descrNode.GetNodeList("height_zones"));
        }
    }
}
