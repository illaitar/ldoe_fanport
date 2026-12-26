// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapSiegeViewDescription
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models
{
    public class GlobalMapSiegeViewDescription
    {
        // PORTED_RVA: 0x4846978
        public string Event { get; }

        // PORTED_RVA: 0x4846980
        public string Location { get; }

        // PORTED_RVA: 0x4846988
        public string Resource { get; }

        // PORTED_RVA: 0x4846990
        public GlobalMapSiegeViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            Event = descrNode.GetString("event", "");
            Location = descrNode.GetString("location", "");
            Resource = descrNode.GetString("resource", "");
        }
    }
}
