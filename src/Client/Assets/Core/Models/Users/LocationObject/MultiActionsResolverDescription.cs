// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.MultiActionsResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class MultiActionsResolverDescription : LocationActionResolverDescription
    {
        private readonly IList<string> _actions;

        // PORTED_RVA: 0x607de28
        public MultiActionsResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _actions = descrNode.GetStringList("actions");
        }

        // PORTED_RVA: 0x607dea4
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            foreach (string actionId in _actions)
            {
                ResolveSingleAction(actionId, context, owner, target);
            }
        }

        // PORTED_RVA: 0x607e160
        private void ResolveSingleAction(string actionId, BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase descr = context.References.LocationActions[actionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x607e360
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return null;
        }
    }
}
