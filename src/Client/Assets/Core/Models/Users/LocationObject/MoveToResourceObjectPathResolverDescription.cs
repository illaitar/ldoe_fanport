// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.MoveToResourceObjectPathResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class MoveToResourceObjectPathResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607da40
        public MoveToResourceObjectPathResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607da44
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase pathDescr = context.References.LocationActions["set_use_target_path"];
            ILocationAction pathAction = FactoryManager.Factory.Build<ILocationAction>(pathDescr.Type, pathDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(pathAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase moveDescr = context.References.LocationActions[actionId];
            ILocationAction moveAction = FactoryManager.Factory.Build<ILocationAction>(moveDescr.Type, moveDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(moveAction);
        }

        // PORTED_RVA: 0x607dde8
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "move_path";
        }
    }
}
