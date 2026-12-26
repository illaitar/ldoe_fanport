using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.InventoryModels
{
    public struct InventoryDBItem : ISerializableObject
    {
        public string Index;
        public float Count;
        public string Slots;
        public string id;
        public int Amount;

        public bool IsSerializable => true;

        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("stack_id", id);
            writer.NextValue();
            writer.WriteKeyValue("slots", Slots);
            writer.NextValue();
            writer.WriteKeyValue("amount", Amount);
            writer.NextValue();
            writer.WriteKeyValue("count_items", Count);
            writer.WriteDictionaryEnd();
        }
    }
}
