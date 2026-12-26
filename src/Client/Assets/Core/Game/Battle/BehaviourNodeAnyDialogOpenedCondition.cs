// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeAnyDialogOpenedCondition
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeAnyDialogOpenedCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a45980
        public BehaviourNodeAnyDialogOpenedCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
        }

        // PORTED_RVA: 0x4a45a04
        public bool Check(Player player)
        {
            return player.Context.ModelView.DialogsModel.IsAnyDialogOpened;
        }
    }
}
