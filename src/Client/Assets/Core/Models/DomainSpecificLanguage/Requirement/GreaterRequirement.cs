// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.GreaterRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class GreaterRequirement : Requirement
    {
        private readonly IAmount _first;
        private readonly IAmount _second;

        // PORTED_RVA: 0x4761e10
        public IAmount First => _first;

        // PORTED_RVA: 0x4761e18
        public IAmount Second => _second;

        // PORTED_RVA: 0x4761d0c
        public GreaterRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _first = BuildTyped<IAmount>(descrNode.GetNode("first"));
            _second = BuildTyped<IAmount>(descrNode.GetNode("second"));
        }

        // PORTED_RVA: 0x4761e20
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _first.Generate(entity, arguments) > _second.Generate(entity, arguments);
        }
    }
}
