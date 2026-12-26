// PORTED_CLASS: LdoeClient.Models.Battle.ItemsCollection.ItemsCollectionModel
using System;
using System.Collections;
using System.Collections.Generic;
using Models.Model.InventoryItem;
using Models.Model.ItemsCollection;

namespace LdoeClient.Models.Battle.ItemsCollection
{
    public class ItemsCollectionModel : IItemsCollectionModel, IEnumerable<ICollectionItemModel>, IEnumerable
    {
        private readonly IItemsCollectionDescription _description;
        private readonly IItemsCollection _model;
        private readonly IDictionary<IInventoryItemDescription, ICollectionItemModel> _itemModels = new Dictionary<IInventoryItemDescription, ICollectionItemModel>();

        // PORTED_RVA: 0x8a31c64
        // PORTED_RVA: 0x8a31d00
        public event Action Completed;

        // PORTED_RVA: 0x8a31d9c
        // PORTED_RVA: 0x8a31e38
        public event Action Finished;

        // PORTED_RVA: 0x8a32a4c
        public bool IsCompleted => _model.IsCompleted;

        // PORTED_RVA: 0x8a32984
        public bool IsFinished => _model.CheckFinish();

        // PORTED_RVA: 0x8a32af0
        public IItemsCollectionDescription Description => _description;

        // PORTED_RVA: 0x8a32af8
        public int Count => _itemModels.Count;

        // PORTED_RVA: 0x8a31ed4
        public ItemsCollectionModel(IItemsCollection model)
        {
            _model = model;
            _description = model.Description;
            InitItems();
        }

        // PORTED_RVA: 0x8a31ffc
        private void InitItems()
        {
            foreach (KeyValuePair<IInventoryItemDescription, int> pair in _description.Items)
            {
                _model.TryGetAmount(pair.Key, out int amount);
                _itemModels.Add(pair.Key, new CollectionItemModel(pair.Key, pair.Value, amount));
            }

            CheckFinish();
        }

        // PORTED_RVA: 0x8a324d4
        private void OnCollectionChanged(IItemsCollection collection)
        {
            foreach (IInventoryItemDescription itemDescription in _itemModels.Keys)
            {
                _model.TryGetAmount(itemDescription, out int amount);
                _itemModels[itemDescription].SetAmount(amount);
            }

            CheckFinish();
        }

        // PORTED_RVA: 0x8a324a0
        private void CheckFinish()
        {
            if (IsFinished)
            {
                Finished?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a32a28
        private void OnCompletedChanged(IItemsCollection collection, bool oldValue, bool newValue)
        {
            if (newValue && !oldValue)
            {
                Completed?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a32b98
        public IEnumerator<ICollectionItemModel> GetEnumerator()
        {
            return _itemModels.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a32cb0
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8a32cb4
        public void AddListeners()
        {
            _model.CollectionChanged += OnCollectionChanged;
            _model.CompletedChanged += OnCompletedChanged;
        }

        // PORTED_RVA: 0x8a32e58
        public void RemoveListeners()
        {
            _model.CollectionChanged -= OnCollectionChanged;
            _model.CompletedChanged -= OnCompletedChanged;
        }
    }
}
