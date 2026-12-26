// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocationPartyAllDeadRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class LocationPartyAllDeadRequirement : Requirement
    {
        // PORTED_RVA: 0x4769630
        public string Party { get; }

        // PORTED_RVA: 0x4769638
        public LocationPartyAllDeadRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Party = descrNode.GetString("party", "");
        }

        // PORTED_RVA: 0x47696e8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is not LocationModel location)
            {
                location = entity?.Context.Location;
                if (location == null)
                {
                    return false;
                }
            }
            foreach (CharacterModel member in location.GetParty(Party))
            {
                if (!member.IsDead)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
