// PORTED_CLASS: Assets.Core.Models.DeepLink.ActionDeepLink
using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DeepLink
{
    public class ActionDeepLink : DeepLink
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x5e1fc20
        public ActionDeepLink(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _actionId = descrNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x5e1fd68
        public override void Invoke(BattleContext context)
        {
            context.References.Actions[_actionId].Make(context.Player, GetArgumennts(context));
        }

        // PORTED_RVA: 0x5e1ff40
        public override bool Check(BattleContext context)
        {
            IActionDescription action = context.References.Actions[_actionId];
            if (!base.Check(context))
            {
                return false;
            }
            return action.Check(context.Player, GetArgumennts(context));
        }
    }
}
