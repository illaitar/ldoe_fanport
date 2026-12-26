// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeHighlightStructureStopActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeHighlightStructureStopActionDescription : BehaviourNodeActionDescription
    {
        // PORTED_RVA: 0x4a439f4
        public BehaviourNodeHighlightStructureStopActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4a439f8
        public override bool Do(Player player)
        {
            player.Context.ModelView.BuilderModeModelView.HideCurrentHighlight();
            return true;
        }
    }
}
