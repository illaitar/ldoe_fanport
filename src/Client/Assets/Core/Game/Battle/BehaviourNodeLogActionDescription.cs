// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeLogActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeLogActionDescription : BehaviourNodeActionDescription
    {
        public string Message;

        // PORTED_RVA: 0x4a4471c
        public BehaviourNodeLogActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Message = descrNode.GetString("message", "");
        }

        // PORTED_RVA: 0x4a447a8
        public override bool Do(Player player)
        {
            return true;
        }
    }
}
