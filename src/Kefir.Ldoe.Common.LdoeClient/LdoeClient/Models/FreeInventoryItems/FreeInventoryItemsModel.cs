// PORTED_CLASS: LdoeClient.Models.FreeInventoryItems.FreeInventoryItemsModel
using System.Collections;
using System.Collections.Generic;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Fields.Base;
using Models.Model.FreeInventoryItemDescription;

namespace LdoeClient.Models.FreeInventoryItems
{
    public class FreeInventoryItemsModel : IFreeInventoryItemsModel, IEnumerable<IFreeInventoryItemModel>, IEnumerable, IListener
    {
        private readonly Dictionary<IFreeInventoryItemDescription, IFreeInventoryItemModel> _items = new Dictionary<IFreeInventoryItemDescription, IFreeInventoryItemModel>();

        // PORTED_RVA: 0x89a8fb0
        // PORTED_RVA: 0x89a904c
        public event FreeInventoryItemsHandler Added;

        // PORTED_RVA: 0x89a90e8
        // PORTED_RVA: 0x89a9184
        public event FreeInventoryItemsHandler Removed;

        // PORTED_RVA: 0x89a9220
        public FreeInventoryItemsModel(
            Framework.Legacy.Core.Collection.IReadOnlyCollection<IFreeInventoryItemDescription> itemDescriptions,
            IUserModel userModel,
            IEntitiesModel entitiesModel,
            IBattleModel battleModel,
            IBattleSessionModel battleSessionModel,
            ITickModel tickModel)
        {
            foreach (var description in itemDescriptions)
            {
                _items.Add(description, new FreeInventoryItemModel(description, userModel, entitiesModel, battleModel, battleSessionModel, tickModel));
            }
        }

        // PORTED_RVA: 0x89a95b4
        private void OnItemAmountChanged(IFreeInventoryItemDescription itemDescription, long oldAmount, long newAmount)
        {
            if (oldAmount <= 0 && newAmount > 0)
            {
                CallAdded(_items[itemDescription]);
            }
            else if (oldAmount > 0 && newAmount <= 0)
            {
                CallRemoved(_items[itemDescription]);
            }
        }

        // PORTED_RVA: 0x89a96c8
        public void AddListener()
        {
            foreach (var item in _items.Values)
            {
                item.AmountChanged += OnItemAmountChanged;
                item.AddListener();
            }
        }

        // PORTED_RVA: 0x89a9a60
        public void RemoveListener()
        {
            foreach (var item in _items.Values)
            {
                item.AmountChanged -= OnItemAmountChanged;
                item.RemoveListener();
            }
        }

        // PORTED_RVA: 0x89a9cf4
        // PORTED_RVA: 0x89a9d60
        // PORTED_RVA: 0x89a9d8c
        // PORTED_RVA: 0x89a9da8
        // PORTED_RVA: 0x89aa00c
        // PORTED_RVA: 0x89aa05c
        // PORTED_RVA: 0x89aa064
        // PORTED_RVA: 0x89aa09c
        public IEnumerator<IFreeInventoryItemModel> GetEnumerator()
        {
            foreach (var item in _items.Values)
            {
                if (item.Amount > 0)
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x89a9d88
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x89a9690
        private void CallAdded(IFreeInventoryItemModel item)
        {
            Added?.Invoke(item);
        }

        // PORTED_RVA: 0x89a96ac
        private void CallRemoved(IFreeInventoryItemModel item)
        {
            Removed?.Invoke(item);
        }
    }
}
