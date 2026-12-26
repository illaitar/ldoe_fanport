// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GridBreachMovePathLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GridBreachMovePathLocationAction : AIMovePathLocationAction
    {
        // PORTED_RVA: 0x4563314
        public GridBreachMovePathLocationAction(MovePathLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target, float speedModifier, bool adjustSpeed, bool strictConfirm)
            : base(description, context, owner, target, speedModifier, adjustSpeed, strictConfirm)
        {
        }

        // PORTED_RVA: 0x4563334
        public override void Update(double deltaTime)
        {
            if (Character.CurrentTargetBuilding != null)
            {
                Complete();
                return;
            }

            base.Update(deltaTime);
        }

        // PORTED_RVA: 0x45633b8
        public void Stop()
        {
            Complete();
        }
    }
}
