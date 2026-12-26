// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.CurrencyViewInfoBase
using System;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public abstract class CurrencyViewInfoBase : ICurrencyViewInfo
    {
        protected readonly GameManager _manager;
        protected readonly CurrencyViewDescription _currencyViewDescription;
        private bool _attached;

        public abstract event Action Changed;

        // PORTED_RVA: 0x5210a88
        protected CurrencyViewInfoBase(GameManager manager, CurrencyViewDescription currencyViewDescription)
        {
            _manager = manager;
            _currencyViewDescription = currencyViewDescription;
        }

        // PORTED_RVA: 0x5212c10
        public void Attach()
        {
            if (!_attached)
            {
                _attached = true;
                OnAttach();
            }
        }

        // PORTED_RVA: 0x5212c34
        public void Detach()
        {
            if (_attached)
            {
                _attached = false;
                OnDetach();
            }
        }

        protected abstract void OnAttach();

        protected abstract void OnDetach();

        public abstract string GetIcon();

        public abstract string GetAmountText();

        public abstract double GetAmount();
    }
}
