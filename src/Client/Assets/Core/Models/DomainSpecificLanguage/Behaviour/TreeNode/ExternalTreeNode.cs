// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ExternalTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ExternalTreeNode : BehaviourTreeNode<ExternalTreeNodeDescription>
    {
        private IBehaviourTreeNode _node;

        // PORTED_RVA: 0x4689788
        protected override void OnInit()
        {
            _node = References.Instance.BehaviourTreeNodes[_description.Node].BehaviourTreeNodeDescription.GetNode();
            _node.Init(_behaviourContext);
        }

        // PORTED_RVA: 0x46899ec
        public override void Skip()
        {
            _node.Skip();
        }

        // PORTED_RVA: 0x4689a90
        public override void UnSkip()
        {
            _node.UnSkip();
        }

        // PORTED_RVA: 0x4689b34
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            return _node.Run(player, location, behaviourOwner, context);
        }

        // PORTED_RVA: 0x4689c08
        protected override void OnDispose()
        {
            IBehaviourTreeNodeDescription descr = References.Instance.BehaviourTreeNodes[_description.Node].BehaviourTreeNodeDescription;
            _node.Dispose();
            descr.ReleaseNode(_node);
        }

        // PORTED_RVA: 0x4689e60
        public ExternalTreeNode()
        {
        }
    }
}
