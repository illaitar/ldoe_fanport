// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SubAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SubAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47e8708
            get => GetAmounts();
        }

        public IAmount First
        {
            // PORTED_RVA: 0x47e878c
            get;
        }

        public IAmount Second
        {
            // PORTED_RVA: 0x47e8794
            get;
        }

        // PORTED_RVA: 0x47e879c
        public SubAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            First = BuildTyped<IAmount>(descrNode.GetValue("first", (object)0));
            Second = BuildTyped<IAmount>(descrNode.GetValue("second", (object)0));
        }

        // PORTED_RVA: 0x47e8978
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return First.Generate(entity, arguments) - Second.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x47e870c
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return First;
            yield return Second;
        }
    }
}
