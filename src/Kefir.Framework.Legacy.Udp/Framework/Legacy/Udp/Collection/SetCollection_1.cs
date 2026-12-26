// PORTED_CLASS: Framework.Legacy.Udp.Collection.SetCollection`1
using System.Collections.Generic;

namespace Framework.Legacy.Udp.Collection
{
    public class SetCollection<T> : ISetCollection<T>
    {
        private readonly ISet<T> _collection;

        // PORTED_RVA: 0x7a87698
        public SetCollection(ISet<T> collection)
        {
            _collection = collection;
        }

        // PORTED_RVA: 0x7a876c8
        public void Add(T peer)
        {
            _collection.Add(peer);
        }

        // PORTED_RVA: 0x7a87764
        public void Remove(T peer)
        {
            _collection.Remove(peer);
        }
    }
}
