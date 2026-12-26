// PORTED_CLASS: LdoeClient.Models.BaseDictionaryModels`2
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Model;

namespace LdoeClient.Models
{
    public abstract class BaseDictionaryModels<TModel, TClient> : BaseUsersModel<TClient>
        where TModel : IModel
        where TClient : class, ITaggedModel
    {
        private readonly ICollectionModel<TModel> _models;

        // PORTED_RVA: 0x7c0bfac
        protected BaseDictionaryModels(ICollectionModel<TModel> models)
        {
            _models = models;
        }

        // PORTED_RVA: 0x7c0bfe4
        private void AddListeners()
        {
            _models.Added += OnAdded;
            _models.Removed += OnRemoved;
        }

        // PORTED_RVA: 0x7c0c18c
        private void RemoveListeners()
        {
            _models.Added -= OnAdded;
            _models.Removed -= OnRemoved;
        }

        // PORTED_RVA: 0x7c0c338
        private void OnAdded(ICollectionModel<TModel> models, TModel item)
        {
            OnAdded(CreateModel(item, false));
        }

        // PORTED_RVA: 0x7c0c380
        private void OnRemoved(ICollectionModel<TModel> models, TModel item)
        {
            TClient model = _taggedDictionary[item.Id];
            RemoveModel(model);
            OnRemoved(model);
        }

        protected abstract TClient CreateModel(TModel item, bool innerInit);

        protected abstract void RemoveModel(TClient model);

        // PORTED_RVA: 0x7c0c4ec
        protected override void InnerInit()
        {
            foreach (string key in _models.Keys)
            {
                _taggedDictionary.Add(CreateModel(_models[key], true));
            }

            AddListeners();
        }

        // PORTED_RVA: 0x7c0c96c
        public override void Clear()
        {
            RemoveListeners();
            foreach (TClient model in _taggedDictionary)
            {
                RemoveModel(model);
            }

            base.Clear();
        }
    }
}
