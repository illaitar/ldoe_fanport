// PORTED_CLASS: Framework.Legacy.Core.Value.NullValue
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class NullValue : Value
    {
        // PORTED_RVA: 0x88e2ff8
        public static readonly NullValue Instance = new NullValue();

        public override IValue this[string key]
        {
            // PORTED_RVA: 0x88e2cf0
            get => throw new InvalidCastException();
        }

        public override IValue this[int index]
        {
            // PORTED_RVA: 0x88e2d28
            get => throw new InvalidCastException();
        }

        public override IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x88e2d90
            // PORTED_RVA: 0x88e2dfc
            // PORTED_RVA: 0x88e33f8
            // PORTED_RVA: 0x88e33fc
            // PORTED_RVA: 0x88e3414
            // PORTED_RVA: 0x88e341c
            // PORTED_RVA: 0x88e3454
            // PORTED_RVA: 0x88e345c
            // PORTED_RVA: 0x88e34ec
            get
            {
                yield break;
            }
        }

        // PORTED_RVA: 0x88e2e30
        public override int Count => 0;

        // PORTED_RVA: 0x88e2e38
        public override bool IsNull => true;

        // PORTED_RVA: 0x88e2818
        public override bool AsBool()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2850
        public override byte AsByte()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2888
        public override short AsShort()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e28c0
        public override int AsInt()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e28f8
        public override long AsLong()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2930
        public override float AsFloat()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2968
        public override double AsDouble()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e29a0
        public override string AsString()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e29d8
        public override bool AsBool(bool defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e29e0
        public override byte AsByte(byte defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e29e8
        public override short AsShort(short defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e29f0
        public override int AsInt(int defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e29f8
        public override long AsLong(long defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e2a00
        public override float AsFloat(float defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e2a04
        public override double AsDouble(double defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e2a08
        public override string AsString(string defaultValue)
        {
            return defaultValue;
        }

        // PORTED_RVA: 0x88e2a10
        public override byte[] AsByteArray()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2a48
        public override bool TryAsByteArray(out byte[] bytes)
        {
            bytes = null;
            return false;
        }

        // PORTED_RVA: 0x88e2a68
        public override IEnumerable<IValue> AsList()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2aa0
        // PORTED_RVA: 0x88e2b0c
        // PORTED_RVA: 0x88e31b0
        // PORTED_RVA: 0x88e31b4
        // PORTED_RVA: 0x88e31cc
        // PORTED_RVA: 0x88e31d4
        // PORTED_RVA: 0x88e320c
        // PORTED_RVA: 0x88e3214
        // PORTED_RVA: 0x88e32a4
        public override IEnumerable<IValue> TryAsList()
        {
            yield break;
        }

        // PORTED_RVA: 0x88e2b40
        public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2b78
        // PORTED_RVA: 0x88e2be4
        // PORTED_RVA: 0x88e3060
        // PORTED_RVA: 0x88e3064
        // PORTED_RVA: 0x88e307c
        // PORTED_RVA: 0x88e3088
        // PORTED_RVA: 0x88e30c0
        // PORTED_RVA: 0x88e311c
        // PORTED_RVA: 0x88e31ac
        public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
        {
            yield break;
        }

        // PORTED_RVA: 0x88e2c18
        public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x88e2c50
        // PORTED_RVA: 0x88e2cbc
        // PORTED_RVA: 0x88e32a8
        // PORTED_RVA: 0x88e32ac
        // PORTED_RVA: 0x88e32c4
        // PORTED_RVA: 0x88e32d0
        // PORTED_RVA: 0x88e3308
        // PORTED_RVA: 0x88e3364
        // PORTED_RVA: 0x88e33f4
        public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
        {
            yield break;
        }

        // PORTED_RVA: 0x88e2d60
        public override IValue TryGetNode(int index)
        {
            return this;
        }

        // PORTED_RVA: 0x88e2d64
        public override IValue TryGetNode(string key)
        {
            return this;
        }

        // PORTED_RVA: 0x88e2d68
        public override bool TryGetValue(string key, out IValue value)
        {
            value = null;
            return false;
        }

        // PORTED_RVA: 0x88e2d88
        public override bool Contains(string key)
        {
            return false;
        }

        // PORTED_RVA: 0x88e2e40
        public override bool Diff(IValue newer, out IValue diff)
        {
            if (newer.IsNull)
            {
                diff = null;
                return false;
            }
            diff = newer;
            return true;
        }

        // PORTED_RVA: 0x88e2f18
        public override string ToString()
        {
            return "null";
        }

        // PORTED_RVA: 0x88e2f58
        public override void Write(IStream stream)
        {
            stream.WriteNull();
        }

        // PORTED_RVA: 0x88df310
        public NullValue()
        {
        }
    }
}
