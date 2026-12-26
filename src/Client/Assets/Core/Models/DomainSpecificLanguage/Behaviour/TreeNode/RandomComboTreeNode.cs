// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RandomComboTreeNode
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RandomComboTreeNode : ComboTreeNodeBase<RandomComboTreeNodeDescription>
    {
        // PORTED_RVA: 0x469bf20
        protected override bool ThereIsWeaponByIndex(int currentActionIndex)
        {
            return currentActionIndex < _description.Count;
        }

        // PORTED_RVA: 0x469bf40
        protected override string GetWeaponIdByIndex(int currentActionIndex)
        {
            return _description.WeaponIds[Random.Range(0, _description.WeaponIds.Count)];
        }

        // PORTED_RVA: 0x469bfbc
        public RandomComboTreeNode()
        {
        }
    }
}
