// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverTreeNodeBase`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class InvokeResolverTreeNodeBase<T> : BehaviourTreeNode<T> where T : class, IBehaviourTreeNodeDescription
    {
        // PORTED_RVA: 0x6df97c4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            ILocationActionResolver resolver = player.References.LocationActionResolversDescriptions[GetResolverId()];
            ILocationObject target = GetTarget(behaviourOwner);
            if (target == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (resolver.Check(context, behaviourOwner, target, EmptyReasoner.Default))
            {
                resolver.Resolve(context, behaviourOwner, target);
                return EBehaviourTreeNodeResult.RUNNING;
            }

            return EBehaviourTreeNodeResult.FAIL;
        }

        protected abstract string GetResolverId();

        protected abstract ILocationObject GetTarget(CharacterModel behaviourOwner);

        // PORTED_RVA: 0x6df99a8
        protected InvokeResolverTreeNodeBase()
        {
        }
    }
}
