// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ConditionRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ConditionRequirement : Requirement
    {
        // PORTED_RVA: 0x475696c
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4756974
        public IRequirement TrueRequirement { get; }

        // PORTED_RVA: 0x475697c
        public IRequirement FalseRequirement { get; }

        // PORTED_RVA: 0x4756984
        public ConditionRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            TrueRequirement = BuildTyped<IRequirement>(descrNode.GetNode("true_requirement"));
            FalseRequirement = BuildTyped<IRequirement>(descrNode.GetNode("false_requirement"));
        }

        // PORTED_RVA: 0x4756ad4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (Requirement.Check(entity, arguments))
            {
                return TrueRequirement.Check(entity, arguments);
            }
            return FalseRequirement.Check(entity, arguments);
        }
    }
}
