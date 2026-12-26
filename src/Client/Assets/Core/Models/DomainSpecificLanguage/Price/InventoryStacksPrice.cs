// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.InventoryStacksPrice
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;
using UnityEngine.Pool;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public sealed class InventoryStacksPrice : Price, IInventoryStacksPrice, IPrice, ITyped
    {
        private enum Selector
        {
            All = 0,
            First = 1,
        }

        private const string ConsumeSelectorKey = "consume_selector";
        private readonly IDictionary<string, IntPrivate> _stacks;
        private readonly IAmount _modifier;
        private readonly IInventoriesGetter _inventoriesGetter;
        private readonly Selector _consumeSelector;
        private readonly PaymentSource _paymentSource;
        private readonly List<CommonInventoriesContext> _cacheToCheckList = new List<CommonInventoriesContext>();

        // PORTED_RVA: 0x450a100
        public IEnumerable<KeyValuePair<string, IntPrivate>> Stacks => _stacks;

        // PORTED_RVA: 0x450a108
        public int StacksCount => _stacks.Count;

        // PORTED_RVA: 0x450a1a8
        public InventoryStacksPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _stacks = new Dictionary<string, IntPrivate>();
            IDictionary<string, object> dictionary = descrNode.TryGetNode("stacks");
            foreach (string key in dictionary.Keys)
            {
                _stacks.Add(key, new IntPrivate(dictionary.GetInt(key, 0)));
            }

            _modifier = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("modifier", 1));
            _inventoriesGetter = BuildTyped<IInventoriesGetter>(descrNode.TryGetNode("inventories_getter"));
            _consumeSelector = descrNode.GetEnum<Selector>(ConsumeSelectorKey, Selector.All)
                .AssertIsTrue("{0} price has unknown value for 'consume_selector', expected 'all' or 'first'", Type);
            _paymentSource = descrNode.GetEnum<PaymentSource>("payment_source", PaymentSource.Stacks)
                .AssertIsTrue("{0} price has unknown value for 'payment_source'", Type);
        }

        // PORTED_RVA: 0x450a930
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            _cacheToCheckList.AddRange(GetInventories(entity));
            double num = _modifier.Generate(entity, arguments);
            bool flag = _consumeSelector == Selector.All;
            foreach ((string key, IntPrivate value) in _stacks)
            {
                int num2 = (int)Math.Floor(num * (double)value.GetValue());
                if (_consumeSelector == Selector.All)
                {
                    if (!InventoriesHasEnoughStack(_cacheToCheckList, key, num2 * count))
                    {
                        flag = false;
                        break;
                    }
                }
                else if (InventoriesHasEnoughStack(_cacheToCheckList, key, num2 * count))
                {
                    flag = true;
                    break;
                }
            }

            _cacheToCheckList.Clear();
            return flag;
        }

        // PORTED_RVA: 0x450b208
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            using (CollectionPool<List<CommonInventoriesContext>, CommonInventoriesContext>.Get(out List<CommonInventoriesContext> inventories))
            {
                inventories.AddRange(GetInventories(entity));
                double num = _modifier.Generate(entity, arguments);
                bool flag = _consumeSelector == Selector.All;
                foreach ((string key, IntPrivate value) in _stacks)
                {
                    int num2 = (int)Math.Floor(num * (double)value.GetValue());
                    if (_consumeSelector == Selector.All)
                    {
                        flag &= ConsumeStack(key, num2 * count);
                    }
                    else if (InventoriesHasEnoughStack(inventories, key, num2 * count))
                    {
                        return new PaymentResult(ConsumeStack(key, num2 * count), _paymentSource);
                    }
                }

                return new PaymentResult(flag, _paymentSource);

                // PORTED_RVA: 0x450b7b4
                bool ConsumeStack(string stackId, int amount)
                {
                    bool flag2 = true;
                    foreach (CommonInventoriesContext item in inventories)
                    {
                        int num3 = Math.Min(item.Inventories.GetStackAmount(stackId), amount);
                        flag2 &= item.Inventories.RemoveStackAmount(stackId, num3);
                        amount = Math.Max(0, amount - num3);
                        if (amount == 0)
                        {
                            break;
                        }
                    }

                    return flag2 && amount == 0;
                }
            }
        }

        // PORTED_RVA: 0x450ae0c
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            return _inventoriesGetter.GetInventories(entity);
        }

        // PORTED_RVA: 0x450aeb4
        public bool InventoriesHasEnoughStack(IEnumerable<CommonInventoriesContext> inventories, string stackId, int stackAmount)
        {
            int num = 0;
            foreach (CommonInventoriesContext inventory in inventories)
            {
                num += inventory.Inventories.GetStackAmount(stackId);
                if (num >= stackAmount)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
