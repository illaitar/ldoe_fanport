// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ConditionAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ConditionAmount : Amount
    {
        private static readonly object DefaultValue = 0;

        // PORTED_RVA: 0x47cc8e0
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x47cc8e8
        public IAmount TrueAmount { get; }

        // PORTED_RVA: 0x47cc8f0
        public IAmount FalseAmount { get; }

        // PORTED_RVA: 0x47cc8f8
        public ConditionAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            TrueAmount = BuildTyped<IAmount>(descrNode.GetValue("true_amount", DefaultValue));
            FalseAmount = BuildTyped<IAmount>(descrNode.GetValue("false_amount", DefaultValue));
        }

        // PORTED_RVA: 0x47ccb34
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            if (Requirement.Check(entity, arguments))
            {
                return TrueAmount.Generate(entity, arguments);
            }
            return FalseAmount.Generate(entity, arguments);
        }
    }
}
