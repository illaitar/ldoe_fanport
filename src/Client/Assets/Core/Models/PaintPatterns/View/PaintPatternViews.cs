// PORTED_CLASS: Assets.Core.Models.PaintPatterns.View.PaintPatternViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.PaintPatterns.View
{
    public class PaintPatternViews : DebugDictionary<string, PaintPatternView>
    {
        // PORTED_RVA: 0x5e36194
        public PaintPatternViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> kvp in node)
            {
                Add(kvp.Key, new PaintPatternView((IDictionary<string, object>)kvp.Value));
            }
        }
    }
}
