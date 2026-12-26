// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterEntityRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterEntityRequirement : Requirement, IWrappedRequirement, IRequirement, ITyped
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x47541e8
        public CharacterEntityRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
        }

        // PORTED_RVA: 0x47542a8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(GetEntity(entity, arguments), arguments);
        }

        // PORTED_RVA: 0x475441c
        public IRequirement GetWrappedRequirement(IArguments arguments = null)
        {
            return _requirement;
        }

        // PORTED_RVA: 0x4754360
        public IEntity GetEntity(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetEntity("character");
        }
    }
}
