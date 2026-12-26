// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SignAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SignAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private IAmount _operand;

        public IAmount Amount
        {
            // PORTED_RVA: 0x47e6bd4
            get => _operand;
        }

        // PORTED_RVA: 0x47e6bdc
        public SignAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _operand = BuildTyped<IAmount>(descrNode.GetValue("operand", (object)0));
        }

        // PORTED_RVA: 0x47e6d10
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return Math.Sign(_operand.Generate(entity, arguments));
        }
    }
}
