// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeHighlightUIStopActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeHighlightUIStopActionDescription : BehaviourNodeActionDescription
    {
        // PORTED_RVA: 0x4a446e0
        public BehaviourNodeHighlightUIStopActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4a446e4
        public override bool Do(Player player)
        {
            player.Context.ModelView.UIHighlightTipModelView.HideCurrentHighlight();
            return true;
        }
    }
}
