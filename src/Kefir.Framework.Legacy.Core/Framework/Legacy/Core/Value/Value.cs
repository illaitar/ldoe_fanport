// PORTED_CLASS: Framework.Legacy.Core.Value.Value
using System.Collections.Generic;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public abstract class Value : IValue
    {
        public abstract IValue this[int index] { get; }
        public abstract IValue this[string key] { get; }
        public abstract IEnumerable<string> Keys { get; }
        public abstract int Count { get; }
        public abstract bool IsNull { get; }

        public abstract bool AsBool();
        public abstract byte AsByte();
        public abstract short AsShort();
        public abstract int AsInt();
        public abstract long AsLong();
        public abstract float AsFloat();
        public abstract double AsDouble();
        public abstract string AsString();
        public abstract bool AsBool(bool defaultValue);
        public abstract byte AsByte(byte defaultValue);
        public abstract short AsShort(short defaultValue);
        public abstract int AsInt(int defaultValue);
        public abstract long AsLong(long defaultValue);
        public abstract float AsFloat(float defaultValue);
        public abstract double AsDouble(double defaultValue);
        public abstract string AsString(string defaultValue);
        public abstract byte[] AsByteArray();
        public abstract bool TryAsByteArray(out byte[] bytes);
        public abstract IEnumerable<IValue> AsList();
        public abstract IEnumerable<IValue> TryAsList();
        public abstract IEnumerable<KeyValuePair<string, IValue>> AsDictionary();
        public abstract IEnumerable<KeyValuePair<string, IValue>> TryAsDictionary();
        public abstract IEnumerable<KeyValuePair<IValue, IValue>> AsMap();
        public abstract IEnumerable<KeyValuePair<IValue, IValue>> TryAsMap();
        public abstract IValue TryGetNode(int index);
        public abstract IValue TryGetNode(string key);
        public abstract bool TryGetValue(string key, out IValue value);
        public abstract bool Contains(string key);
        public abstract void Write(IStream stream);
        public abstract bool Diff(IValue newer, out IValue diff);

        // PORTED_RVA: 0x88e04a8
        protected Value()
        {
        }
    }
}
