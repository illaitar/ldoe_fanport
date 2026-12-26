// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.TakeAllItemsFromPlayerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class TakeAllItemsFromPlayerReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x4731a18
        public TakeAllItemsFromPlayerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4731a20
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Inventories targetInventories = entity.Get<Inventories>("inventories");
            Player player = (Player)arguments.GetEntity("player");
            IInventories playerInventories = player.Character.Inventories;
            foreach (IInventory part in playerInventories.InventoryParts)
            {
                for (int i = 0; i < part.Cells.Count; i++)
                {
                    IInventoryCell cell = part.Cells[i];
                    if (!cell.IsEmpty() && targetInventories.Add(cell.Stack).Result)
                    {
                        playerInventories.RemoveStack(part.Index, i);
                    }
                }
            }

            IInventories playerEquip = player.Character.Equip;
            foreach (IInventory part in playerEquip.InventoryParts)
            {
                for (int i = 0; i < part.Cells.Count; i++)
                {
                    IInventoryCell cell = part.Cells[i];
                    if (!cell.IsEmpty() && targetInventories.Add(cell.Stack).Result)
                    {
                        playerEquip.RemoveStack(part.Index, i);
                    }
                }
            }

            return new EmptyRewardResult(Type);
        }
    }
}
