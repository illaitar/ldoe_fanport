// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.TierViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class TierViewDescription
    {
        // PORTED_RVA: 0x4859018
        // PORTED_RVA: 0x4859020
        public string RequirementId { get; private set; }

        // PORTED_RVA: 0x4859028
        public TierViewDescription(IDictionary<string, object> descrNode)
        {
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
        }
    }
}
