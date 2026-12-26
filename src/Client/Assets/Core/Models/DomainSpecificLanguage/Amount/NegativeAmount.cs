// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.NegativeAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class NegativeAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        public IAmount Amount
        {
            // PORTED_RVA: 0x47dbfb0
            get;
        }

        // PORTED_RVA: 0x47dbfb8
        public NegativeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x47dc054
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return -Amount.Generate(entity, arguments);
        }
    }
}
