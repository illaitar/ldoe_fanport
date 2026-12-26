// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PowerAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PowerAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47e196c
            get => GetAmounts();
        }

        public IAmount First
        {
            // PORTED_RVA: 0x47e19f0
            get;
        }

        public IAmount Second
        {
            // PORTED_RVA: 0x47e19f8
            get;
        }

        // PORTED_RVA: 0x47e1a00
        public PowerAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            First = BuildTyped<IAmount>(descrNode.GetValue("first", (object)0));
            Second = BuildTyped<IAmount>(descrNode.GetValue("second", (object)0));
        }

        // PORTED_RVA: 0x47e1bdc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return Math.Pow(First.Generate(entity, arguments), Second.Generate(entity, arguments));
        }

        // PORTED_RVA: 0x47e1970
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return First;
            yield return Second;
        }
    }
}
