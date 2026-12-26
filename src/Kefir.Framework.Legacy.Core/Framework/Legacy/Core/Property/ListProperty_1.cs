// PORTED_CLASS: Framework.Legacy.Core.Property.ListProperty`1
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;

namespace Framework.Legacy.Core.Property
{
    public abstract class ListProperty<T> : CollectionProperty<List<T>, T>, IProperty, IIdentified, ICollection<T>, IEnumerable<T>, IEnumerable, IList<T>
    {
        public T this[int index]
        {
            // PORTED_RVA: 0x6f3cfd8
            get => _collection[index];
            // PORTED_RVA: 0x6f3cff8
            set
            {
                _collection[index] = value;
                MarkChanges();
            }
        }

        // PORTED_RVA: 0x6f3cec8
        protected ListProperty(string id)
            : base(id, new List<T>())
        {
        }

        // PORTED_RVA: 0x6f3cf48
        public int IndexOf(T item)
        {
            return _collection.IndexOf(item);
        }

        // PORTED_RVA: 0x6f3cf6c
        public void Insert(int index, T item)
        {
            _collection.Insert(index, item);
            MarkChanges();
        }

        // PORTED_RVA: 0x6f3cfa4
        public void RemoveAt(int index)
        {
            _collection.RemoveAt(index);
            MarkChanges();
        }
    }
}
