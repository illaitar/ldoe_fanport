// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PushCharacterLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PushCharacterLocationActionDescription : LocationActionDescriptionBase
    {
        public string CurveName
        {
            // PORTED_RVA: 0x45e1770
            get;
            // PORTED_RVA: 0x45e1778
            private set;
        }

        public double Duration
        {
            // PORTED_RVA: 0x45e1780
            get;
            // PORTED_RVA: 0x45e1788
            private set;
        }

        public double DistanceMultiplier
        {
            // PORTED_RVA: 0x45e1790
            get;
            // PORTED_RVA: 0x45e1798
            private set;
        }

        public string StunActionId
        {
            // PORTED_RVA: 0x45e17a0
            get;
            // PORTED_RVA: 0x45e17a8
            private set;
        }

        // PORTED_RVA: 0x45e17b0
        public PushCharacterLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CurveName = descrNode.GetString("curve_name", string.Empty);
            Duration = descrNode.GetDouble("duration");
            DistanceMultiplier = descrNode.GetDouble("distance_multiplier");
            StunActionId = descrNode.GetString("stun_action_id", string.Empty);
        }
    }
}
