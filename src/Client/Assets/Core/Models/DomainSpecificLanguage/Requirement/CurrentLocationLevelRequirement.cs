// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CurrentLocationLevelRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CurrentLocationLevelRequirement : Requirement
    {
        private readonly int _level;

        // PORTED_RVA: 0x4757c50
        public CurrentLocationLevelRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _level = descrNode.GetInt("level", 0);
        }

        // PORTED_RVA: 0x4757ce8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<GlobalMapMovement>("global_map").CurrentLevel == _level;
        }
    }
}
