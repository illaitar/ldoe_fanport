// PORTED_CLASS: Assets.Core.Models.Property.FloatProperty
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class FloatProperty : PrimitiveProperty<float>
    {
        // PORTED_RVA: 0x5c7fa90
        public FloatProperty(float value) : base(value)
        {
        }

        // PORTED_RVA: 0x5c7fae8
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_value);
        }
    }
}
