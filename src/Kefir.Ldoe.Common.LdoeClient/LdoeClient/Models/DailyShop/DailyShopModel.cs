// PORTED_CLASS: LdoeClient.Models.DailyShop.DailyShopModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.DailyShop;
using Models.DailyShop;
using Models.Entities;
using Models.Model.DailyShop;
using Models.Model.Long;
using Models.Model.UnlockedSkins;

namespace LdoeClient.Models.DailyShop
{
    public class DailyShopModel : IDailyShopModel
    {
        private readonly INow _now;
        private readonly Dictionary<string, IDailyShopSlotModel> _slots = new Dictionary<string, IDailyShopSlotModel>();
        private readonly ILongField _periodField;
        private IDailyShopUtils _utils;

        // PORTED_RVA: 0x89bc884
        // PORTED_RVA: 0x89bc934
        public event Action<long, long> PeriodChanged;

        // PORTED_RVA: 0x89bd278
        public long EndTs => _utils == null ? 0L : _utils.GetPeriodEndTs((long)_now.Get);

        // PORTED_RVA: 0x89bc9e4
        public DailyShopModel(IPredictionUpdater<IUserEntity> updater, IDailyShop dailyShop, ILong period, ICurrentDailyShopModel currentDailyShop, IModels<IUnlockedSkins> unlockedSkins, INow now)
        {
            _now = now;
            _periodField = new LongField(updater, period);
            foreach (var slot in dailyShop)
            {
                var slotModel = new DailyShopSlotModel(updater, _periodField, slot, currentDailyShop[slot.Id], unlockedSkins, _now);
                _slots.Add(slot.Id, slotModel);
            }
        }

        // PORTED_RVA: 0x89bd020
        public void SetUtils(IDailyShopUtils utils)
        {
            _utils = utils;
            foreach (var slot in _slots.Values)
            {
                slot.SetUtils(utils);
            }
        }

        // PORTED_RVA: 0x89bd1f8
        private void OnPeriodChanged(string entityId, long oldValue, long newValue)
        {
            PeriodChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89bd220
        public IDailyShopSlotModel GetSlotById(string id)
        {
            return _slots[id];
        }

        // PORTED_RVA: 0x89bd3bc
        public void AddListener()
        {
            foreach (var slot in _slots.Values)
            {
                slot.AddListener();
            }
            _periodField.ValueChanged += OnPeriodChanged;
            _periodField.AddListener();
        }

        // PORTED_RVA: 0x89bd6cc
        public void RemoveListener()
        {
            foreach (var slot in _slots.Values)
            {
                slot.RemoveListener();
            }
            _periodField.ValueChanged -= OnPeriodChanged;
            _periodField.RemoveListener();
        }
    }
}
