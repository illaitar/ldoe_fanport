// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.EmptyAttackResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class EmptyAttackResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x6074958
        public EmptyAttackResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6074a18
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase cancelDescr = context.References.LocationActions["cancel_character_action"];
            CharacterStateActivateLocationAction cancelAction = new CharacterStateActivateLocationAction(
                (CharacterStateChangeLocationActionDescription)cancelDescr,
                context,
                owner,
                target);
            context.LocationModel.Actions.AddAction(cancelAction);

            LocationActionDescriptionBase activateDescr = context.References.LocationActions.Get<LocationActionDescriptionBase>("activate_attack_pressed_state");
            ILocationAction activateAction = FactoryManager.Factory.Build<ILocationAction>(activateDescr.Type, activateDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(activateAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.ControlActions.AddAction(action);
        }

        // PORTED_RVA: 0x6074eac
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "empty_attack";
        }
    }
}
