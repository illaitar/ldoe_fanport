// PORTED_CLASS: Assets.Core.Game.Views.PriceView.InventoryStacksPriceView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Views.PriceView
{
    public class InventoryStacksPriceView : PriceView<InventoryStacksPrice>
    {
        private Dictionary<string, DescriptionResourceCostController> _resourceCostControllers;
        private bool _isUpdating;
        private int _count;

        // PORTED_RVA: 0x47f8164
        public override int MaxCount
        {
            get
            {
                IEnumerable<CommonInventoriesContext> inventories = _price.GetInventories(_player);
                int maxCount = int.MaxValue;
                foreach ((string stackId, IntPrivate amount) in _price.Stacks)
                {
                    int total = inventories.Sum(inventory => inventory.Inventories.GetStackAmount(stackId));
                    maxCount = Math.Min(maxCount, Mathf.FloorToInt(total / amount.GetValue()));
                }

                return maxCount;
            }
        }

        // PORTED_RVA: 0x47f80f4
        public InventoryStacksPriceView(Player player, InventoryStacksPrice price, DescriptionResourceCostsContainer container)
            : base(player, price, container)
        {
        }

        // PORTED_RVA: 0x47f8584
        public override void Init()
        {
            _resourceCostControllers = new Dictionary<string, DescriptionResourceCostController>();
            _count = 1;
            IEnumerable<CommonInventoriesContext> inventories = _price.GetInventories(_player);
            foreach ((string stackId, IntPrivate amount) in _price.Stacks)
            {
                int total = inventories.Sum(inventory => inventory.Inventories.GetStackAmount(stackId));
                DescriptionResourceCostController controller = _container.AddItem();
                controller.SetItem(stackId, total, amount.GetValue());
                _resourceCostControllers.Add(stackId, controller);
            }

            _player.Character.Inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x47f8b04
        public override void UpdateWithCount(int count)
        {
            _count = count;
            UpdatePrice();
        }

        // PORTED_RVA: 0x47f8bb4
        private void OnInventoriesChanged(IInventories inventories)
        {
            UpdatePrice();
        }

        // PORTED_RVA: 0x47f8b0c
        private async void UpdatePrice()
        {
            if (_isUpdating)
            {
                return;
            }

            _isUpdating = true;
            await Task.Yield();
            await Task.Yield();
            IEnumerable<CommonInventoriesContext> inventories = _price.GetInventories(_player);
            foreach ((string stackId, IntPrivate amount) in _price.Stacks)
            {
                int total = inventories.Sum(inventory => inventory.Inventories.GetStackAmount(stackId));
                _resourceCostControllers[stackId].SetItem(stackId, total, _count * amount.GetValue());
            }

            _isUpdating = false;
        }

        // PORTED_RVA: 0x47f8bb8
        public override void Destroy()
        {
            _player.Character.Inventories.InventoryChanged -= OnInventoriesChanged;
            foreach (KeyValuePair<string, IntPrivate> _ in _price.Stacks)
            {
                _container.RemoveLast();
            }
        }
    }
}
