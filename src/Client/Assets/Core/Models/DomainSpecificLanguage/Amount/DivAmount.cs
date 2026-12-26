// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.DivAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class DivAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        // PORTED_RVA: 0x47cf200
        public IEnumerable<IAmount> Amounts => GetAmounts();

        // PORTED_RVA: 0x47cf284
        public IAmount First { get; }

        // PORTED_RVA: 0x47cf28c
        public IAmount Second { get; }

        // PORTED_RVA: 0x47cf294
        public DivAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            First = BuildTyped<IAmount>(descrNode.GetValue("first", (object)0));
            Second = BuildTyped<IAmount>(descrNode.GetValue("second", (object)0));
        }

        // PORTED_RVA: 0x47cf46c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return First.Generate(entity, arguments) / Second.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x47cf204
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return First;
            yield return Second;
        }
    }
}
