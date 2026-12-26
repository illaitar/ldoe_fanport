// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MinAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class MinAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47dadb8
            get => GetAmounts();
        }

        public IAmount First
        {
            // PORTED_RVA: 0x47dae3c
            get;
        }

        public IAmount Second
        {
            // PORTED_RVA: 0x47dae44
            get;
        }

        // PORTED_RVA: 0x47dae4c
        public MinAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            First = BuildTyped<IAmount>(descrNode.GetValue("first", (object)0));
            Second = BuildTyped<IAmount>(descrNode.GetValue("second", (object)0));
        }

        // PORTED_RVA: 0x47db028
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double first = First.Generate(entity, arguments);
            double second = Second.Generate(entity, arguments);
            return first <= second ? first : second;
        }

        // PORTED_RVA: 0x47dadbc
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return First;
            yield return Second;
        }
    }
}
