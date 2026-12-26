// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public abstract class BehaviourNodeActionDescription : TypedDescription, IBehaviourActionDescription
    {
        // PORTED_RVA: 0x4a4324c
        public bool IsRepeat { get; set; }

        // PORTED_RVA: 0x4a4325c
        protected BehaviourNodeActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            IsRepeat = descrNode.GetBool("repeat", false);
        }

        public abstract bool Do(Player player);
    }
}
