// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LocationLootEntityRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LocationLootEntityRequirement : Requirement
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4768b68
        public LocationLootEntityRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x4768c24
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            if (location == null)
            {
                return false;
            }
            foreach (LootObjectModel lootObject in location.LootObjects)
            {
                if (_requirement.Check(lootObject, arguments))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
