// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.RFMMonetaryAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class RFMMonetaryAmount : Amount
    {
        // PORTED_RVA: 0x47e31a4
        public RFMMonetaryAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e31ac
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.TransactionManager.SummaryTransactionsCost();
        }
    }
}
