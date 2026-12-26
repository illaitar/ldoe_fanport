// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersModelDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Client.Models.Users.EventModel;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncountersModelDescription : EventModelDescription
    {
        public override float UpdateRate
        {
            // PORTED_RVA: 0x5e02e5c
            get => 2f;
        }

        // PORTED_RVA: 0x5e02e64
        public string RegionId { get; }

        // PORTED_RVA: 0x5e02e6c
        public RegionalEncountersModelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RegionId = descrNode.GetString("region_id", string.Empty);
        }

        // PORTED_RVA: 0x5e02f0c
        public override IEventModel CreateModel(EventModelContext context, IDictionary<string, object> initNode)
        {
            return new RegionalEncountersModel(context, initNode, this);
        }
    }
}
