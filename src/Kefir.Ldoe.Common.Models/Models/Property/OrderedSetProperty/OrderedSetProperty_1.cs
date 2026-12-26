// PORTED_CLASS: Models.Property.OrderedSetProperty.OrderedSetProperty`1
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Models.Collection;

namespace Models.Property.OrderedSetProperty
{
    public abstract class OrderedSetProperty<T> : CollectionProperty<OrderedSet<T>, T>, IProperty, IIdentified, ICollection<T>, IEnumerable<T>, IEnumerable, IOrderedEnumerable<T>
    {
        // PORTED_RVA: 0x76e66a0
        public T First => _collection.First;

        // PORTED_RVA: 0x76e6620
        protected OrderedSetProperty(string id)
            : base(id, new OrderedSet<T>())
        {
        }
    }
}
