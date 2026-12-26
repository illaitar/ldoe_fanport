// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SimpleAmount
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SimpleAmount : IAmount, ITyped, ISimpleAmount
    {
        public static readonly SimpleAmount Instance;
        private readonly DoublePrivate _amount;

        public string Type
        {
            // PORTED_RVA: 0x47e6e0c
            get => "simple";
        }

        public double Amount
        {
            // PORTED_RVA: 0x47e6e4c
            get => _amount.GetValue();
        }

        // PORTED_RVA: 0x47e6ef8
        static SimpleAmount()
        {
            Instance = new SimpleAmount(0.0);
        }

        // PORTED_RVA: 0x47e6e64
        public SimpleAmount(double amount)
        {
            _amount = new DoublePrivate(amount);
        }

        // PORTED_RVA: 0x47e6ee0
        public double Generate(IEntity entity, IArguments arguments = null)
        {
            return _amount.GetValue();
        }
    }
}
