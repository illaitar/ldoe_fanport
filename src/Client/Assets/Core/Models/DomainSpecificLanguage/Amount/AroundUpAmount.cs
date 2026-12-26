// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AroundUpAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class AroundUpAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47c83d4
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47c83dc
        public AroundUpAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x47c8474
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return Mathf.Ceil((float)_amount.Generate(entity, arguments));
        }
    }
}
