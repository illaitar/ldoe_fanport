// PORTED_CLASS: Assets.Core.Models.Horde.View.HordeViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Horde.View
{
    public class HordeViews : DebugDictionary<string, HordeView>
    {
        // PORTED_RVA: 0x5dc1fdc
        public HordeViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                Add(pair.Key, new HordeView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
