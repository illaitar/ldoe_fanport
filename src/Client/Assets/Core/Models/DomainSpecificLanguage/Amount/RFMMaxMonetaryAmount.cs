// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RFMMaxMonetaryAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RFMMaxMonetaryAmount : Amount
    {
        private readonly IAmount _seconds;

        // PORTED_RVA: 0x47e2e58
        public RFMMaxMonetaryAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            if (!descrNode.TryGetValue("seconds", out object secondsValue))
            {
                throw new KeyNotFoundException($"Amount '{Type}' requires 'seconds'");
            }
            _seconds = BuildTyped<IAmount>(secondsValue);
        }

        // PORTED_RVA: 0x47e3050
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            double seconds = _seconds.Generate(entity, arguments);
            return entity.Context.TransactionManager.MaxTransactionCost(seconds).Item1;
        }
    }
}
