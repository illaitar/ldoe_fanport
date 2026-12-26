// PORTED_CLASS: LdoeClient.Models.Battle.ItemsCollection.ItemsCollectionModels
using System.Collections;
using System.Collections.Generic;
using Models.Model.ItemsCollection;

namespace LdoeClient.Models.Battle.ItemsCollection
{
    public class ItemsCollectionModels : IEnumerable<IItemsCollectionModel>, IEnumerable
    {
        private readonly IItemsCollections _entityModels;
        private readonly IDictionary<string, IItemsCollectionModel> _models = new Dictionary<string, IItemsCollectionModel>();

        // PORTED_RVA: 0x8a33488
        public IItemsCollectionModel this[string key] => _models[key];

        // PORTED_RVA: 0x8a33000
        public ItemsCollectionModels(IItemsCollections itemsCollections)
        {
            _entityModels = itemsCollections;
            Init();
        }

        // PORTED_RVA: 0x8a330a4
        private void Init()
        {
            foreach (IItemsCollection entityModel in _entityModels)
            {
                ItemsCollectionModel model = new ItemsCollectionModel(entityModel);
                _models.Add(entityModel.Id, model);
            }
        }

        // PORTED_RVA: 0x8a33530
        IEnumerator<IItemsCollectionModel> IEnumerable<IItemsCollectionModel>.GetEnumerator()
        {
            return _models.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a33648
        public IEnumerator GetEnumerator()
        {
            return _models.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a33760
        public void AddListeners()
        {
            foreach (IItemsCollectionModel model in _models.Values)
            {
                model.AddListeners();
            }
        }

        // PORTED_RVA: 0x8a33ae8
        public void RemoveListeners()
        {
            foreach (IItemsCollectionModel model in _models.Values)
            {
                model.RemoveListeners();
            }
        }
    }
}
