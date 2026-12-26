// PORTED_CLASS: Framework.Legacy.Core.DescriptionReader.IDescriptionReader
namespace Framework.Legacy.Core.DescriptionReader
{
    public interface IDescriptionReader
    {
        string Id { get; }
        global::System.Collections.Generic.IEnumerable<string> Keys { get; }
        bool IsNull { get; }
        bool AsBool();
        byte AsByte();
        int AsInt();
        long AsLong();
        float AsFloat();
        string AsString();
        bool AsBool(bool defaultValue);
        short AsShort(short defaultValue);
        int AsInt(int defaultValue);
        long AsLong(long defaultValue);
        float AsFloat(float defaultValue);
        string AsString(string defaultValue);
        global::System.Collections.Generic.IList<short> AsShortList();
        global::System.Collections.Generic.IList<int> AsIntList();
        global::System.Collections.Generic.IList<long> AsLongList();
        global::System.Collections.Generic.IList<float> AsFloatList();
        global::System.Collections.Generic.IList<string> AsStringList();
        global::System.Collections.Generic.IList<int> TryAsIntList();
        global::System.Collections.Generic.IList<long> TryAsLongList();
        global::System.Collections.Generic.IList<float> TryAsFloatList();
        global::System.Collections.Generic.IList<string> TryAsStringList();
        global::System.Collections.Generic.IList<global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> AsNodeList();
        global::System.Collections.Generic.IList<global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader> TryAsNodeList();
        global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader GetNode(string key);
        global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader TryGetNode(string key);
        bool TryGetNode(string key, out global::Framework.Legacy.Core.DescriptionReader.IDescriptionReader value);
        T AsItem<T>(string reference) where T : class;
        T TryAsItem<T>(string reference) where T : class;
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<T> AsCollection<T>(string reference) where T : class;
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<T> TryAsCollection<T>(string reference) where T : class;
        T Build<T>() where T : class;
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<T> BuildArray<T>() where T : class;
        global::Framework.Legacy.Core.Collection.IReadOnlyCollection<T> BuildDictionary<T>() where T : class;
        bool Contains(string key);
    }
}
