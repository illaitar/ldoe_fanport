// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverTreeNode : InvokeResolverTreeNodeBase<InvokeResolverTreeNodeDescription>
    {
        // PORTED_RVA: 0x4695018
        protected override string GetResolverId()
        {
            return _description.Resolver;
        }

        // PORTED_RVA: 0x4695030
        protected override ILocationObject GetTarget(CharacterModel behaviourOwner)
        {
            return behaviourOwner.UseTarget.Item;
        }

        // PORTED_RVA: 0x469507c
        public InvokeResolverTreeNode()
        {
        }
    }
}
