// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UseObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UseObjectLocationAction : ObjectLocationActionBase
    {
        // PORTED_RVA: 0x45c7154
        public UseObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45c715c
        protected override bool Interact()
        {
            ILocationObject target = GetTarget();
            if (target == null || !target.CallUse(_owner))
            {
                return false;
            }
            _context.ManagerModelView?.GameEventsManager?.TriggerEvent(new LocationObjectInteractedEventData(target.LocationObjectId, "use"));
            return true;
        }

        // PORTED_RVA: 0x45c7304
        protected override string GetActionStateId()
        {
            return "using";
        }

        // PORTED_RVA: 0x45c7344
        protected override string GetPressedStateId()
        {
            return "pressed";
        }

        // PORTED_RVA: 0x45c7384
        protected override bool CheckNeedToMove()
        {
            ILocationObject target = GetTarget();
            LocationObjectDescription locationObjectDescr = _context.References.LocationObjectDescriptions[target.LocationObjectId];
            return _context.References.LocationObjectCheckers[locationObjectDescr.DistanceChecker].Check(_context, _owner, target, _reasoner);
        }
    }
}
