// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ExponentiationAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ExponentiationAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47d15a8
            get => GetAmounts();
        }

        public IAmount Base
        {
            // PORTED_RVA: 0x47d162c
            get;
        }

        public IAmount Number
        {
            // PORTED_RVA: 0x47d1634
            get;
        }

        // PORTED_RVA: 0x47d163c
        public ExponentiationAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Base = BuildTyped<IAmount>(descrNode.GetValue("base", (object)1));
            Number = BuildTyped<IAmount>(descrNode.GetValue("number", (object)1));
        }

        // PORTED_RVA: 0x47d181c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return Mathf.Pow((float)Base.Generate(entity, arguments), (float)Number.Generate(entity, arguments));
        }

        // PORTED_RVA: 0x47d15ac
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Base;
            yield return Number;
        }
    }
}
