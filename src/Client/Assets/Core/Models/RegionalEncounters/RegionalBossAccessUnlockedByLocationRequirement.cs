// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalBossAccessUnlockedByLocationRequirement
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalBossAccessUnlockedByLocationRequirement : DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _location;

        // PORTED_RVA: 0x5dfd170
        public RegionalBossAccessUnlockedByLocationRequirement(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _location = descrNode.GetString("location", string.Empty);
        }

        // PORTED_RVA: 0x5dfd224
        protected override bool OnCheck(IEntity entity, IArguments arguments = default)
        {
            if (!entity.Context.Player.RegionalEncountersModelProvider.TryGetAvailableModelByLocation(_location, RegionalEncountersModelProvider.Filter.ActiveBoss, out RegionalEncountersModel resultModel, out string _))
            {
                return false;
            }

            return resultModel.IsBossAccessUnlocked;
        }
    }
}
