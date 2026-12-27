// PORTED_CLASS: Assets.Core.Models.Shop.ShopInboxItem.ShopInboxSyncStackItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Shop.ShopInboxItem
{
    public class ShopInboxSyncStackItem : ShopInboxStackItem
    {
        // PORTED_RVA: 0x5bd1ffc
        public override bool IsSerializable => false;

        // PORTED_RVA: 0x5bd2004
        public ShopInboxSyncStackItem(IDictionary<string, object> initNode, ShopInboxItemGroupDescription groupDescription, ShopInboxItemDescription description)
            : base(initNode, groupDescription, description)
        {
        }

        // PORTED_RVA: 0x5bd2008
        public bool CheckToTake(IEntity entity)
        {
            if (!Check(entity))
            {
                return false;
            }
            return _description.TakeRequirement.Check(entity);
        }

        // PORTED_RVA: 0x5bd20dc
        public override void Take(IEntity player)
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            int takeAmount = Math.Min(_groupDescription.TakeSize, _privateCount.GetValue());
            arguments.Set("amount", takeAmount);
            arguments.Set("stack", _description.StackId);
            _groupDescription.TakeReward.Award(player, arguments);
            int oldCount = _privateCount.GetValue();
            _privateCount.SetValue(oldCount - takeAmount);
            if (oldCount != _privateCount.GetValue())
            {
                CallChanged(oldCount, _privateCount.GetValue());
            }
            if (!Check(player))
            {
                CallEnded();
            }
        }

        // PORTED_RVA: 0x5bd23b4
        public override void Update(IEntity player)
        {
        }

        // PORTED_RVA: 0x5bd23b8
        public override void Serialize(ISerializeWriter writer)
        {
        }
    }
}
