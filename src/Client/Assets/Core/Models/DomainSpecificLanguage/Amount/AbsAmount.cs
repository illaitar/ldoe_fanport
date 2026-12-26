// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AbsAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class AbsAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _operand;

        // PORTED_RVA: 0x47c7b6c
        public IAmount Amount => _operand;

        // PORTED_RVA: 0x47c7b74
        public AbsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _operand = BuildTyped<IAmount>(descrNode.GetValue("operand", (object)0));
        }

        // PORTED_RVA: 0x47c7ca4
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return Math.Abs(_operand.Generate(entity, arguments));
        }
    }
}
