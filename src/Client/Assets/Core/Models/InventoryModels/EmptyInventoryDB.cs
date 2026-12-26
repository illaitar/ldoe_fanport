using System;
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Models.InventoryModels
{
    public class EmptyInventoryDB : IInventoryDB, IPagedSerializableObject, ISerializableObject
    {
        public bool IsSerializable => false;

        public bool HasNextPage => false;

        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }

        public void ResetPagesCounter()
        {
        }

        public bool SerializeNextPage(ISerializeWriter writer, int pageSize)
        {
            return false;
        }

        public void Add(IInventoryStack stack)
        {
        }

        public void Add(IShopInboxItem inboxItem)
        {
        }

        public string[] GetJSONStrings(int maxPageSize)
        {
            return Array.Empty<string>();
        }

        public EmptyInventoryDB()
        {
        }
    }
}
