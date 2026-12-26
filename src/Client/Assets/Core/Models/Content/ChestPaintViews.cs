// PORTED_CLASS: Assets.Core.Models.Content.ChestPaintViews
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.PaintPatterns.View;

namespace Assets.Core.Models.Content
{
    public class ChestPaintViews : DebugDictionary<string, ChestPaintView>
    {
        // PORTED_RVA: 0x5e33620
        public ChestPaintViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new ChestPaintView((IDictionary<string, object>)pair.Value));
            }
        }
    }
}
