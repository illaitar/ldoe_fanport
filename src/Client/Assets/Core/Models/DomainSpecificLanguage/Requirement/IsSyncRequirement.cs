// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsSyncRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class IsSyncRequirement : Requirement
    {
        // PORTED_RVA: 0x4767488
        public IsSyncRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47674ec
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((Player)entity).Character.States["is_sync"].Activated;
        }
    }
}
