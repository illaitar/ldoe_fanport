// PORTED_CLASS: LdoeClient.Models.Battle.ItemsCollection.CollectionItemModel
using System;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.Battle.ItemsCollection
{
    public class CollectionItemModel : ICollectionItemModel
    {
        private readonly IInventoryItemDescription _itemDescription;
        private readonly int _maxAmount;
        private int _amount;

        public event Action Completed;

        // PORTED_RVA: 0x8a3199c
        // PORTED_RVA: 0x8a31a38
        public event CollectionItemHandler AmountChanged;

        // PORTED_RVA: 0x8a31b88
        public IInventoryItemDescription Description => _itemDescription;

        // PORTED_RVA: 0x8a31b90
        public int MaxAmount => _maxAmount;

        // PORTED_RVA: 0x8a31b98
        public int Amount => _amount;

        // PORTED_RVA: 0x8a31ba0
        public bool IsCompleted => _amount == _maxAmount;

        // PORTED_RVA: 0x8a31ad4
        public CollectionItemModel(IInventoryItemDescription itemDescription, int maxAmount, int amount)
        {
            _itemDescription = itemDescription;
            _maxAmount = maxAmount;
            _amount = amount;
        }

        // PORTED_RVA: 0x8a31b1c
        public void SetAmount(int amount)
        {
            int oldAmount = _amount;
            if (oldAmount != amount)
            {
                _amount = amount;
                AmountChanged?.Invoke(oldAmount, amount);
                if (_amount == _maxAmount)
                {
                    Completed?.Invoke();
                }
            }
        }
    }
}
