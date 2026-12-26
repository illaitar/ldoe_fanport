// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ShopInboxItemRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ShopInboxItemRequirementObserver : RequirementObserver<ShopInboxItemRequirement>
    {
        private readonly IShopInbox _inbox;

        // PORTED_RVA: 0x47c1770
        public ShopInboxItemRequirementObserver(IEntity entity, ShopInboxItemRequirement requirement)
            : base(entity, requirement)
        {
            _inbox = _entity.Get<IShopInbox>("shop_inbox");
        }

        // PORTED_RVA: 0x47c188c
        protected override void OnAttach()
        {
            _inbox.ItemAdded += OnItemAddedOrRemoved;
            _inbox.ItemRemoved += OnItemAddedOrRemoved;
        }

        // PORTED_RVA: 0x47c1a08
        private void OnItemAddedOrRemoved(IShopInbox inbox, IShopInboxItem item)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c1a50
        protected override void OnDetach()
        {
            _inbox.ItemAdded -= OnItemAddedOrRemoved;
            _inbox.ItemRemoved -= OnItemAddedOrRemoved;
        }
    }
}
