// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters.BuilderCollectionInventoryStackPresenter
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.InventoryStackPresenters
{
    public class BuilderCollectionInventoryStackPresenter : IInventoryStackPresenter, IIdentified
    {
        private readonly EntityContext _context;
        private readonly IBuildingCollection _collection;
        private readonly IInventories _inventories;
        private readonly IntPrivate _collectionItem;
        private readonly InventoryStackDescription _stackDescription;

        // PORTED_RVA: 0x5d775b4
        public string Id { get; }

        // PORTED_RVA: 0x5d775bc
        public string SourceId => _collection.Description.Id;

        // PORTED_RVA: 0x5d776d4
        public string SourceSection => "collections";

        // PORTED_RVA: 0x5d77228
        public BuilderCollectionInventoryStackPresenter(EntityContext context, IBuildingCollection collection, string itemId)
        {
            Id = itemId;
            _context = context;
            _collection = collection;
            _collectionItem = _collection.Amounts[itemId];
            _stackDescription = _context.References.InventoryStacks[itemId];
        }

        // PORTED_RVA: 0x5d77714
        public int GetAmount()
        {
            return _collectionItem.GetValue();
        }

        // PORTED_RVA: 0x5d7772c
        public void SetAmount(int amount)
        {
            _collectionItem.SetValue(amount);
        }

        // PORTED_RVA: 0x5d77744
        public int GetMaxAmount()
        {
            if (_stackDescription is LimitedInventoryStackDescription limited)
            {
                return limited.MaxAmount.GetValue();
            }
            return 1;
        }

        // PORTED_RVA: 0x5d77750
        public bool RemoveFromInventory()
        {
            return true;
        }

        // PORTED_RVA: 0x65c1e00
        public TStack GetStack<TStack>()
            where TStack : IInventoryStack
        {
            return (TStack)_context.References.GetInventoryStack(_stackDescription.Id, _collectionItem.GetValue());
        }
    }
}
