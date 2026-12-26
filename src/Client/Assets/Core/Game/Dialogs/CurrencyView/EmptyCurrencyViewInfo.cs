// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.EmptyCurrencyViewInfo
using System;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public sealed class EmptyCurrencyViewInfo : CurrencyViewInfoBase
    {
        // PORTED_RVA: 0x5212c98
        // PORTED_RVA: 0x5212d34
        public override event Action Changed;

        // PORTED_RVA: 0x5212c54
        public EmptyCurrencyViewInfo(GameManager manager, CurrencyViewDescription currencyViewDescription)
            : base(manager, currencyViewDescription)
        {
        }

        // PORTED_RVA: 0x5212c58
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x5212c5c
        protected override void OnDetach()
        {
        }

        // PORTED_RVA: 0x5212c60
        public override string GetIcon()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x5212c78
        public override string GetAmountText()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x5212c90
        public override double GetAmount()
        {
            return 0.0;
        }
    }
}
