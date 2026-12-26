// PORTED_CLASS: Models.Message.MoveToItemsCollectionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class MoveToItemsCollectionMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _slot = new StringProperty("slot");
        private readonly StringProperty _entity = new StringProperty("entity");
        private readonly StringProperty _collection = new StringProperty("collection");

        // PORTED_RVA: 0x8b1f044
        public MoveToItemsCollectionMessage(string slot, string entity, string collection)
            : base("move_to_items_collection")
        {
            AddProperties();
            _slot.Value = slot;
            _entity.Value = entity;
            _collection.Value = collection;
        }

        // PORTED_RVA: 0x8b1f1ec
        private void AddProperties()
        {
            _data.AddProperty(_slot);
            _data.AddProperty(_entity);
            _data.AddProperty(_collection);
        }
    }
}
