// PORTED_CLASS: Assets.Core.Models.Avatar.View.DeathAnimationViews
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Avatar.View
{
    public class DeathAnimationViews : DebugDictionary<string, DeathAnimationView>
    {
        // PORTED_RVA: 0x5f408ec
        public DeathAnimationViews(IDictionary<string, object> node)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new DeathAnimationView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
