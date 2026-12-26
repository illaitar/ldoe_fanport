// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodePlayerStateCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodePlayerStateCondition : TypedDescription, IBehaviourConditionDescription
    {
        public string StateId;

        // PORTED_RVA: 0x4a47874
        public BehaviourNodePlayerStateCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            StateId = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x4a47938
        public bool Check(Player player)
        {
            return player.CheckStateTrigger(StateId);
        }
    }
}
