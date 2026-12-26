// PORTED_CLASS: Framework.Legacy.Core.Collection.IDictionaryCollection`1
namespace Framework.Legacy.Core.Collection
{
    public interface IDictionaryCollection<T>
    {
        global::System.Collections.Generic.IEnumerable<string> Keys { get; }
        T this[string key] { get; }
        bool Contains(string key);
        bool TryGetValue(string key, out T value);
    }
}
