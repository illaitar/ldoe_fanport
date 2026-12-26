// PORTED_CLASS: Assets.Core.Models.Property.InventoryStackProperty
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Property
{
    public class InventoryStackProperty : PrimitiveProperty<IInventoryStack>
    {
        // PORTED_RVA: 0x5c7fde8
        public InventoryStackProperty(IInventoryStack inventoryStack) : base(inventoryStack)
        {
        }

        // PORTED_RVA: 0x5c7fe40
        public override void Serialize(ISerializeWriter writer)
        {
            _value.Serialize(writer);
        }
    }
}
