// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTriggerObjectViews
using System.Collections.Generic;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationTriggerObjectViews : global::Assets.Core.Models.Description.DebugDictionary<string, global::Assets.Core.Game.Battle.Location.Generation.LocationTriggerObjectView>
    {
        // PORTED_RVA: 0x4ad5d84
        public LocationTriggerObjectViews(global::System.Collections.Generic.IDictionary<string, object> node) : base(node.Count)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new LocationTriggerObjectView(pair.Key, (IDictionary<string, object>)pair.Value));
            }
        }
    }
}
