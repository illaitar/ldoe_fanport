// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTriggerObjectView
using Extensions;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationTriggerObjectView
    {
        // PORTED_RVA: 0x4ad5cc4
        // PORTED_RVA: 0x4ad5ccc
        public string Id { get; private set; }

        // PORTED_RVA: 0x4ad5cd4
        public string PrefabBundle { get; }

        // PORTED_RVA: 0x4ad5cdc
        public LocationTriggerObjectView(string id, global::System.Collections.Generic.IDictionary<string, object> node)
        {
            Id = id;
            PrefabBundle = node.GetString("prefab_bundle", "");
        }
    }
}
