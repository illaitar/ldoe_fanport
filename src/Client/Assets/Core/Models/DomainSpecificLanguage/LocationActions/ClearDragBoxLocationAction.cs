// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ClearDragBoxLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ClearDragBoxLocationAction : DelayLocationAction<DelayLocationActionDescription>
    {
        // PORTED_RVA: 0x4540b58
        public ClearDragBoxLocationAction(DelayLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x4540bc8
        protected override void OnDelayComplete()
        {
            base.OnDelayComplete();
            _character.Inventories.InventoryParts[0].Cells[0].Clear();
        }
    }
}
