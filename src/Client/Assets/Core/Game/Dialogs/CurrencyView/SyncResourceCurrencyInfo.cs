// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.SyncResourceCurrencyInfo
using System;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Framework.Legacy.Ecs.Resource;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public sealed class SyncResourceCurrencyInfo : CurrencyViewInfoBase
    {
        private readonly IResource _resource;
        private readonly ServerResourceViewDescription _view;

        // PORTED_RVA: 0x5214014
        // PORTED_RVA: 0x52140b0
        public override event Action Changed;

        // PORTED_RVA: 0x521414c
        public SyncResourceCurrencyInfo(GameManager manager, CurrencyViewDescription currencyViewDescription)
            : base(manager, currencyViewDescription)
        {
            _resource = _manager.SyncGameManager.Models.UserModel.Resources[currencyViewDescription.CurrencyId];
            _view = _manager.References.ServerResourceViewDescriptions[_resource.Id];
        }

        // PORTED_RVA: 0x52143f8
        private void OnAmountChanged(IResource resource, long oldAmount, long newAmount)
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5214414
        public override string GetIcon()
        {
            return _view.Icon;
        }

        // PORTED_RVA: 0x521442c
        protected override void OnAttach()
        {
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x521451c
        protected override void OnDetach()
        {
            _resource.AmountChanged -= OnAmountChanged;
        }

        // PORTED_RVA: 0x5214610
        public override string GetAmountText()
        {
            return string.Format("{0}", _resource.Amount);
        }

        // PORTED_RVA: 0x52146fc
        public override double GetAmount()
        {
            return _resource.Amount;
        }
    }
}
