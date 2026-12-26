// PORTED_CLASS: Assets.Core.Models.Property.Vector3Property
using System.Globalization;
using Assets.Core.Any;
using UnityEngine;

namespace Assets.Core.Models.Property
{
    public class Vector3Property : PrimitiveProperty<Vector3>
    {
        private NumberFormatInfo _numberFormatInfo;

        // PORTED_RVA: 0x5c7f748
        public Vector3Property(Vector3 value) : base(value)
        {
            _numberFormatInfo = NumberFormatInfo.InvariantInfo;
        }

        // PORTED_RVA: 0x5c80170
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteValue(_value);
        }
    }
}
