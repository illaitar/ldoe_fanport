// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncounterDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Client.Models.Randoms;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncounterDescription : Description.Description, IWeighted
    {
        // PORTED_RVA: 0x5e029d8
        public IAmount Weight { get; }

        // PORTED_RVA: 0x5e029e0
        public IRequirement AvailabilityRequirement { get; }

        // PORTED_RVA: 0x5e029e8
        public bool CanBeRestarted { get; }

        // PORTED_RVA: 0x5e029f0
        public int LevelFrom { get; }

        // PORTED_RVA: 0x5e029f8
        public int LevelTo { get; }

        // PORTED_RVA: 0x5e02a00
        public string ViewKey { get; }

        // PORTED_RVA: 0x5e02a08
        public string LocationId { get; }

        // PORTED_RVA: 0x5e02a10
        public RegionalEncounterDescription(string id, IDictionary<string, object> descrNode, string locationId)
            : base(id, descrNode)
        {
            Weight = BuildTypedDescription<IAmount>(descrNode.GetValue("weight", 1f));
            AvailabilityRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("availability_requirement"));
            CanBeRestarted = descrNode.GetBool("can_be_restarted", false);
            LevelFrom = descrNode.GetInt("level_from", 0);
            LevelTo = descrNode.GetInt("level_to", 0);
            ViewKey = descrNode.GetString("view_key", string.Empty);
            LocationId = locationId;
        }
    }
}
