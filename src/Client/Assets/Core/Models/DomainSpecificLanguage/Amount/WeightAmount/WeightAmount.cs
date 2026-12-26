// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.WeightAmount.WeightAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.WeightAmount
{
    public class WeightAmount : global::Assets.Core.Models.DomainSpecificLanguage.Amount.Amount, IWeightAmount
    {
        // PORTED_RVA: 0x47ecefc
        public IAmount Amount { get; }

        // PORTED_RVA: 0x47ecf04
        public float Weight { get; }

        // PORTED_RVA: 0x47e3cc8
        public WeightAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", (object)0));
            Weight = descrNode.GetFloat("weight");
        }

        // PORTED_RVA: 0x47ecf0c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return Amount.Generate(entity, arguments);
        }
    }
}
