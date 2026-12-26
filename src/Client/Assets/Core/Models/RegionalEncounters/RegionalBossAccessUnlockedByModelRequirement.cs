// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalBossAccessUnlockedByModelRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalBossAccessUnlockedByModelRequirement : DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x5dfe0a0
        public string Model { get; }

        // PORTED_RVA: 0x5dfe0a8
        public RegionalBossAccessUnlockedByModelRequirement(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Model = descrNode.GetString("model", string.Empty);
        }

        // PORTED_RVA: 0x5dfe15c
        protected override bool OnCheck(IEntity entity, IArguments arguments = default)
        {
            RegionalEncountersModel model = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(Model);
            return model.Available && model.IsBossAccessUnlocked;
        }
    }
}
