// PORTED_CLASS: Assets.Core.Models.Location.LocationStructureSettingsDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationStructureSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d09a24
        // PORTED_RVA: 0x5d09a2c
        public Descriptions<RoadSettingsDescription> RoadSettings { get; set; }
        // PORTED_RVA: 0x5d09a34
        // PORTED_RVA: 0x5d09a3c
        public Descriptions<ZoneSettingsDescription> ZoneSettings { get; set; }
        // PORTED_RVA: 0x5d09a44
        // PORTED_RVA: 0x5d09a4c
        public Descriptions<CrossroadDescription> Crossroads { get; set; }
        // PORTED_RVA: 0x5d09a54
        // PORTED_RVA: 0x5d09a5c
        public Descriptions<TemporaryObjectDescription> TemporaryObjects { get; set; }
        // PORTED_RVA: 0x5d09a64
        // PORTED_RVA: 0x5d09a6c
        public Descriptions<HeightLevelDescription> HeightLevels { get; set; }

        // PORTED_RVA: 0x5d09a74
        // PORTED_RVA: 0x5d0a194
        // PORTED_RVA: 0x5d0a660
        // PORTED_RVA: 0x5d0a7a4
        // PORTED_RVA: 0x5d0a80c
        // PORTED_RVA: 0x5d0a874
        public LocationStructureSettingsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            RoadSettings = CreateDescriptions(descrNode.GetNode("road_settings"), (key, node) => new RoadSettingsDescription(key, node));
            ZoneSettings = CreateDescriptions(descrNode.GetNode("zone_settings"), (key, node) => new ZoneSettingsDescription(key, node));
            Crossroads = CreateDescriptions(descrNode.GetNode("crossroads"), (key, node) => new CrossroadDescription(key, node));
            HeightLevels = CreateDescriptions(descrNode.GetNode("height_levels"), (key, node) => new HeightLevelDescription(key, node));
            TemporaryObjects = CreateDescriptions(descrNode.GetNode("temporary_objects"), (key, node) => new TemporaryObjectDescription(key, node));
            Validate();
        }

        // PORTED_RVA: 0x5d0a104
        public LocationStructureSettingsDescription()
            : base(string.Empty, null)
        {
        }

        // PORTED_RVA: 0x5d09fc4
        private void Validate()
        {
            foreach (HeightLevelDescription heightLevel in HeightLevels.Values)
            {
                if (heightLevel == null)
                {
                    throw new NullReferenceException();
                }
            }
        }
    }
}
