// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ModAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ModAmount : Amount, IMultipleProxyAmount, IAmount, ITyped
    {
        public IEnumerable<IAmount> Amounts
        {
            // PORTED_RVA: 0x47db314
            get => GetAmounts();
        }

        public IAmount Operand
        {
            // PORTED_RVA: 0x47db398
            get;
        }

        public IAmount Base
        {
            // PORTED_RVA: 0x47db3a0
            get;
        }

        // PORTED_RVA: 0x47db3a8
        public ModAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Operand = BuildTyped<IAmount>(descrNode.GetValue("operand", (object)0));
            Base = BuildTyped<IAmount>(descrNode.GetValue("base", (object)0));
        }

        // PORTED_RVA: 0x47db584
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return Operand.Generate(entity, arguments) % Base.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x47db318
        private IEnumerable<IAmount> GetAmounts()
        {
            yield return Operand;
            yield return Base;
        }
    }
}
