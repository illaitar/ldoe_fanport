// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.TiersViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class TiersViewDescription
    {
        // PORTED_RVA: 0x48590b4
        // PORTED_RVA: 0x48590bc
        public Dictionary<string, TierViewDescription> Tiers { get; private set; }

        // PORTED_RVA: 0x4858018
        public TiersViewDescription(IDictionary<string, object> descrNode)
        {
            Tiers = new Dictionary<string, TierViewDescription>();
            foreach (KeyValuePair<string, object> item in descrNode)
            {
                Tiers[item.Key] = new TierViewDescription(descrNode.GetNode(item.Key));
            }
        }
    }
}
