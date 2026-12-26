// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Currency.CurrencyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Currency
{
    public class CurrencyController : global::Assets.Core.Game.ControllerBase
    {
        public global::Assets.Core.Game.Battle.Gui.MainUI.Currency.CurrencyContainer Container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Framework.Legacy.Ecs.Resource.IResource _coinsResource;
        private string _shopCategory;
        private string _packId;

        // PORTED_RVA: 0x4cf1cbc
        public void Init(global::Assets.Core.Manager.GameManager manager, string resourceName, string shopCategory = "", string packId = "")
        {
            _manager = manager;
            _coinsResource = _manager.Player.Context.SyncModels.UserModel.Resources[resourceName];
            _coinsResource.AmountChanged += OnChanged;
            Container.BuyButton.onClick.AddListener(OnClickBuy);
            _shopCategory = shopCategory;
            _packId = packId;
            UpdateCoinsAmount();
        }

        // PORTED_RVA: 0x4cf20e4
        public void SetActive(bool isActive)
        {
            if (CachedGo.activeSelf != isActive)
            {
                CachedGo.SetActive(isActive);
            }
        }

        // PORTED_RVA: 0x4cf2104
        private void OnClickBuy()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            var param = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "category", _shopCategory },
                { "pack_id", _packId }
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
        }

        // PORTED_RVA: 0x4cf2008
        private void UpdateCoinsAmount()
        {
            Container.Text.text = ((int)_coinsResource.Amount).ToString();
        }

        // PORTED_RVA: 0x4cf2254
        private void OnChanged(global::Framework.Legacy.Ecs.Resource.IResource resource, long oldvalue, long newvalue)
        {
            UpdateCoinsAmount();
        }

        // PORTED_RVA: 0x4cf2258
        public override void Dispose()
        {
            _coinsResource.AmountChanged -= OnChanged;
            Container.BuyButton.onClick.RemoveListener(OnClickBuy);
        }

        // PORTED_RVA: 0x4cf23b8
        public CurrencyController()
        {
        }
    }
}
