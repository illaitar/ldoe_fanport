// PORTED_CLASS: Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.DragBoxObjects.Views
{
    public class DragBoxObjectViews : DebugDictionary<string, DragBoxObjectView>
    {
        // PORTED_RVA: 0x5dfcb50
        public DragBoxObjectViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new DragBoxObjectView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
