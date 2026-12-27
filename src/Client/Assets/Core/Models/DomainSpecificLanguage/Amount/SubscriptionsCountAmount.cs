// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SubscriptionsCountAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class SubscriptionsCountAmount : Amount
    {
        // PORTED_RVA: 0x47e8ec4
        public SubscriptionsCountAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47e8ecc
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.SubscriptionsModel != null ? entity.Context.Player.SubscriptionsModel.GetAllSubscriptionsCount() : 0.0;
        }
    }
}
