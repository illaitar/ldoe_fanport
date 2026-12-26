// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IosVersionRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class IosVersionRequirement : Requirement
    {
        private readonly float _version;

        // PORTED_RVA: 0x4766db4
        public IosVersionRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _version = descrNode.GetFloat("version");
        }

        // PORTED_RVA: 0x4766e48
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return false;
        }
    }
}
