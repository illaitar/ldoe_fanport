// PORTED_CLASS: Assets.Core.Models.Builder.Building.Views.StructureViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Builder.Building.Views
{
    public class StructureViews : DebugDictionary<string, StructureView>
    {
        // PORTED_RVA: 0x5efb3ac
        public StructureViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> kvp in node)
            {
                Add(kvp.Key, new StructureView(kvp.Key, (IDictionary<string, object>)kvp.Value));
            }
        }
    }
}
