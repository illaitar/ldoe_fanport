// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.AnimateBikeRideIncomingLocationActionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class AnimateBikeRideIncomingLocationActionDescription : LocationActionDescriptionBase
    {
        public string StartMoveActionId
        {
            // PORTED_RVA: 0x45d6180
            get;
        }

        // PORTED_RVA: 0x45d6188
        public AnimateBikeRideIncomingLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartMoveActionId = descrNode.GetString("start_move_action_id", string.Empty);
        }
    }
}
