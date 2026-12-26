// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CounterBehaviourTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CounterBehaviourTreeNode : WrappedBehaviourTreeNode<CounterBehaviourTreeNodeDescription>
    {
        private int _counted;

        // PORTED_RVA: 0x4683a5c
        public CounterBehaviourTreeNode()
        {
        }

        // PORTED_RVA: 0x4683958
        protected override void OnInit()
        {
            base.OnInit();
            _counted = 0;
        }

        // PORTED_RVA: 0x46839a8
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_counted >= _description.Count)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            _counted++;
            return Node.Run(player, location, behaviourOwner, context);
        }
    }
}
