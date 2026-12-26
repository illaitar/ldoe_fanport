// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.WrappedBehaviourTreeNode`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class WrappedBehaviourTreeNode<T> : BehaviourTreeNode<T> where T : class, IBehaviourTreeNodeWrapper
    {
        protected IBehaviourTreeNode Node;

        // PORTED_RVA: 0x810ebb0
        protected override void OnInit()
        {
            Node = _description.Node.GetNode();
            Node.Init(_behaviourContext);
        }

        // PORTED_RVA: 0x810ed54
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            return Node.Run(player, location, behaviourOwner, context);
        }

        // PORTED_RVA: 0x810ee28
        protected override void OnDispose()
        {
            Node.Dispose();
            _description.Node.ReleaseNode(Node);
        }

        // PORTED_RVA: 0x810efc0
        protected WrappedBehaviourTreeNode()
        {
        }
    }
}
