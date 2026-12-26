// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PutPlayerInventoryToInboxReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.WeaponSlots;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PutPlayerInventoryToInboxReward : Reward
    {
        private readonly string _inventory;
        private readonly HashSet<string> _autoUseStacks;

        // PORTED_RVA: 0x5ca1af8
        public PutPlayerInventoryToInboxReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _autoUseStacks = descrNode.GetHashSetString("auto_use_stacks");
        }

        // PORTED_RVA: 0x5ca1bc4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            HashSet<string> blackList = new HashSet<string>();
            if (arguments != null && arguments.ContainsKey("black_list"))
            {
                blackList = (HashSet<string>)arguments.GetObject("black_list");
            }

            foreach (IInventory inventoryPart in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in inventoryPart.Cells)
                {
                    if (!cell.IsEmpty() && !blackList.Contains(cell.Id))
                    {
                        string stackId = cell.Stack.Id;
                        if (_autoUseStacks.Contains(stackId))
                        {
                            UseStack(cell.Stack, entity.Context, inventories);
                        }
                        else
                        {
                            PutStackToInbox(entity, cell, stackId);
                        }
                    }
                }
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x5ca24cc
        private void UseStack(IInventoryStack cellStack, EntityContext entityContext, IInventories inventories)
        {
            cellStack.GetDescription().UseBehaviour.Use(
                entityContext.Player,
                entityContext.Location,
                entityContext.Player.Character,
                inventories,
                entityContext.References,
                cellStack);
        }

        // PORTED_RVA: 0x5ca2654
        private void PutStackToInbox(IEntity entity, IInventoryCell cell, string stackId)
        {
            Dictionary<string, object> data = GetData(cell.Stack);
            cell.Clear();
            IShopInbox shopInbox = entity.Get<IShopInbox>("shop_inbox");
            ShopInboxItemDescription itemDescription = References.Instance.ShopInboxItemsDescription.Items[stackId];
            ShopInboxItemGroupDescription groupDescription = References.Instance.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
            IShopInboxItem item = FactoryManager.Factory.Build<IShopInboxItem>(groupDescription.Type, data, groupDescription, itemDescription);
            shopInbox.Add(item, entity);
        }

        // PORTED_RVA: 0x5ca2aac
        private Dictionary<string, object> GetData(IInventoryStack cellStack)
        {
            int amount = cellStack.GetAmount();
            if (cellStack is WeaponInventoryStack weaponStack)
            {
                return GetWeaponInitNode(cellStack.Id, amount, weaponStack.Slots);
            }

            return new Dictionary<string, object>
            {
                { "count", amount },
                { "is_new", true }
            };
        }

        // PORTED_RVA: 0x5ca2cf4
        private Dictionary<string, object> GetWeaponInitNode(string stackId, int amount, IEnumerable<KeyValuePair<string, WeaponSlot>> stackSlots)
        {
            Dictionary<string, string> slotModules = new Dictionary<string, string>();
            foreach (KeyValuePair<string, WeaponSlot> pair in stackSlots)
            {
                slotModules.Add(pair.Key, pair.Value.CurrentModule.Id);
            }

            References references = References.Instance;
            ShopInboxItemDescription itemDescription = references.ShopInboxItemsDescription.Items[stackId];
            WeaponInventoryStackDescription weaponDescription = references.InventoryStacks.Get<WeaponInventoryStackDescription>(itemDescription.StackId);
            string slots = "";
            for (int i = 0; i < weaponDescription.Slots.Count; i++)
            {
                string slotId = weaponDescription.Slots[i];
                WeaponSlotDescription slotDescription = references.WeaponSlots[slotId];
                string moduleId = slotModules.ContainsKey(slotId)
                    ? slotModules[slotId]
                    : slotDescription.DefaultModule;
                int index = slotDescription.Modules.IndexOf(moduleId);
                slots += "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"[index].ToString();
            }

            return new Dictionary<string, object>
            {
                { "count", amount },
                { "slots", slots },
                { "is_new", true }
            };
        }
    }
}
