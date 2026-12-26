// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BoolFlagRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BoolFlagRequirement : Requirement
    {
        // PORTED_RVA: 0x4751ac8
        public string Flag { get; }

        // PORTED_RVA: 0x4751ad0
        public BoolFlagRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Flag = descrNode.GetString("flag", "");
        }

        // PORTED_RVA: 0x4751b84
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<BoolFlags.BoolFlags>("bool_flags")[Flag].IsActive;
        }
    }
}
