// PORTED_CLASS: Framework.Legacy.Core.Collection.IReadOnlyCollection`1
namespace Framework.Legacy.Core.Collection
{
    public interface IReadOnlyCollection<T> : global::System.Collections.Generic.IEnumerable<T>, global::System.Collections.IEnumerable, global::Framework.Legacy.Core.Collection.IDictionaryCollection<T>, global::Framework.Legacy.Core.Collection.IListCollection<T>, global::Framework.Legacy.Core.Collection.IIndexedCollection
    {
        TResult Get<TResult>(string key) where TResult : T;
        bool TryGetValue(int index, out T value);
    }
}
