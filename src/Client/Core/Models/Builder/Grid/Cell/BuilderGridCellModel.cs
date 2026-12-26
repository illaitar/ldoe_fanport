// PORTED_CLASS: Core.Models.Builder.Grid.Cell.BuilderGridCellModel
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Core.Models.Builder.Grid.Cell
{
    public class BuilderGridCellModel : IModel, ISerializableObject
    {
        private IndexedItem _item;

        // PORTED_RVA: 0x587b620
        public bool IsSerializable => true;

        // PORTED_RVA: 0x587b628
        public IndexedItem Item => _item;

        // PORTED_RVA: 0x587b630
        public BuilderGridCellModel(IDictionary<string, object> initNode)
        {
            _item = BuildIndexedItem("item", initNode);
        }

        // PORTED_RVA: 0x587a384
        public BuilderGridCellModel()
        {
        }

        // PORTED_RVA: 0x587b6a0
        private IndexedItem BuildIndexedItem(string key, IDictionary<string, object> initNode)
        {
            if (initNode.TryGetValue(key, out object value))
            {
                return new IndexedItem((IDictionary<string, object>)value);
            }

            return null;
        }

        // PORTED_RVA: 0x587a5fc
        public void SetItem(IndexedItem item)
        {
            _item = item;
            MarkChanged();
        }

        // PORTED_RVA: 0x587a840
        public void RemoveItem()
        {
            _item = null;
            MarkChanged();
        }

        // PORTED_RVA: 0x587b7c8
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x587b890
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (_item != null)
            {
                writer.WriteKeyValue("item", _item);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
