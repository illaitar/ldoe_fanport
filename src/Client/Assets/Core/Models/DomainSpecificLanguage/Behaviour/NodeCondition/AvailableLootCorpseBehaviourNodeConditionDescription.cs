// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.AvailableLootCorpseBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class AvailableLootCorpseBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<AvailableLootCorpseBehaviourNodeCondition>
    {
        public readonly bool _include;
        public readonly HashSet<string> _avatars;

        // PORTED_RVA: 0x46b94e4
        public double Radius { get; }

        // PORTED_RVA: 0x46b94ec
        public HashSet<string> Inventories { get; }

        // PORTED_RVA: 0x46b94f4
        public AvailableLootCorpseBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Radius = descrNode.GetDouble("radius", 0.0);
            Inventories = descrNode.GetHashSetString("inventories");
            _include = descrNode.GetBool("include", false);
            _avatars = descrNode.GetHashSetString("avatars");
        }

        // PORTED_RVA: 0x46b8ca8
        public bool CheckAvatar(string avatarId)
        {
            return _include == _avatars.Contains(avatarId);
        }
    }
}
