// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.UseTargetResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class UseTargetResolverDescription : LocationActionResolverDescription
    {
        private readonly bool _cancelAction;

        // PORTED_RVA: 0x6082030
        public UseTargetResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _cancelAction = descrNode.GetBool("cancel_action", true);
        }

        // PORTED_RVA: 0x6082890
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_target";
        }

        // PORTED_RVA: 0x60828d0
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (_cancelAction)
            {
                LocationActionDescriptionBase cancelDescr = context.References.LocationActions["cancel_character_action"];
                CharacterStateActivateLocationAction cancelAction = new CharacterStateActivateLocationAction(
                    (CharacterStateChangeLocationActionDescription)cancelDescr,
                    context,
                    owner,
                    target);
                context.LocationModel.Actions.AddAction(cancelAction);
            }

            LocationActionDescriptionBase pressedDescr = context.References.LocationActions.Get<LocationActionDescriptionBase>("activate_pressed_state");
            ILocationAction pressedAction = FactoryManager.Factory.Build<ILocationAction>(pressedDescr.Type, pressedDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(pressedAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.ControlActions.AddAction(action);
        }
    }
}
