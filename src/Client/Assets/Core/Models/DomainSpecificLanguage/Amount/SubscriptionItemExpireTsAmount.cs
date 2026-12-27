// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.SubscriptionItemExpireTsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public sealed class SubscriptionItemExpireTsAmount : Amount
    {
        public string SubscriptionItemId
        {
            // PORTED_RVA: 0x47e8c60
            get;
            // PORTED_RVA: 0x47e8c68
            private set;
        }

        // PORTED_RVA: 0x47e8c70
        public SubscriptionItemExpireTsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SubscriptionItemId = descrNode.GetString("subscription_item_id", string.Empty);
        }

        // PORTED_RVA: 0x47e8d00
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.SubscriptionsModel == null) return 0.0;
            return entity.Context.Player.SubscriptionsModel.Subscriptions[SubscriptionItemId].ExpireTs * 0.001;
        }
    }
}
