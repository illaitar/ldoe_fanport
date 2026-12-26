// PORTED_CLASS: Assets.Core.Models.Builder.Building.Views.CollectionViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Builder.Building.Views
{
    public class CollectionViews : DebugDictionary<string, CollectionView>
    {
        // PORTED_RVA: 0x5ef8fb0
        public CollectionViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> kvp in node)
            {
                Add(kvp.Key, new CollectionView(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }
        }
    }
}
