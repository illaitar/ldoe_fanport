// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationCanceledActionResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public abstract class LocationCanceledActionResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x6077bb8
        protected LocationCanceledActionResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6077bbc
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase cancelDescr = context.References.LocationActions["cancel_character_action"];
            CharacterStateActivateLocationAction cancelAction = new CharacterStateActivateLocationAction(
                (CharacterStateChangeLocationActionDescription)cancelDescr,
                context,
                owner,
                target);
            context.LocationModel.Actions.AddAction(cancelAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions[actionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }
    }
}
