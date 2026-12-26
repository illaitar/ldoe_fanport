// PORTED_CLASS: LdoeClient.Models.Fields.DailyShop.DailyShopSlotField
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.DailyShop;
using Models.Entities;
using Models.Model.DailyShop;

namespace LdoeClient.Models.Fields.DailyShop
{
    public class DailyShopSlotField : IDailyShopSlotField, IListener
    {
        private readonly IDailyShopSlot _slot;
        private readonly ILongField _periodField;
        private readonly GenericField<IDailyShopSlot, int> _countField;
        private readonly GenericField<IDailyShopSlot, bool> _isReserveField;
        private IDailyShopUtils _utils;

        // PORTED_RVA: 0x89b6f9c
        // PORTED_RVA: 0x89b704c
        public event Action<int, int> CountChanged;

        // PORTED_RVA: 0x89b70fc
        // PORTED_RVA: 0x89b71ac
        public event Action<bool, bool> IsReserveChanged;

        // PORTED_RVA: 0x89b76c0
        public IDailyShopSlot Slot => _slot;

        // PORTED_RVA: 0x89b725c
        // PORTED_RVA: 0x89b7548
        // PORTED_RVA: 0x89b7abc
        // PORTED_RVA: 0x89b7b64
        // PORTED_RVA: 0x89b7c10
        // PORTED_RVA: 0x89b7cb4
        // PORTED_RVA: 0x89b7d60
        // PORTED_RVA: 0x89b7e0c
        public DailyShopSlotField(IPredictionUpdater<IUserEntity> updater, IDailyShopSlot slot, ILongField periodField)
        {
            _slot = slot;
            _periodField = periodField;
            _countField = new GenericField<IDailyShopSlot, int>(
                updater,
                handler => slot.CountChanged += handler,
                handler => slot.CountChanged -= handler,
                () => slot.Count);
            _isReserveField = new GenericField<IDailyShopSlot, bool>(
                updater,
                handler => slot.IsReserveChanged += handler,
                handler => slot.IsReserveChanged -= handler,
                () => slot.IsReserve);
        }

        // PORTED_RVA: 0x89b7550
        public void SetUtils(IDailyShopUtils utils)
        {
            _utils = utils;
        }

        // PORTED_RVA: 0x89b7558
        private void OnCountChanged(string entityId, int oldValue, int newValue)
        {
            CountChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89b7580
        private void OnIsReserveChanged(string entityId, bool oldValue, bool newValue)
        {
            IsReserveChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89b75a8
        private void OnPeriodChanged(string entityId, long oldValue, long newValue)
        {
            if (_utils != null)
            {
                int oldCount = _utils.GetSlotBoughtCount(oldValue != newValue, _slot);
                int newCount = _countField.Value;
                if (oldCount != newCount)
                {
                    CountChanged?.Invoke(oldCount, newCount);
                }
            }
        }

        // PORTED_RVA: 0x89b76c8
        public void AddListener()
        {
            _countField.AddListener();
            _countField.ValueChanged += OnCountChanged;
            _isReserveField.AddListener();
            _isReserveField.ValueChanged += OnIsReserveChanged;
            _periodField.ValueChanged += OnPeriodChanged;
        }

        // PORTED_RVA: 0x89b78c0
        public void RemoveListener()
        {
            _countField.RemoveListener();
            _countField.ValueChanged -= OnCountChanged;
            _isReserveField.RemoveListener();
            _isReserveField.ValueChanged -= OnIsReserveChanged;
            _periodField.ValueChanged -= OnPeriodChanged;
        }
    }
}
