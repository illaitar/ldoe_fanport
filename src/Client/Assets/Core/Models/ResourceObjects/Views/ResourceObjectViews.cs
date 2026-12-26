// PORTED_CLASS: Assets.Core.Models.ResourceObjects.Views.ResourceObjectViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.ResourceObjects.Views
{
    public class ResourceObjectViews : DebugDictionary<string, ResourceObjectView>
    {
        // PORTED_RVA: 0x5c432d0
        public ResourceObjectViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new ResourceObjectView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
