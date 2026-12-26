// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RequirementElseTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RequirementElseTreeNode : WrappedBehaviourTreeNode<RequirementElseTreeNodeDescription>
    {
        private IBehaviourTreeNode _elseNode;

        // PORTED_RVA: 0x469dd2c
        protected override void OnInit()
        {
            _elseNode = _description.ElseNode.GetNode();
            _elseNode.Init(_behaviourContext);
            base.OnInit();
        }

        // PORTED_RVA: 0x469de90
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_description.Requirement.Check(behaviourOwner, behaviourOwner.Context.Arguments))
            {
                return base.Run(player, location, behaviourOwner, context);
            }

            return _elseNode.Run(player, location, behaviourOwner, context);
        }

        // PORTED_RVA: 0x469e050
        public RequirementElseTreeNode()
        {
        }
    }
}
