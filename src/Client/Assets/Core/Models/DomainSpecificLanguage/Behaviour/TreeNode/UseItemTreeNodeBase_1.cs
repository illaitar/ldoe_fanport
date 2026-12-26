// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseItemTreeNodeBase`1
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class UseItemTreeNodeBase<TDecsription> : BehaviourTreeNode<TDecsription> where TDecsription : class, IBehaviourTreeNodeDescription
    {
        // PORTED_RVA: 0x7cf2f14
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            IInventoryStack item = GetItem(behaviourOwner.Equip);
            if (item == null)
            {
                item = GetItem(behaviourOwner.Inventories);
                if (item == null)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }
            }

            item.GetDescription().UseBehaviour.Use(player, location, behaviourOwner, behaviourOwner.Inventories, player.References, item);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        protected abstract IInventoryStack GetItem(IInventories inventories);

        // PORTED_RVA: 0x7cf30c0
        protected UseItemTreeNodeBase()
        {
        }
    }
}
