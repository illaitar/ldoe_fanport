// PORTED_CLASS: Assets.Core.Models.Property.BoolProperty
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class BoolProperty : PrimitiveProperty<bool>
    {
        // PORTED_RVA: 0x5c7f800
        public BoolProperty(bool value) : base(value)
        {
        }

        // PORTED_RVA: 0x5c7f858
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_value);
        }
    }
}
