// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsChinaBuildRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class IsChinaBuildRequirement : Requirement
    {
        private readonly bool _isChinaBuild;

        // PORTED_RVA: 0x4767124
        public IsChinaBuildRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4767188
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _isChinaBuild;
        }
    }
}
