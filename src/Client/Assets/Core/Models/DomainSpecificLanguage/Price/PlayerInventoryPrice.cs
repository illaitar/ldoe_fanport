// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PlayerInventoryPrice
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.PlayerInventories;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class PlayerInventoryPrice : Price
    {
        private readonly Dictionary<string, IntPrivate> _stacks;
        private readonly string _inventory;

        // PORTED_RVA: 0x450bb14
        public PlayerInventoryPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory");
            _stacks = new Dictionary<string, IntPrivate>();
            IDictionary<string, object> node = descrNode.GetNode("stacks");
            foreach (string key in node.Keys)
            {
                _stacks.Add(key, new IntPrivate(node.GetInt(key, 0)));
            }
        }

        // PORTED_RVA: 0x450bf88
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            foreach (KeyValuePair<string, IntPrivate> stack in _stacks)
            {
                if (inventories.GetStackAmount(stack.Key) * count < stack.Value.GetValue())
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x450c26c
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            bool flag = true;
            foreach (KeyValuePair<string, IntPrivate> stack in _stacks)
            {
                int num = stack.Value.GetValue() * count;
                int num2 = Math.Min(inventories.GetStackAmount(stack.Key), num);
                flag &= inventories.RemoveStackAmount(stack.Key, num2) && num2 == num;
            }

            return new PaymentResult(flag);
        }
    }
}
