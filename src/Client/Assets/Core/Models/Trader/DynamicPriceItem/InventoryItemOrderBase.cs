// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.InventoryItemOrderBase
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public abstract class InventoryItemOrderBase : IInventoryItemOrder, ISerializableObject
    {
        protected readonly string _type;

        // PORTED_RVA: 0x5b99f88
        public bool IsSerializable => true;

        public abstract int Amount { get; }
        public abstract string ItemId { get; }

        // PORTED_RVA: 0x5b99f90
        protected InventoryItemOrderBase(string type)
        {
            _type = type;
        }

        // PORTED_RVA: 0x5b99fc0
        protected InventoryItemOrderBase(IDictionary<string, object> decNode)
        {
            _type = decNode.GetString("type");
        }

        public abstract bool CheckStackQuality(IInventoryStack stack);
        public abstract void Serialize(ISerializeWriter writer);
    }
}
