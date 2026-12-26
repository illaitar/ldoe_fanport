// PORTED_CLASS: Assets.Core.Game.Views.PriceView.ResourcePriceView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Views.PriceView
{
    public sealed class ResourcePriceView : PriceView<ResourcePrice>
    {
        private IResource _resource;
        private DescriptionResourceCostController _controller;
        private int _count = 1;

        // PORTED_RVA: 0x47f992c
        public override int MaxCount
        {
            get
            {
                int need = _price.GetAmountValue(_player);
                if (need < 1)
                {
                    return int.MaxValue;
                }

                double amount = _price.GetResource(_player).GetAmount();
                double ratio = amount / need;
                double clamped = Math.Min(int.MaxValue, ratio);
                return double.IsPositiveInfinity(clamped) ? int.MinValue : (int)clamped;
            }
        }

        // PORTED_RVA: 0x47f98b4
        public ResourcePriceView(Player player, ResourcePrice price, DescriptionResourceCostsContainer container)
            : base(player, price, container)
        {
        }

        // PORTED_RVA: 0x47f9a80
        public override void Init()
        {
            _resource = _price.GetResource(_player);
            _controller = _container.AddItem();
            UpdatePrice();
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x47f9cc8
        public override void UpdateWithCount(int count)
        {
            _count = count;
            UpdatePrice();
        }

        // PORTED_RVA: 0x47f9cd0
        private void OnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            UpdatePrice();
        }

        // PORTED_RVA: 0x47f9bc0
        private void UpdatePrice()
        {
            _controller.SetResource(_price.ResourceId, _resource.GetAmount(), _count * _price.GetAmountValue(_player));
        }

        // PORTED_RVA: 0x47f9cd4
        public override void Destroy()
        {
            _resource.AmountChanged -= OnAmountChanged;
            _container.RemoveLast();
        }
    }
}
