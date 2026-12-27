// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxWeaponStackItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxWeaponStackItem : ShopInboxStackItem
    {
        private readonly string _slots;

        // PORTED_RVA: 0x5bd23bc
        public string Slots => _slots;

        // PORTED_RVA: 0x5bd23c4
        public ShopInboxWeaponStackItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
            _slots = initNode.GetString("slots", string.Empty);
        }

        // PORTED_RVA: 0x5bd2468
        public override void Take(IEntity player)
        {
            Dictionary<string, object> raw = new Dictionary<string, object>();
            raw.Add("slots", _slots);
            InventoryStackDescription stackDescription = player.Context.References.InventoryStacks[_description.StackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, _description.StackId, stackDescription, raw);
            IInventories inventories = player.Get<CharacterModel>("character").Inventories;
            int freeSpace = inventories.StackAmountFreeSpace(stack);
            int oldCount = _privateCount.GetValue();
            if (freeSpace > 0)
            {
                inventories.Add(stack);
                global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
                arguments.Set("stack", _description.StackId);
                _groupDescription.TakeReward.Award(player, arguments);
                _privateCount.SetValue(oldCount - 1);
                CallChanged(oldCount, _privateCount.GetValue());
            }
            if (!Check(player))
            {
                CallEnded();
            }
        }

        // PORTED_RVA: 0x5bd2a6c
        public override IDictionary<string, object> GetCloneInitData()
        {
            IDictionary<string, object> data = base.GetCloneInitData();
            data.Add("slots", _slots);
            return data;
        }

        // PORTED_RVA: 0x5bd2b40
        public override bool CheckMerge(IShopInboxItem newItem)
        {
            if (!base.CheckMerge(newItem))
            {
                return false;
            }
            ShopInboxWeaponStackItem other = (ShopInboxWeaponStackItem)newItem;
            return IsSlotsEqual(_slots, other._slots);
        }

        // PORTED_RVA: 0x5bd2bec
        private bool IsSlotsEqual(string first, string second)
        {
            if (IsEmptySlots(first) && IsEmptySlots(second))
            {
                return true;
            }
            return first == second;
        }

        // PORTED_RVA: 0x5bd2c38
        private bool IsEmptySlots(string slots)
        {
            if (!string.IsNullOrEmpty(slots))
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (slots[i] != '0')
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x5bd2cb0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("id", _description.Id);
            writer.NextValue();
            writer.WriteKeyValue("uid", Uid);
            writer.NextValue();
            writer.WriteKeyValue("count", _privateCount);
            writer.NextValue();
            writer.WriteKeyValue("start_ts", _startTs);
            writer.NextValue();
            writer.WriteKeyValue("slots", _slots);
            writer.WriteDictionaryEnd();
        }
    }
}
