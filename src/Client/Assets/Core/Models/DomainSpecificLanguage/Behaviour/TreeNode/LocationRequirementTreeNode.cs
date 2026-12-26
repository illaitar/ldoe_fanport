// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LocationRequirementTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LocationRequirementTreeNode : WrappedBehaviourTreeNode<LocationRequirementTreeNodeDescription>
    {
        private Arguments.Arguments _arguments;

        // PORTED_RVA: 0x4695b44
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_arguments == null)
            {
                _arguments = new Arguments.Arguments();
                _arguments.AddEntity("player", player);
                _arguments.AddEntity("location", location);
                _arguments.AddEntity("character", behaviourOwner);
            }

            if (!_description.Requirement.Check(location, _arguments))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            return Node.Run(player, location, behaviourOwner, context);
        }

        // PORTED_RVA: 0x4695d38
        protected override void OnDispose()
        {
            base.OnDispose();
            _arguments = null;
        }

        // PORTED_RVA: 0x4695d90
        public LocationRequirementTreeNode()
        {
        }
    }
}
