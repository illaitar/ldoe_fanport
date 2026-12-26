// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.PutToBuildingBehaviourNodeConditionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class PutToBuildingBehaviourNodeConditionDescription : BehaviourNodeConditionDescription<AvailablePutTargetBehaviourNodeCondition>
    {
        private HashSet<string> _lootObjects;

        // PORTED_RVA: 0x46ba2d0
        public int Amount => _lootObjects.Count;

        // PORTED_RVA: 0x46c78b8
        public PutToBuildingBehaviourNodeConditionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _lootObjects = new HashSet<string>(descrNode.GetStringList("loot_objects"));
        }

        // PORTED_RVA: 0x46ba318
        public bool Contains(string lootObjectId)
        {
            return _lootObjects.Contains(lootObjectId);
        }
    }
}
