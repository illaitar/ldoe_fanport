// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.CurrencyViewController
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public sealed class CurrencyViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly CurrencyViewContainer _container;
        private readonly ICurrencyViewInfo _currencyViewInfo;

        // PORTED_RVA: 0x5212328
        public CurrencyViewController(GameManager manager, CurrencyViewContainer container, CurrencyViewDescription currencyViewDescription)
        {
            _manager = manager;
            _container = container;
            _currencyViewInfo = FactoryManager.Factory.Build<ICurrencyViewInfo>(currencyViewDescription.Type, _manager, currencyViewDescription);
        }

        // PORTED_RVA: 0x52124b4
        protected override void OnActivate()
        {
            if (_container.CurrencyIcon != null)
            {
                _container.CurrencyIcon.sprite = _manager.LoadManager.GetSprite(_currencyViewInfo.GetIcon());
            }
            if (_container.Root != null)
            {
                _container.Root.SetSafeActive(true);
            }
            _container.CurrencyAmount.text = _currencyViewInfo.GetAmountText();
            _currencyViewInfo.Attach();
            _currencyViewInfo.Changed += OnInfoChanged;
        }

        // PORTED_RVA: 0x52127c4
        private void OnInfoChanged()
        {
            _container.CurrencyAmount.text = _currencyViewInfo.GetAmountText();
        }

        // PORTED_RVA: 0x5212888
        protected override void OnDeactivate()
        {
            _currencyViewInfo.Detach();
            _currencyViewInfo.Changed -= OnInfoChanged;
        }
    }
}
