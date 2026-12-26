// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CalculatorAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Calculators;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CalculatorAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;
        private readonly ICalculator _calculator;

        // PORTED_RVA: 0x47ca6c0
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47ca6c8
        public CalculatorAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
            _calculator = BuildTyped<ICalculator>(descrNode.GetNode("calculator"));
        }

        // PORTED_RVA: 0x47ca7c0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return _calculator.Number(_amount.Generate(entity, arguments));
        }
    }
}
