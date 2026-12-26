// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.MoveToPointResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class MoveToPointResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607d658
        public MoveToPointResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607d65c
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase pathDescr = context.References.LocationActions["set_point_path"];
            ILocationAction pathAction = FactoryManager.Factory.Build<ILocationAction>(pathDescr.Type, pathDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(pathAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase moveDescr = context.References.LocationActions[actionId];
            ILocationAction moveAction = FactoryManager.Factory.Build<ILocationAction>(moveDescr.Type, moveDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(moveAction);
        }

        // PORTED_RVA: 0x607da00
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "move_path";
        }
    }
}
