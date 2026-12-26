// PORTED_CLASS: Framework.Legacy.Udp.Collection.ISetCollection`1
namespace Framework.Legacy.Udp.Collection
{
    public interface ISetCollection<in T>
    {
        void Add(T peer);
        void Remove(T peer);
    }
}
