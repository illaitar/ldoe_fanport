// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PlayerLeaveLocationAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PlayerLeaveLocationAction : LocationObjectAction<PlayerLeaveLocationActionDescription>
    {
        // PORTED_RVA: 0x458cd54
        public PlayerLeaveLocationAction(PlayerLeaveLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x458cdcc
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x458cdd0
        protected override void OnStart()
        {
            Complete();
            LeaveLocationToGlobalMap();
        }

        // PORTED_RVA: 0x458ce20
        private void LeaveLocationToGlobalMap()
        {
            _context.LocationModel.StopOnLeave();
            _context.Player.GlobalMapMovement.SetToGlobalMap();
        }

        // PORTED_RVA: 0x458ce68
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x458ce6c
        protected override void Disposed()
        {
        }
    }
}
