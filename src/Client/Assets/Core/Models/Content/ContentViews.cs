// PORTED_CLASS: Assets.Core.Models.Content.ContentViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Content
{
    public class ContentViews : DebugDictionary<string, ContentView>
    {
        // PORTED_RVA: 0x5e33c14
        public ContentViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new ContentView((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
