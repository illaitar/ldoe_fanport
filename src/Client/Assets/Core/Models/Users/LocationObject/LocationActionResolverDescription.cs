// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationActionResolverDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users.LocationObjectChecker;
using Assets.Core.Models.Users.Reasoner;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public abstract class LocationActionResolverDescription : TypedDescription, ILocationActionResolver, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<string> _checkers;
        protected readonly bool _repeatable;
        private const string DeactivatePressedStateActionId = "deactivate_pressed_state";

        // PORTED_RVA: 0x607495c
        protected LocationActionResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _checkers = descrNode.GetStringList("checkers");
            _repeatable = descrNode.GetBool("repeatable", false);
        }

        // PORTED_RVA: 0x607754c
        public bool Check(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            Descriptions<ILocationObjectChecker> checkers = context.References.LocationObjectCheckers;
            foreach (string checkerId in _checkers)
            {
                if (!checkers.TryGetValue(checkerId, out ILocationObjectChecker checker))
                {
                    return false;
                }

                if (!checker.Check(context, owner, target, reasoner))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x6077794
        public virtual void Resolve(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (!_repeatable)
            {
                SetUnpressed(context, owner, target);
            }

            ResolveAction(context, owner, target);
        }

        // PORTED_RVA: 0x6077854
        protected virtual void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            AddActionToLocation(GetActionId(context, owner, target), context, owner, target);
        }

        // PORTED_RVA: 0x60777f4
        protected void SetUnpressed(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            AddActionToLocation(DeactivatePressedStateActionId, context, owner, target);
        }

        // PORTED_RVA: 0x6077890
        protected void AddActionToLocation(string actionId, BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (!context.References.LocationActions.TryGetValue(actionId, out LocationActionDescriptionBase descr))
            {
                return;
            }

            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, context, owner, target);
            context.LocationModel.Actions.AddAction(action);
        }

        protected abstract string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target);
    }
}
