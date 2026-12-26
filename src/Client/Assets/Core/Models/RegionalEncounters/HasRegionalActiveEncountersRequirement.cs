// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.HasRegionalActiveEncountersRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class HasRegionalActiveEncountersRequirement : DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x5dfced8
        public string Model { get; }

        // PORTED_RVA: 0x5dfcee0
        public HasRegionalActiveEncountersRequirement(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
        }

        // PORTED_RVA: 0x5dfcf94
        protected override bool OnCheck(IEntity entity, IArguments arguments = default)
        {
            RegionalEncountersModel model = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(Model);
            return model.Available && model.ActiveEncounters.Any();
        }
    }
}
