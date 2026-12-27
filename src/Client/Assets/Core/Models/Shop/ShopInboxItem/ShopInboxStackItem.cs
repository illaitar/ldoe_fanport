// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxStackItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxStackItem : ShopInboxItem
    {
        // PORTED_RVA: 0x5bd0bc8
        public ShopInboxStackItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bd184c
        public override void Take(IEntity player)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            int takeAmount = Math.Min(_groupDescription.TakeSize, _privateCount.GetValue());
            arguments.Set("amount", takeAmount);
            arguments.Set("stack", _description.StackId);
            CharacterModel character = player.Get<CharacterModel>("character");
            InventoryStackDescription stackDescription = ((Player)player).References.InventoryStacks[_description.StackId];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, _description.StackId, stackDescription, EmptyRaw.Default);
            int freeSpace = character.Inventories.StackAmountFreeSpace(stack);
            _groupDescription.TakeReward.Award(player, arguments);
            int oldCount = _privateCount.GetValue();
            _privateCount.SetValue((oldCount - takeAmount) + Math.Max(0, takeAmount - freeSpace));
            if (oldCount != _privateCount.GetValue())
            {
                CallChanged(oldCount, _privateCount.GetValue());
            }
            if (!Check(player))
            {
                CallEnded();
            }
        }

        // PORTED_RVA: 0x5bd1ea4
        public override void Update(IEntity player)
        {
            if (!Check(player))
            {
                CallEnded();
            }
        }

        // PORTED_RVA: 0x5bd1ee8
        public override void Merge(IShopInboxItem newItem)
        {
            SetStartTs(GameManager.Instance.TsNow.Now);
            base.Merge(newItem);
        }
    }
}
