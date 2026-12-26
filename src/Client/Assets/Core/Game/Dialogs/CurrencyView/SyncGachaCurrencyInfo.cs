// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.SyncGachaCurrencyInfo
using System;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.Sync;
using LdoeClient.Models.Gacha;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public sealed class SyncGachaCurrencyInfo : CurrencyViewInfoBase
    {
        private readonly IGachaModel _gachaModel;

        // PORTED_RVA: 0x521347c
        // PORTED_RVA: 0x5213518
        public override event Action Changed;

        // PORTED_RVA: 0x52135b4
        public SyncGachaCurrencyInfo(GameManager manager, CurrencyViewDescription currencyViewDescription)
            : base(manager, currencyViewDescription)
        {
            _gachaModel = _manager.SyncGameManager.Models.UserModel.GachasModel[currencyViewDescription.CurrencyId];
        }

        // PORTED_RVA: 0x521379c
        private void OnAmountChanged(string id, int oldvalue, int newvalue)
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x52137b8
        private void OnEnableChanged(string id, bool oldvalue, bool newvalue)
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x52137d4
        public override string GetIcon()
        {
            string id = _gachaModel.Description.Id;
            if (_manager.References.ShopDotaGachasViewDescriptions.TryGetValue(id, out ShopDotaGachaViewDescription dotaView))
            {
                return dotaView.InboxSprite;
            }
            if (_manager.References.SyncGachaViewDescriptions.TryGetValue(id, out SyncGachaViewDescription syncView))
            {
                return syncView.InboxSprite;
            }
            if (_manager.References.ShopGachasViewDescriptions.TryGetValue(id, out ShopGachaViewDescription gachaView))
            {
                return gachaView.InboxSprite;
            }
            if (_manager.References.ShopPoolGachasViewDescriptions.TryGetValue(id, out ShopPoolGachaViewDescription poolView))
            {
                return poolView.InboxSprite;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5213b30
        protected override void OnAttach()
        {
            _gachaModel.AmountChanged += OnAmountChanged;
            _gachaModel.EnableChanged += OnEnableChanged;
        }

        // PORTED_RVA: 0x5213cd4
        protected override void OnDetach()
        {
            _gachaModel.AmountChanged -= OnAmountChanged;
            _gachaModel.EnableChanged -= OnEnableChanged;
        }

        // PORTED_RVA: 0x5213e7c
        public override string GetAmountText()
        {
            return string.Format("{0}", _gachaModel.Amount);
        }

        // PORTED_RVA: 0x5213f68
        public override double GetAmount()
        {
            return _gachaModel.Amount;
        }
    }
}
