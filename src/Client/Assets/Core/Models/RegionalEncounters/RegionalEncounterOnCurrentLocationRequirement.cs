// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncounterOnCurrentLocationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncounterOnCurrentLocationRequirement : DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _quest;

        // PORTED_RVA: 0x5dfe93c
        public RegionalEncounterOnCurrentLocationRequirement(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", string.Empty);
        }

        // PORTED_RVA: 0x5dfe9f0
        protected override bool OnCheck(IEntity entity, IArguments arguments = default)
        {
            Player player = entity.Context.Player;
            GlobalMapMovement movement = player.GlobalMapMovement;
            if (!movement.IsInsideLocation)
            {
                return false;
            }

            if (!player.RegionalEncountersModelProvider.TryGetAvailableModelByLocation(movement.GlobalMapLocationDescription.Id, RegionalEncountersModelProvider.Filter.ActiveEncounter, out RegionalEncountersModel _, out string questId))
            {
                return false;
            }

            return questId == _quest;
        }
    }
}
