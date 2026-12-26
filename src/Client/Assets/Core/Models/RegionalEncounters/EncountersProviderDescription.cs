// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.EncountersProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public abstract class EncountersProviderDescription : TypedDescription
    {
        // PORTED_RVA: 0x5e00090
        public bool AllowOnlyEventLocations { get; }

        // PORTED_RVA: 0x5e00098
        public bool AllowLocationResetOnEventResumed { get; }

        // PORTED_RVA: 0x5e000a0
        public Descriptions<RegionalLocationDescription> LocationsPool { get; }

        // PORTED_RVA: 0x5e000a8
        // PORTED_RVA: 0x5e00268
        protected EncountersProviderDescription(IDictionary<string, object> descrNode, RegionDescription region)
            : base(string.Empty, descrNode)
        {
            AllowOnlyEventLocations = descrNode.GetBool("allow_only_event_locations", false);
            AllowLocationResetOnEventResumed = descrNode.GetBool("allow_location_reset_on_event_resumed", true);
            LocationsPool = CreateDescriptions(descrNode.GetNode("locations_pool"), (key, node) => new RegionalLocationDescription(key, node, region.Id));
        }

        public abstract IEncountersProvider CreateProvider(EntityContext context);
    }
}
