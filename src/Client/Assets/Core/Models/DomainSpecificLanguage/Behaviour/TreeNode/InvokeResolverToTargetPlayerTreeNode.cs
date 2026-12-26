// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.InvokeResolverToTargetPlayerTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class InvokeResolverToTargetPlayerTreeNode : InvokeResolverTreeNodeBase<InvokeResolverToTargetPlayerTreeNodeDescription>
    {
        // PORTED_RVA: 0x4694ed8
        protected override string GetResolverId()
        {
            return _description.Resolver;
        }

        // PORTED_RVA: 0x4694ef0
        protected override ILocationObject GetTarget(CharacterModel behaviourOwner)
        {
            return behaviourOwner.Context.Player.Character;
        }

        // PORTED_RVA: 0x4694f1c
        public InvokeResolverToTargetPlayerTreeNode()
        {
        }
    }
}
