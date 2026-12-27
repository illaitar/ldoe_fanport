// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SubscriptionItemMaxLevel
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class SubscriptionItemMaxLevel : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        // PORTED_RVA: 0x4779bbc
        // PORTED_RVA: 0x4779bc4
        public string SubscriptionItemId { get; private set; }

        // PORTED_RVA: 0x4779bcc
        public SubscriptionItemMaxLevel(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SubscriptionItemId = global::Extensions.RawNodeExtension.GetString(descrNode, "subscription_item_id", string.Empty);
        }

        // PORTED_RVA: 0x4779c7c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (entity.Context.Player.SubscriptionsModel == null) return false;
            return entity.Context.Player.SubscriptionsModel.Subscriptions[SubscriptionItemId].IsMaxLevel;
        }
    }
}
