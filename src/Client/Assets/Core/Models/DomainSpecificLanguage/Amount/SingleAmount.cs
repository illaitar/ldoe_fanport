// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SingleAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SingleAmount : Amount, ISimpleAmount, IAmount, ITyped
    {
        private readonly DoublePrivate _amount;

        public double Amount
        {
            // PORTED_RVA: 0x47e718c
            get => _amount.GetValue();
        }

        // PORTED_RVA: 0x47e71a4
        public SingleAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = new DoublePrivate(descrNode.GetDouble("amount"));
        }

        // PORTED_RVA: 0x47e7258
        public SingleAmount(double amount)
            : base(EmptyRaw.Default)
        {
            _amount = new DoublePrivate(amount);
        }

        // PORTED_RVA: 0x47e7334
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return _amount.GetValue();
        }
    }
}
