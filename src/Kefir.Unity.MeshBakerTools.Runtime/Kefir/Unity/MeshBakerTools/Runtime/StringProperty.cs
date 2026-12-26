// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.StringProperty
using System;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    [Serializable]
    public struct StringProperty
    {
        public string Key;
        public string Value;

        // PORTED_RVA: 0x8c5a344
        public bool Equals(StringProperty other)
        {
            return Key == other.Key && Value == other.Value;
        }

        // PORTED_RVA: 0x8c5a38c
        public override bool Equals(object obj)
        {
            return obj is StringProperty other && Equals(other);
        }

        // PORTED_RVA: 0x8c5a408
        public override int GetHashCode()
        {
            return HashCode.Combine(Key, Value);
        }
    }
}
