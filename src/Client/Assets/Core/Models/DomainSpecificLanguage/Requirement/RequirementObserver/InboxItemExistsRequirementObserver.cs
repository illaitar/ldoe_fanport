// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InboxItemExistsRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InboxItemExistsRequirementObserver : RequirementObserver<InboxItemExistsRequirement>
    {
        private readonly IShopInbox _inbox;

        // PORTED_RVA: 0x47b10f0
        public InboxItemExistsRequirementObserver(IEntity entity, InboxItemExistsRequirement requirement)
            : base(entity, requirement)
        {
            _inbox = _entity.Get<IShopInbox>("shop_inbox");
        }

        // PORTED_RVA: 0x47b120c
        protected override void OnAttach()
        {
            _inbox.ItemAdded += OnItemAddedOrRemoved;
            _inbox.ItemRemoved += OnItemAddedOrRemoved;
            _inbox.ItemChanged += OnItemChanged;
        }

        // PORTED_RVA: 0x47b1434
        private void OnItemAddedOrRemoved(IShopInbox inbox, IShopInboxItem item)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b147c
        private void OnItemChanged(IShopInbox inbox)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b14c4
        protected override void OnDetach()
        {
            _inbox.ItemAdded -= OnItemAddedOrRemoved;
            _inbox.ItemRemoved -= OnItemAddedOrRemoved;
            _inbox.ItemChanged -= OnItemChanged;
        }
    }
}
