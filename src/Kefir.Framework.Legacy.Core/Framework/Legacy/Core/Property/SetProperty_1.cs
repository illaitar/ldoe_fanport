// PORTED_CLASS: Framework.Legacy.Core.Property.SetProperty`1
using System.Collections.Generic;

namespace Framework.Legacy.Core.Property
{
    public abstract class SetProperty<T> : CollectionProperty<HashSet<T>, T>
    {
        // PORTED_RVA: 0x7a8869c
        protected SetProperty(string id)
            : base(id, new HashSet<T>())
        {
        }
    }
}
