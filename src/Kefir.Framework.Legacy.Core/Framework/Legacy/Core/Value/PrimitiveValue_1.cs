// PORTED_CLASS: Framework.Legacy.Core.Value.PrimitiveValue`1
using System;
using System.Collections.Generic;

namespace Framework.Legacy.Core.Value
{
    public abstract class PrimitiveValue<T> : Value, IPrimitiveValue<T>, IValue
    {
        protected T _value;

        public override IValue this[string key]
        {
            // PORTED_RVA: 0x773c008
            get => throw new InvalidCastException();
        }

        public override IValue this[int index]
        {
            // PORTED_RVA: 0x773c03c
            get => throw new InvalidCastException();
        }

        public override IEnumerable<string> Keys
        {
            // PORTED_RVA: 0x773c180
            get => throw new InvalidCastException();
        }

        public override int Count
        {
            // PORTED_RVA: 0x773c1b4
            get => throw new InvalidCastException();
        }

        // PORTED_RVA: 0x773c1e8
        public override bool IsNull => false;

        // PORTED_RVA: 0x773c238
        public T Value => _value;

        // PORTED_RVA: 0x773bd80
        protected PrimitiveValue(T value)
        {
            _value = value;
        }

        // PORTED_RVA: 0x773bda8
        public override bool AsBool(bool defaultValue)
        {
            return AsBool();
        }

        // PORTED_RVA: 0x773bdc4
        public override byte AsByte(byte defaultValue)
        {
            return AsByte();
        }

        // PORTED_RVA: 0x773bde0
        public override short AsShort(short defaultValue)
        {
            return AsShort();
        }

        // PORTED_RVA: 0x773bdfc
        public override int AsInt(int defaultValue)
        {
            return AsInt();
        }

        // PORTED_RVA: 0x773be18
        public override long AsLong(long defaultValue)
        {
            return AsLong();
        }

        // PORTED_RVA: 0x773be34
        public override float AsFloat(float defaultValue)
        {
            return AsFloat();
        }

        // PORTED_RVA: 0x773be50
        public override double AsDouble(double defaultValue)
        {
            return AsDouble();
        }

        // PORTED_RVA: 0x773be6c
        public override string AsString(string defaultValue)
        {
            return AsString();
        }

        // PORTED_RVA: 0x773be88
        public override IEnumerable<IValue> AsList()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x773bebc
        // PORTED_RVA: 0x8399e10
        // PORTED_RVA: 0x8399e44
        // PORTED_RVA: 0x8399e48
        // PORTED_RVA: 0x8399e60
        // PORTED_RVA: 0x8399e68
        // PORTED_RVA: 0x8399e9c
        // PORTED_RVA: 0x8399ea4
        // PORTED_RVA: 0x8399f28
        public override IEnumerable<IValue> TryAsList()
        {
            yield break;
        }

        // PORTED_RVA: 0x773bf08
        public override IEnumerable<KeyValuePair<string, IValue>> AsDictionary()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x773bf3c
        // PORTED_RVA: 0x839908c
        // PORTED_RVA: 0x83990c0
        // PORTED_RVA: 0x83990c4
        // PORTED_RVA: 0x83990dc
        // PORTED_RVA: 0x83990e8
        // PORTED_RVA: 0x839911c
        // PORTED_RVA: 0x8399178
        // PORTED_RVA: 0x83991fc
        public override IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary()
        {
            yield break;
        }

        // PORTED_RVA: 0x773bf88
        public override IEnumerable<KeyValuePair<IValue, IValue>> AsMap()
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x773bfbc
        // PORTED_RVA: 0x839aad0
        // PORTED_RVA: 0x839ab04
        // PORTED_RVA: 0x839ab08
        // PORTED_RVA: 0x839ab20
        // PORTED_RVA: 0x839ab2c
        // PORTED_RVA: 0x839ab60
        // PORTED_RVA: 0x839abbc
        // PORTED_RVA: 0x839ac40
        public override IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap()
        {
            yield break;
        }

        // PORTED_RVA: 0x773c070
        public override IValue TryGetNode(int index)
        {
            return new NullValue();
        }

        // PORTED_RVA: 0x773c0c4
        public override IValue TryGetNode(string key)
        {
            return new NullValue();
        }

        // PORTED_RVA: 0x773c118
        public override bool TryGetValue(string key, out IValue value)
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x773c14c
        public override bool Contains(string key)
        {
            throw new InvalidCastException();
        }

        // PORTED_RVA: 0x773c1f0
        public override string ToString()
        {
            return _value.ToString();
        }

        // PORTED_RVA: 0x773c240
        public override bool Diff(IValue newer, out IValue diff)
        {
            if (newer is IPrimitiveValue<T> && IsEqual(newer))
            {
                diff = null;
                return false;
            }
            diff = newer;
            return true;
        }

        protected abstract bool IsEqual(IValue value);
    }
}
