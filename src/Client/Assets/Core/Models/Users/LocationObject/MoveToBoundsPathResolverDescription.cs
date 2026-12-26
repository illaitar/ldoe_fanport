// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.MoveToBoundsPathResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class MoveToBoundsPathResolverDescription : LocationActionResolverDescription
    {
        private readonly string _action;

        // PORTED_RVA: 0x607d1ec
        public MoveToBoundsPathResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _action = descrNode.GetString("action", "bounds_path");
        }

        // PORTED_RVA: 0x607d288
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase pathDescr = context.References.LocationActions[_action];
            ILocationAction pathAction = FactoryManager.Factory.Build<ILocationAction>(pathDescr.Type, pathDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(pathAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase moveDescr = context.References.LocationActions[actionId];
            ILocationAction moveAction = FactoryManager.Factory.Build<ILocationAction>(moveDescr.Type, moveDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(moveAction);
        }

        // PORTED_RVA: 0x607d618
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "move_path";
        }
    }
}
