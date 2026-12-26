// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeDespawnPrefabActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeDespawnPrefabActionDescription : BehaviourNodeActionDescription
    {
        // PORTED_RVA: 0x4a4331c
        public BehaviourNodeDespawnPrefabActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4a43320
        public override bool Do(Player player)
        {
            player.Context.ModelView.SpawnPrefabHighlightTipModelView.HideCurrentHighlight();
            return true;
        }
    }
}
