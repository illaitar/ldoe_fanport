// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ShopInboxItemRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ShopInboxItemRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _item;

        // PORTED_RVA: 0x47776c0
        public ShopInboxItemRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _item = global::Extensions.RawNodeExtension.GetString(descrNode, "item", string.Empty);
        }

        // PORTED_RVA: 0x4777770
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            return entity.Get<global::Assets.Core.Models.Shop.ShopInbox.IShopInbox>("shop_inbox").GetItem(_item) != null;
        }
    }
}
