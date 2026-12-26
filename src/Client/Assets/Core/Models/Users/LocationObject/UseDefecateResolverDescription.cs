// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.UseDefecateResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class UseDefecateResolverDescription : UseTargetResolverDescription
    {
        // PORTED_RVA: 0x608202c
        public UseDefecateResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60820ac
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase cancelDescr = context.References.LocationActions["cancel_character_action"];
            ILocationAction cancelAction = FactoryManager.Factory.Build<ILocationAction>(cancelDescr.Type, cancelDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(cancelAction);

            LocationActionDescriptionBase disableDescr = context.References.LocationActions["disable_actions"];
            ILocationAction disableAction = FactoryManager.Factory.Build<ILocationAction>(disableDescr.Type, disableDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(disableAction);

            LocationActionDescriptionBase pressedDescr = context.References.LocationActions.Get<LocationActionDescriptionBase>("activate_pressed_state");
            ILocationAction pressedAction = FactoryManager.Factory.Build<ILocationAction>(pressedDescr.Type, pressedDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(pressedAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x608276c
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "defecate";
        }
    }
}
