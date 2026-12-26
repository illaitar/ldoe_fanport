// PORTED_CLASS: Assets.Core.Models.Property.BoundsProperty
using Assets.Core.Any;
using UnityEngine;

namespace Assets.Core.Models.Property
{
    public class BoundsProperty : PrimitiveProperty<Bounds>
    {
        // PORTED_RVA: 0x5c7f908
        public BoundsProperty(Bounds value, bool isSerializable = true) : base(value)
        {
            _isSerializable = false;
        }

        // PORTED_RVA: 0x5c7f980
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
