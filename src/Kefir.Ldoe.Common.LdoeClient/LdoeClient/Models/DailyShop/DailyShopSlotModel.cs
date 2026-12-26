// PORTED_CLASS: LdoeClient.Models.DailyShop.DailyShopSlotModel
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.DailyShop;
using Models.DailyShop;
using Models.Entities;
using Models.Model.DailyShop;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.DailyShop
{
    public class DailyShopSlotModel : IDailyShopSlotModel
    {
        private readonly ILongField _period;
        private readonly ICurrentDailyShopSlotField _currentSlotField;
        private readonly IModels<IUnlockedSkins> _unlockedSkins;
        private readonly INow _now;
        private readonly IDailyShopSlotField _slotField;
        private IDailyShopUtils _utils;
        private IDailyShopProductDescription _product;
        private IDailyShopProductDescription _reserveProduct;

        // PORTED_RVA: 0x89bd9e4
        // PORTED_RVA: 0x89bda80
        public event Action ProductChanged;

        // PORTED_RVA: 0x89bdb1c
        // PORTED_RVA: 0x89bdbcc
        public event Action<int, int> CountChanged;

        // PORTED_RVA: 0x89bdfcc
        public IDailyShopSlotField DailyShopSlotField => _slotField;

        // PORTED_RVA: 0x89be03c
        public string Id => _slotField.Slot.Id;

        // PORTED_RVA: 0x89be154
        public IDailyShopProductDescription Product => _product;

        // PORTED_RVA: 0x89be15c
        public IDailyShopProductDescription ReserveProduct => _reserveProduct;

        // PORTED_RVA: 0x89be698
        public long PeriodIndex => _utils.GetPeriodIndex((long)_now.Get);

        // PORTED_RVA: 0x89be21c
        public int BoughtCount => _utils.GetSlotBoughtCount(IsNewPeriod, _slotField.Slot);

        // PORTED_RVA: 0x89be7d4
        private bool IsNewPeriod => PeriodIndex != _period.Value;

        // PORTED_RVA: 0x89bcf34
        public DailyShopSlotModel(IPredictionUpdater<IUserEntity> updater, ILongField period, IDailyShopSlot slot, ICurrentDailyShopSlotField currentSlotField, IModels<IUnlockedSkins> unlockedSkins, INow now)
        {
            _period = period;
            _currentSlotField = currentSlotField;
            _unlockedSkins = unlockedSkins;
            _now = now;
            _slotField = new DailyShopSlotField(updater, slot, _period);
        }

        // PORTED_RVA: 0x89bdc7c
        public void SetUtils(IDailyShopUtils utils)
        {
            _utils = utils;
            _slotField.SetUtils(_utils);
            UpdateProduct(true);
        }

        // PORTED_RVA: 0x89bdd4c
        private void UpdateProduct(bool checkSame)
        {
            if (_utils == null)
            {
                return;
            }
            var oldProduct = _product;
            _utils.GetProducts(_slotField.Slot.Description, _currentSlotField.Slot, out _product, out _reserveProduct);
            if (checkSame && oldProduct != _product)
            {
                ProductChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x89bdfd4
        private void OnIsReserveChanged(bool oldValue, bool newValue)
        {
            UpdateProduct(true);
        }

        // PORTED_RVA: 0x89bdfdc
        private void OnCountChanged(int oldValue, int newValue)
        {
            UpdateProduct(true);
            CountChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89be02c
        private void OnProductChanged()
        {
            UpdateProduct(true);
        }

        // PORTED_RVA: 0x89be034
        private void OnPeriodChanged(string entityId, long oldvalue, long newValue)
        {
            UpdateProduct(false);
        }

        // PORTED_RVA: 0x89be164
        public int GetCanBuyCount(IDailyShopProductDescription product)
        {
            return product.Count - BoughtCount;
        }

        // PORTED_RVA: 0x89be350
        public bool CheckOwned(IDailyShopProductDescription product)
        {
            var skin = product.Skin;
            if (skin == null)
            {
                return false;
            }
            return _unlockedSkins[product.SkinGroup.Id].IsUnlocked(skin);
        }

        // PORTED_RVA: 0x89be5dc
        public bool CheckIsSold(IDailyShopProductDescription product)
        {
            return BoughtCount >= product.Count;
        }

        // PORTED_RVA: 0x89be890
        public void AddListener()
        {
            _slotField.CountChanged += OnCountChanged;
            _slotField.IsReserveChanged += OnIsReserveChanged;
            _slotField.AddListener();
            _currentSlotField.ProductChanged += OnProductChanged;
            _currentSlotField.AddListener();
            _period.ValueChanged += OnPeriodChanged;
        }

        // PORTED_RVA: 0x89bec80
        public void RemoveListener()
        {
            _slotField.CountChanged -= OnCountChanged;
            _slotField.IsReserveChanged -= OnIsReserveChanged;
            _slotField.RemoveListener();
            _currentSlotField.ProductChanged -= OnProductChanged;
            _currentSlotField.RemoveListener();
            _period.ValueChanged -= OnPeriodChanged;
        }
    }
}
