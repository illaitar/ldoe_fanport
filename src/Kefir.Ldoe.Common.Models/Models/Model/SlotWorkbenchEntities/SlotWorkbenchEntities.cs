// PORTED_CLASS: Models.Model.SlotWorkbenchEntities.SlotWorkbenchEntities
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.EntityContext;
using Framework.Legacy.Ecs.Model;
using Models.Entities;
using Models.Model.CharacterDescription;

namespace Models.Model.SlotWorkbenchEntities
{
    public class SlotWorkbenchEntities : Model<CollectionModel<ICollectionModel<ISlotWorkbenchEntity>>>, ISlotWorkbenchEntities, IModel, IProperty, IIdentified, IEnumerable<ISlotWorkbenchEntity>, IEnumerable
    {
        private readonly global::Framework.Legacy.Core.Collection.IReadOnlyCollection<ICharacterDescription> _characters;
        private readonly IEntityDescription _itemEntityDescription;
        private readonly IDictionary<string, ISlotWorkbenchEntity> _cache = new Dictionary<string, ISlotWorkbenchEntity>();

        // PORTED_RVA: 0x8b5f600
        // PORTED_RVA: 0x8b5f69c
        public event SlotWorkbenchEntitiesHandler Added;

        // PORTED_RVA: 0x8b5f738
        // PORTED_RVA: 0x8b5f7d4
        public event SlotWorkbenchEntitiesHandler Removed;

        // PORTED_RVA: 0x8b5f870
        public SlotWorkbenchEntities(string id, IEntity entity, global::Framework.Legacy.Core.Collection.IReadOnlyCollection<ICharacterDescription> characters, IEntityDescription itemEntityDescription)
            : base(entity, new CollectionModel<ICollectionModel<ISlotWorkbenchEntity>>(id, characterDecriptionId => Build(characterDecriptionId, entity, characters, itemEntityDescription)))
        {
            _characters = characters;
            _itemEntityDescription = itemEntityDescription;
            _data.Added += OnCategoryAdded;
            _data.Removed += OnCategoryRemoved;
        }

        // PORTED_RVA: 0x8b5fb34
        private static ICollectionModel<ISlotWorkbenchEntity> Build(string characterDescriptionId, IEntity entity, global::Framework.Legacy.Core.Collection.IReadOnlyCollection<ICharacterDescription> characters, IEntityDescription itemEntityDescription)
        {
            ICharacterDescription character = characters[characterDescriptionId];
            IEntityContext context = entity.Context;
            return new CollectionModel<ISlotWorkbenchEntity>(characterDescriptionId, entityId => new SlotWorkbenchEntity(entityId, itemEntityDescription, context, character));
        }

        // PORTED_RVA: 0x8b5fd60
        private void OnCategoryAdded(ICollectionModel<ICollectionModel<ISlotWorkbenchEntity>> model, ICollectionModel<ISlotWorkbenchEntity> item)
        {
            foreach (ISlotWorkbenchEntity entity in item)
            {
                OnEntityAdded(item, entity);
            }
            item.Added += OnEntityAdded;
            item.Removed += OnEntityRemoved;
        }

        // PORTED_RVA: 0x8b602b8
        private void OnCategoryRemoved(ICollectionModel<ICollectionModel<ISlotWorkbenchEntity>> model, ICollectionModel<ISlotWorkbenchEntity> item)
        {
            foreach (ISlotWorkbenchEntity entity in item)
            {
                OnEntityRemoved(item, entity);
            }
            item.Added -= OnEntityAdded;
            item.Removed -= OnEntityRemoved;
        }

        // PORTED_RVA: 0x8b6015c
        private void OnEntityAdded(ICollectionModel<ISlotWorkbenchEntity> model, ISlotWorkbenchEntity item)
        {
            _cache.Add(item.Id, item);
            CallAdded(item);
        }

        // PORTED_RVA: 0x8b606b8
        private void OnEntityRemoved(ICollectionModel<ISlotWorkbenchEntity> model, ISlotWorkbenchEntity item)
        {
            _cache.Remove(item.Id);
            CallRemoved(item);
        }

        // PORTED_RVA: 0x8b60860
        public IEnumerator<ISlotWorkbenchEntity> GetEnumerator()
        {
            return _cache.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8b60978
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8b60810
        private void CallAdded(ISlotWorkbenchEntity entity)
        {
            Added?.Invoke(this, entity);
        }

        // PORTED_RVA: 0x8b60838
        private void CallRemoved(ISlotWorkbenchEntity entity)
        {
            Removed?.Invoke(this, entity);
        }
    }
}
