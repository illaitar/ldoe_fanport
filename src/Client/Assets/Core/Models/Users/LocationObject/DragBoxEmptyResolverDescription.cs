// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.DragBoxEmptyResolverDescription
using System.Collections.Generic;

namespace Assets.Core.Models.Users.LocationObject
{
    public class DragBoxEmptyResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607161c
        public DragBoxEmptyResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6071624
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            string stackId = context.Player.Character.DragBox.InventoryParts[0].Cells[0].Stack.Id;
            return context.References.DragBoxObjectViews[stackId].HysteresisZoneLocationActionId;
        }
    }
}
