// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DynamicResourceTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public sealed class DynamicResourceTreeNode : BehaviourTreeNode<DynamicResourceTreeNodeDescription>
    {
        // PORTED_RVA: 0x4688500
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            DynamicResource resource = (DynamicResource)behaviourOwner.Stats[_description.DynamicResource];
            if (_description.TargetOperation == DynamicResourceTreeNodeDescription.Operation.Replace)
            {
                resource.RestoreModifiers();
                resource.AddModifier(_description.DynamicResourceModifier);
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            resource.RestoreModifiers();
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46886b0
        public DynamicResourceTreeNode()
        {
        }
    }
}
