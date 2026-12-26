// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AroundDownAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class AroundDownAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47c826c
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47c8274
        public AroundDownAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x47c830c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return Mathf.Floor((float)_amount.Generate(entity, arguments));
        }
    }
}
