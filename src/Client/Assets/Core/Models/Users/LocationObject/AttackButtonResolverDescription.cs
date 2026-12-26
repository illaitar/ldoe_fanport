// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.AttackButtonResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class AttackButtonResolverDescription : LocationActionResolverDescription
    {
        private readonly bool _cancelAction;

        // PORTED_RVA: 0x606f478
        public AttackButtonResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _cancelAction = descrNode.GetBool("cancel_action", true);
        }

        // PORTED_RVA: 0x606f4f8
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

            LocationActionDescriptionBase activateDescr = context.References.LocationActions.Get<LocationActionDescriptionBase>("activate_attack_pressed_state");
            ILocationAction activateAction = FactoryManager.Factory.Build<ILocationAction>(activateDescr.Type, activateDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(activateAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions.Get<LocationActionDescriptionBase>(actionId);
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.ControlActions.AddAction(action);
        }

        // PORTED_RVA: 0x606f99c
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "attack";
        }
    }
}
