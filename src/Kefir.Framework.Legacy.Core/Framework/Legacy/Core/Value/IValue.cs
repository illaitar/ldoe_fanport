// PORTED_CLASS: Framework.Legacy.Core.Value.IValue
namespace Framework.Legacy.Core.Value
{
    public interface IValue
    {
        global::Framework.Legacy.Core.Value.IValue this[int index] { get; }
        global::Framework.Legacy.Core.Value.IValue this[string key] { get; }
        global::System.Collections.Generic.IEnumerable<string> Keys { get; }
        int Count { get; }
        bool IsNull { get; }
        bool AsBool();
        byte AsByte();
        short AsShort();
        int AsInt();
        long AsLong();
        float AsFloat();
        double AsDouble();
        string AsString();
        bool AsBool(bool defaultValue);
        byte AsByte(byte defaultValue);
        short AsShort(short defaultValue);
        int AsInt(int defaultValue);
        long AsLong(long defaultValue);
        float AsFloat(float defaultValue);
        double AsDouble(double defaultValue);
        string AsString(string defaultValue);
        byte[] AsByteArray();
        bool TryAsByteArray(out byte[] bytes);
        global::System.Collections.Generic.IEnumerable<global::Framework.Legacy.Core.Value.IValue> AsList();
        global::System.Collections.Generic.IEnumerable<global::Framework.Legacy.Core.Value.IValue> TryAsList();
        global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, global::Framework.Legacy.Core.Value.IValue>> AsDictionary();
        global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, global::Framework.Legacy.Core.Value.IValue>> TryAsDictionary();
        global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<global::Framework.Legacy.Core.Value.IValue, global::Framework.Legacy.Core.Value.IValue>> TryAsMap();
        global::Framework.Legacy.Core.Value.IValue TryGetNode(int index);
        global::Framework.Legacy.Core.Value.IValue TryGetNode(string key);
        bool TryGetValue(string key, out global::Framework.Legacy.Core.Value.IValue value);
        bool Contains(string key);
        void Write(global::Framework.Legacy.Core.Stream.IStream stream);
        bool Diff(global::Framework.Legacy.Core.Value.IValue newer, out global::Framework.Legacy.Core.Value.IValue diff);
        string ToString();
    }
}
