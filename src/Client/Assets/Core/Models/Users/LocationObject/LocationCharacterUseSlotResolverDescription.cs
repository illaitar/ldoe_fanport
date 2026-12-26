// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationCharacterUseSlotResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;

namespace Assets.Core.Models.Users.LocationObject
{
    public abstract class LocationCharacterUseSlotResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x60770e4
        protected LocationCharacterUseSlotResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        protected abstract string GetUseActionId(BattleContext context, ILocationObject owner, ILocationObject target);

        // PORTED_RVA: 0x6077eb4
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            LocationActionDescriptionBase cancelDescr = context.References.LocationActions["cancel_character_action"];
            CharacterStateActivateLocationAction cancelAction = new CharacterStateActivateLocationAction(
                (CharacterStateChangeLocationActionDescription)cancelDescr,
                context,
                owner,
                target);
            context.LocationModel.Actions.AddAction(cancelAction);

            string useActionId = GetUseActionId(context, owner, target);
            LocationActionDescriptionBase useDescr = context.References.LocationActions[useActionId];
            ILocationAction useAction = FactoryManager.Factory.Build<ILocationAction>(useDescr.Type, useDescr, context, owner, target);
            context.LocationModel.Actions.AddAction(useAction);

            string actionId = GetActionId(context, owner, target);
            LocationActionDescriptionBase descr = context.References.LocationActions[actionId];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }
    }
}
