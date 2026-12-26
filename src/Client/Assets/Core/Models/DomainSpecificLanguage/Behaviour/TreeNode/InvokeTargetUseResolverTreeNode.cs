// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeTargetUseResolverTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeTargetUseResolverTreeNode : BehaviourTreeNode<InvokeTargetUseResolverTreeNodeDescription>
    {
        // PORTED_RVA: 0x4695178
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            ILocationObject target = behaviourOwner.UseTarget.Item;
            if (target == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (player.References.LocationObjectDescriptions.TryGetValue(target.LocationObjectId, out LocationObjectDescription descr))
            {
                for (int i = 0; i < descr.UseResolverIds.Count; i++)
                {
                    string resolverId = descr.UseResolverIds[i];
                    if (_description.Resolvers.Contains(resolverId) &&
                        player.References.LocationActionResolversDescriptions.TryGetValue(resolverId, out ILocationActionResolver resolver) &&
                        resolver.Check(context, behaviourOwner, target, EmptyReasoner.Default))
                    {
                        resolver.Resolve(context, behaviourOwner, target);
                        return EBehaviourTreeNodeResult.RUNNING;
                    }
                }
            }

            return EBehaviourTreeNodeResult.FAIL;
        }

        // PORTED_RVA: 0x46954c0
        public InvokeTargetUseResolverTreeNode()
        {
        }
    }
}
