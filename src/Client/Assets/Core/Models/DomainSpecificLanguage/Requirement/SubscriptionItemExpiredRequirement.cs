// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SubscriptionItemExpiredRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class SubscriptionItemExpiredRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x477994c
        // PORTED_RVA: 0x4779954
        public string SubscriptionItemId { get; private set; }

        // PORTED_RVA: 0x477995c
        public SubscriptionItemExpiredRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SubscriptionItemId = global::Extensions.RawNodeExtension.GetString(descrNode, "subscription_item_id", string.Empty);
        }

        // PORTED_RVA: 0x4779a0c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (entity.Context.Player.SubscriptionsModel == null) return true;
            return entity.Context.Player.SubscriptionsModel.Subscriptions[SubscriptionItemId].IsExpired;
        }
    }
}
