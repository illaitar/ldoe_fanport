// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.LogarithmAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class LogarithmAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47d8f14
            get => GetAmounts();
        }

        public IAmount Number
        {
            // PORTED_RVA: 0x47d8f98
            get;
        }

        public IAmount Base
        {
            // PORTED_RVA: 0x47d8fa0
            get;
        }

        // PORTED_RVA: 0x47d8fa8
        public LogarithmAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Number = BuildTyped<IAmount>(descrNode.GetValue("number", (object)1));
            Base = BuildTyped<IAmount>(descrNode.GetValue("base", (object)1));
        }

        // PORTED_RVA: 0x47d918c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return (float)Math.Log((float)Number.Generate(entity, arguments), (float)Base.Generate(entity, arguments));
        }

        // PORTED_RVA: 0x47d8f18
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Number;
            yield return Base;
        }
    }
}
