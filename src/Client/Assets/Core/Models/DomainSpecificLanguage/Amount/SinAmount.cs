// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SinAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SinAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _operand;

        public IAmount Amount
        {
            // PORTED_RVA: 0x47e6f60
            get => _operand;
        }

        // PORTED_RVA: 0x47e6f68
        public SinAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _operand = BuildTyped<IAmount>(descrNode.GetValue("operand", (object)0));
        }

        // PORTED_RVA: 0x47e709c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return Math.Sin(_operand.Generate(entity, arguments));
        }
    }
}
