// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.LevelEqualRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class LevelEqualRequirement : LevelRequirement
    {
        // PORTED_RVA: 0x4768254
        public LevelEqualRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4768334
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return GetExperienceResource(entity).CurrentLevelIndex + 1 == Level;
        }
    }
}
