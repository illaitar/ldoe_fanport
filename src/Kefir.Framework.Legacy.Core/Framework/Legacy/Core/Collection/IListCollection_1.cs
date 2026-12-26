// PORTED_CLASS: Framework.Legacy.Core.Collection.IListCollection`1
namespace Framework.Legacy.Core.Collection
{
    public interface IListCollection<T>
    {
        int Count { get; }
        T this[int index] { get; }
    }
}
