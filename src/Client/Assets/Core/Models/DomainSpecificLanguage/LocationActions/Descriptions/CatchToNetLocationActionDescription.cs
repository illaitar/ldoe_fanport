// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CatchToNetLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CatchToNetLocationActionDescription : DelayLocationActionDescription
    {
        public string RandomId
        {
            // PORTED_RVA: 0x45d7bd0
            get;
        }

        public string CaughtStateId
        {
            // PORTED_RVA: 0x45d7bd8
            get;
        }

        public string ReleaseStateId
        {
            // PORTED_RVA: 0x45d7be0
            get;
        }

        public string DefeatedStateId
        {
            // PORTED_RVA: 0x45d7be8
            get;
        }

        public string NetStackTag
        {
            // PORTED_RVA: 0x45d7bf0
            get;
        }

        public string DragBoxId
        {
            // PORTED_RVA: 0x45d7bf8
            get;
        }

        public string RewardId
        {
            // PORTED_RVA: 0x45d7c00
            get;
        }

        // PORTED_RVA: 0x45d7c08
        public CatchToNetLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RandomId = descrNode.GetString("random_id", string.Empty);
            RewardId = descrNode.GetString("reward_id", string.Empty);
            CaughtStateId = descrNode.GetString("caught_state_id", string.Empty);
            ReleaseStateId = descrNode.GetString("release_state_id", string.Empty);
            DefeatedStateId = descrNode.GetString("defeated_state_id", string.Empty);
            NetStackTag = descrNode.GetString("net_stack_tag", string.Empty);
            DragBoxId = descrNode.GetString("drag_box_id", string.Empty);
        }
    }
}
