// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.RoomIsSealedNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class RoomIsSealedNodeConditionDescription : BehaviourNodeConditionDescription<RoomIsSealedNodeCondition>
    {
        private const string _defaultPointId = "home";

        // PORTED_RVA: 0x46c7bf4
        public string PointId { get; }

        // PORTED_RVA: 0x46c7bfc
        public RoomIsSealedNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PointId = descrNode.GetString("point_id", _defaultPointId);
        }
    }
}
