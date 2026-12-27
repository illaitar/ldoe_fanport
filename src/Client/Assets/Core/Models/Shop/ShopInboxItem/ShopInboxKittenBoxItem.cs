// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxKittenBoxItem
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
    public class ShopInboxKittenBoxItem : ShopInboxStackItem
    {
        private readonly string _generationData;

        // PORTED_RVA: 0x5bd0b1c
        public string GenerationDataKey => _generationData;

        // PORTED_RVA: 0x5bd0b24
        public ShopInboxKittenBoxItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
            _generationData = initNode.GetString("generation_data", string.Empty);
        }

        // PORTED_RVA: 0x5bd0bcc
        public override void Take(IEntity player)
        {
            Dictionary<string, object> raw = new Dictionary<string, object>();
            raw.Add("generation_data", _generationData);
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

        // PORTED_RVA: 0x5bd11d0
        public override IDictionary<string, object> GetCloneInitData()
        {
            IDictionary<string, object> data = base.GetCloneInitData();
            data.Add("generation_data", _generationData);
            return data;
        }

        // PORTED_RVA: 0x5bd12a4
        public override bool CheckMerge(IShopInboxItem newItem)
        {
            if (!base.CheckMerge(newItem))
            {
                return false;
            }
            if (!(newItem is ShopInboxKittenBoxItem other))
            {
                return false;
            }
            return _generationData == other._generationData;
        }

        // PORTED_RVA: 0x5bd1344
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
            writer.WriteKeyValue("generation_data", _generationData);
            writer.WriteDictionaryEnd();
        }
    }
}
