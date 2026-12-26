// PORTED_CLASS: Assets.Core.Models.Property.DoubleProperty
using Assets.Core.Any;

namespace Assets.Core.Models.Property
{
    public class DoubleProperty : PrimitiveProperty<double>
    {
        // PORTED_RVA: 0x5c7f984
        public DoubleProperty(double value) : base(value)
        {
        }

        // PORTED_RVA: 0x5c7f9dc
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_value);
        }
    }
}
