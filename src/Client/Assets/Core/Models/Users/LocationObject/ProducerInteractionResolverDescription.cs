// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.ProducerInteractionResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Users.LocationObject
{
    public class ProducerInteractionResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x607e55c
        public ProducerInteractionResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x607e560
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            ProducerInteractionOverrides overrides = context.Player.Context.ProducerManager?.InteractionOverrides;
            if (overrides == null || !overrides.TryGet(target, out ProducerInteractionOverrides.InteractionOverride interactionOverride))
            {
                return;
            }

            if (!context.References.LocationActions.TryGetValue(interactionOverride.ActionId, out LocationActionDescriptionBase descr))
            {
                return;
            }

            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            // PORTED_RVA: 0x607e914
            action.OnComplete += completed =>
            {
                if (completed is ProcessProxyLocationAction proxy && proxy.IsCanceled)
                {
                    return;
                }

                interactionOverride.Used?.Invoke();
            };
            context.LocationModel.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x607e8b0
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            ProducerInteractionOverrides overrides = context.Player.Context.ProducerManager?.InteractionOverrides;
            if (overrides != null && overrides.TryGet(target, out ProducerInteractionOverrides.InteractionOverride interactionOverride))
            {
                return interactionOverride.ActionId;
            }

            return null;
        }
    }
}
