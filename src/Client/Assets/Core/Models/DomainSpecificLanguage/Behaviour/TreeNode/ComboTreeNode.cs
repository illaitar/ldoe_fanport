// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ComboTreeNode
namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ComboTreeNode : ComboTreeNodeBase<ComboTreeNodeDescription>
    {
        // PORTED_RVA: 0x4682394
        public ComboTreeNode()
        {
        }

        // PORTED_RVA: 0x46822d8
        protected override bool ThereIsWeaponByIndex(int currentActionIndex)
        {
            return currentActionIndex < _description.WeaponIds.Count;
        }

        // PORTED_RVA: 0x4682334
        protected override string GetWeaponIdByIndex(int currentActionIndex)
        {
            return _description.WeaponIds[currentActionIndex];
        }
    }
}
