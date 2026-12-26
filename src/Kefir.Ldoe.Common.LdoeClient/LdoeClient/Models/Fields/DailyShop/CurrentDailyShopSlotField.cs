// PORTED_CLASS: LdoeClient.Models.Fields.DailyShop.CurrentDailyShopSlotField
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.CurrentDailyShop;

namespace LdoeClient.Models.Fields.DailyShop
{
    public class CurrentDailyShopSlotField : ICurrentDailyShopSlotField, IListener
    {
#pragma warning disable 0649
        private Action ReserveProductChanged;
#pragma warning restore 0649
        private readonly ICurrentDailyShopSlot _slot;
        private readonly GenericField<ICurrentDailyShopSlot, int> _productIndexField;
        private readonly GenericField<ICurrentDailyShopSlot, int> _reserveProductField;
        private readonly GenericField<ICurrentDailyShopSlot, long> _seedField;

        // PORTED_RVA: 0x89b64e0
        // PORTED_RVA: 0x89b657c
        public event Action ProductChanged;

        // PORTED_RVA: 0x89b6674
        public ICurrentDailyShopSlot Slot => _slot;

        // PORTED_RVA: 0x89b5990
        // PORTED_RVA: 0x89b6618
        // PORTED_RVA: 0x89b69ac
        // PORTED_RVA: 0x89b6a54
        // PORTED_RVA: 0x89b6b00
        // PORTED_RVA: 0x89b6ba4
        // PORTED_RVA: 0x89b6c50
        // PORTED_RVA: 0x89b6cfc
        // PORTED_RVA: 0x89b6da0
        // PORTED_RVA: 0x89b6e4c
        // PORTED_RVA: 0x89b6ef8
        public CurrentDailyShopSlotField(IUpdater<IUserTempEntity> updater, ICurrentDailyShopSlot slot)
        {
            _slot = slot;
            _productIndexField = new GenericField<ICurrentDailyShopSlot, int>(
                updater,
                handler => slot.ProductIndexChanged += handler,
                handler => slot.ProductIndexChanged -= handler,
                () => slot.ProductIndex);
            _reserveProductField = new GenericField<ICurrentDailyShopSlot, int>(
                updater,
                handler => slot.ReserveProductIndexChanged += handler,
                handler => slot.ReserveProductIndexChanged -= handler,
                () => slot.ReserveProductIndex);
            _seedField = new GenericField<ICurrentDailyShopSlot, long>(
                updater,
                handler => slot.SeedChanged += handler,
                handler => slot.SeedChanged -= handler,
                () => slot.Seed);
        }

        // PORTED_RVA: 0x89b6620
        private void OnProductIndexChanged(string entityId, int oldValue, int newValue)
        {
            ProductChanged?.Invoke();
        }

        // PORTED_RVA: 0x89b663c
        private void OnReserveProductIndexChanged(string entityId, int oldValue, int newValue)
        {
            ReserveProductChanged?.Invoke();
        }

        // PORTED_RVA: 0x89b6658
        private void OnSeedChanged(string entityId, long oldValue, long newValue)
        {
            ProductChanged?.Invoke();
        }

        // PORTED_RVA: 0x89b667c
        public void AddListener()
        {
            _productIndexField.AddListener();
            _productIndexField.ValueChanged += OnProductIndexChanged;
            _reserveProductField.AddListener();
            _reserveProductField.ValueChanged += OnReserveProductIndexChanged;
            _seedField.AddListener();
            _seedField.ValueChanged += OnSeedChanged;
        }

        // PORTED_RVA: 0x89b6814
        public void RemoveListener()
        {
            _productIndexField.RemoveListener();
            _productIndexField.ValueChanged -= OnProductIndexChanged;
            _reserveProductField.RemoveListener();
            _reserveProductField.ValueChanged -= OnReserveProductIndexChanged;
            _seedField.RemoveListener();
            _seedField.ValueChanged -= OnSeedChanged;
        }
    }
}
