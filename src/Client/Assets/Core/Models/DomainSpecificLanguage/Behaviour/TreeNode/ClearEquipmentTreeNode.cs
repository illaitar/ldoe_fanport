// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearEquipmentTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearEquipmentTreeNode : BehaviourTreeNode<ClearEquipmentTreeNodeDescription>
    {
        // PORTED_RVA: 0x4681d70
        public ClearEquipmentTreeNode()
        {
        }

        // PORTED_RVA: 0x46819bc
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            foreach (int cellIndex in _description.Cells)
            {
                IInventoryCell cell = behaviourOwner.Equip.InventoryParts[0].Cells[cellIndex];
                if (!cell.IsEmpty())
                {
                    cell.Clear();
                }
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
