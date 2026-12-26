// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.SingleResourceCurrencyInfo
using System;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public sealed class SingleResourceCurrencyInfo : CurrencyViewInfoBase
    {
        private readonly IResource _resource;
        private readonly ResourceViewDescription _view;

        // PORTED_RVA: 0x5212dd0
        // PORTED_RVA: 0x5212e6c
        public override event Action Changed;

        // PORTED_RVA: 0x5212f08
        public SingleResourceCurrencyInfo(GameManager manager, CurrencyViewDescription currencyViewDescription)
            : base(manager, currencyViewDescription)
        {
            _resource = _manager.Player.Resources[_currencyViewDescription.CurrencyId];
            _view = _manager.References.ResourceViewDescriptions[_resource.Id];
        }

        // PORTED_RVA: 0x52130c0
        private void OnAmountChanged(IResource resource, double oldvalue, double newvalue)
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x52130dc
        public override string GetIcon()
        {
            return _view.Icon;
        }

        // PORTED_RVA: 0x52130f4
        public override string GetAmountText()
        {
            return string.Format("{0}", (int)_resource.GetAmount());
        }

        // PORTED_RVA: 0x52131f4
        public override double GetAmount()
        {
            return _resource.GetAmount();
        }

        // PORTED_RVA: 0x5213298
        protected override void OnAttach()
        {
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x5213388
        protected override void OnDetach()
        {
            _resource.AmountChanged -= OnAmountChanged;
        }
    }
}
