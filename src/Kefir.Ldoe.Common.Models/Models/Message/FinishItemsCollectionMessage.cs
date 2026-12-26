// PORTED_CLASS: Models.Message.FinishItemsCollectionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class FinishItemsCollectionMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _entity = new StringProperty("entity");
        private readonly StringProperty _collection = new StringProperty("collection");

        // PORTED_RVA: 0x8b1b508
        public FinishItemsCollectionMessage(string entity, string collection)
            : base("finish_items_collection")
        {
            AddProperties();
            _entity.Value = entity;
            _collection.Value = collection;
        }

        // PORTED_RVA: 0x8b1b650
        private void AddProperties()
        {
            _data.AddProperty(_entity);
            _data.AddProperty(_collection);
        }
    }
}
