// PORTED_CLASS: Assets.Core.Models.Property.IntProperty
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class IntProperty : PrimitiveProperty<int>
    {
        // PORTED_RVA: 0x5c7fce4
        public IntProperty(int value) : base(value)
        {
        }

        // PORTED_RVA: 0x5c7fd3c
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_value);
        }
    }
}
