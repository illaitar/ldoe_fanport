// PORTED_CLASS: Assets.Core.Models.Property.StringProperty
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class StringProperty : PrimitiveProperty<string>
    {
        // PORTED_RVA: 0x5c8005c
        public StringProperty(string value) : base(value)
        {
        }

        // PORTED_RVA: 0x5c800b4
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(Value);
        }
    }
}
