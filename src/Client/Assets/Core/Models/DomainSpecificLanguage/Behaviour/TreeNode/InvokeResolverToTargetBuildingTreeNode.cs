// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverToTargetBuildingTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverToTargetBuildingTreeNode : InvokeResolverTreeNodeBase<InvokeResolverToTargetBuildingTreeNodeDescription>
    {
        // PORTED_RVA: 0x4694db0
        protected override string GetResolverId()
        {
            return _description.Resolver;
        }

        // PORTED_RVA: 0x4694dc8
        protected override ILocationObject GetTarget(CharacterModel behaviourOwner)
        {
            return behaviourOwner.CurrentTargetBuilding;
        }

        // PORTED_RVA: 0x4694ddc
        public InvokeResolverToTargetBuildingTreeNode()
        {
        }
    }
}
