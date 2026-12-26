// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverByselfTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverByselfTreeNode : InvokeResolverTreeNodeBase<InvokeResolverByselfTreeNodeDescription>
    {
        // PORTED_RVA: 0x4694c94
        protected override string GetResolverId()
        {
            return _description.Resolver;
        }

        // PORTED_RVA: 0x4694cac
        protected override ILocationObject GetTarget(CharacterModel behaviourOwner)
        {
            return behaviourOwner;
        }

        // PORTED_RVA: 0x4694cb4
        public InvokeResolverByselfTreeNode()
        {
        }
    }
}
