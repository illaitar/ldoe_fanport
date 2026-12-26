// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters.InboxItemInventoryStackPresenter
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters
{
    public class InboxItemInventoryStackPresenter : IInventoryStackPresenter, IIdentified
    {
        private readonly EntityContext _context;
        private readonly IShopInboxItem _inboxItem;
        private readonly InventoryStackDescription _stackDescription;

        // PORTED_RVA: 0x5d77758
        public string Id => _stackDescription.Id;

        // PORTED_RVA: 0x5d77770
        public string SourceId => string.Empty;

        // PORTED_RVA: 0x5d777b0
        public string SourceSection => "shop_inbox";

        // PORTED_RVA: 0x5d70c5c
        public InboxItemInventoryStackPresenter(EntityContext context, IShopInboxItem inboxItem)
        {
            _context = context;
            _inboxItem = inboxItem;
            _stackDescription = _context.References.InventoryStacks[_inboxItem.Description.StackId];
        }

        // PORTED_RVA: 0x5d777f0
        public int GetAmount()
        {
            return _inboxItem.Count;
        }

        // PORTED_RVA: 0x5d77894
        public void SetAmount(int amount)
        {
            _inboxItem.ChangeAmount(_context.Player, amount);
        }

        // PORTED_RVA: 0x5d77958
        public int GetMaxAmount()
        {
            if (_stackDescription is LimitedInventoryStackDescription limitedDescription)
            {
                return limitedDescription.MaxAmount.GetValue();
            }
            return 1;
        }

        // PORTED_RVA: 0x5d77964
        public bool RemoveFromInventory()
        {
            return true;
        }

        // PORTED_RVA: 0x66ea16c
        public TStack GetStack<TStack>() where TStack : IInventoryStack
        {
            return (TStack)_context.References.GetInventoryStack(_stackDescription.Id, _inboxItem.Count);
        }
    }
}
