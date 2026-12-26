// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.WastelandWallChestGetReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class WastelandWallChestGetReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _playerInventoryId;
        private readonly string _playerEquipId;

        // PORTED_RVA: 0x4736118
        public WastelandWallChestGetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _playerInventoryId = descrNode.GetString("player_inventory_id", string.Empty);
            _playerEquipId = descrNode.GetString("player_equip_id", string.Empty);
        }

        // PORTED_RVA: 0x47361e8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = entity.Context.Player;
            CharacterModel character = player.Character;
            IInventories playerInventory = player.PlayerInventories.Get(_playerInventoryId);
            IInventories playerEquip = player.PlayerInventories.Get(_playerEquipId);
            Inventories characterInventories = character.GetProperty<Inventories>("inventories");
            Inventories characterEquip = character.GetProperty<Inventories>("equip");
            SwapInventoriesItems(playerEquip, characterEquip);
            SwapInventoriesItems(playerInventory, characterInventories);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x47363a0
        private void SwapInventoriesItems(IInventories inventoriesFrom, IInventories inventoriesTo)
        {
            Dictionary<IInventoryCell, int> fromCells = new Dictionary<IInventoryCell, int>();
            foreach (IInventory part in inventoriesFrom.InventoryParts)
            {
                int index = 0;
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        fromCells.Add(cell, index);
                    }

                    index++;
                }
            }

            Dictionary<IInventoryCell, int> toCells = new Dictionary<IInventoryCell, int>();
            foreach (IInventory part in inventoriesTo.InventoryParts)
            {
                int index = 0;
                foreach (IInventoryCell cell in part.Cells)
                {
                    toCells.Add(cell, index);
                    index++;
                }
            }

            foreach (KeyValuePair<IInventoryCell, int> fromPair in fromCells)
            {
                foreach (KeyValuePair<IInventoryCell, int> toPair in toCells)
                {
                    if (inventoriesFrom.CheckDragItemTo(fromPair.Key, toPair.Key))
                    {
                        inventoriesFrom.DragItemTo(fromPair.Key.InventoryIndex, fromPair.Value, inventoriesTo, toPair.Key.InventoryIndex, toPair.Value);
                    }
                }
            }
        }
    }
}
