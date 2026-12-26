// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.SimpleCancellingResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class SimpleCancellingResolverDescription : SimpleResolverDescription
    {
        // PORTED_RVA: 0x607f8d0
        public SimpleCancellingResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607f970
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (!_repeatable)
            {
                SetUnpressed(context, owner, target);
            }

            LocationActionDescriptionBase cancelDescr = context.References.LocationActions.Get<LocationActionDescriptionBase>("cancel_character_action");
            ILocationAction cancelAction = FactoryManager.Factory.Build<ILocationAction>(cancelDescr.Type, cancelDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(cancelAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }
    }
}
