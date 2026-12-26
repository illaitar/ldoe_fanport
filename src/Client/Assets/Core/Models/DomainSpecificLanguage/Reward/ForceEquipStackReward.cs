// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ForceEquipStackReward
#pragma warning disable 0169
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ForceEquipStackReward : Reward
    {
        private readonly string _stack;
        private readonly IAmount _durability;
        private string _cellTag;

        // PORTED_RVA: 0x46f1dd0
        public ForceEquipStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stack = descrNode.GetString("stack", string.Empty);
            _durability = BuildTypedDescription<IAmount>(descrNode.GetNode("durability"));
        }

        // PORTED_RVA: 0x46f1fc4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = entity.Get<CharacterModel>("character");
            IInventories equip = character.Get<IInventories>("equip");
            Dictionary<string, object> data = new Dictionary<string, object>();
            InventoryStackDescription stackDescription = References.Instance.InventoryStacks[_stack];
            IDurabilityInventoryStack stack = (IDurabilityInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, _stack, stackDescription, data);
            int durability = (int)_durability.Generate(entity, arguments);
            stack.ChangeDurability(durability - stack.Durability);
            stack.SetAdditionalData(AdditionalData);
            IInventoryCell cell = GetCell(equip, stack);
            if (cell != null)
            {
                if (!cell.IsEmpty())
                {
                    string id = cell.Stack.Id;
                    cell.Clear();
                    IShopInbox shopInbox = entity.Get<IShopInbox>("shop_inbox");
                    ShopInboxItemDescription itemDescription = References.Instance.ShopInboxItemsDescription.Items[id];
                    ShopInboxItemGroupDescription groupDescription = References.Instance.ShopInboxItemsDescription.Groups[itemDescription.GroupId];
                    Dictionary<string, object> inboxData = new Dictionary<string, object>();
                    inboxData.Add("count", 1);
                    inboxData.Add("is_new", true);
                    IShopInboxItem inboxItem = FactoryManager.Factory.Build<IShopInboxItem>(groupDescription.Type, inboxData, groupDescription, itemDescription);
                    shopInbox.Add(inboxItem, entity);
                }
                equip.Add(stack);
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46f2b34
        private IInventoryCell GetCell(IInventories equip, IInventoryStack inventoryStack)
        {
            InventoryStackDescription description = inventoryStack.GetDescription();
            foreach (IInventory inventory in equip.InventoryParts)
            {
                foreach (IInventoryCell cell in inventory.Cells)
                {
                    TagInventoryCell tagCell = (TagInventoryCell)cell;
                    foreach (string tag in description.Tags)
                    {
                        if (tagCell.Tag == tag)
                        {
                            return cell;
                        }
                    }
                }
            }
            return null;
        }
    }
}
