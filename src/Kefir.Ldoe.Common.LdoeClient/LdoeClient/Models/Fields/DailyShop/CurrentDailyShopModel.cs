// PORTED_CLASS: LdoeClient.Models.Fields.DailyShop.CurrentDailyShopModel
using System.Collections.Generic;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.CurrentDailyShop;

namespace LdoeClient.Models.Fields.DailyShop
{
    public class CurrentDailyShopModel : ICurrentDailyShopModel, IListener
    {
        private readonly IDictionary<string, ICurrentDailyShopSlotField> _slots = new Dictionary<string, ICurrentDailyShopSlotField>();

        // PORTED_RVA: 0x89b5d2c
        public ICurrentDailyShopSlotField this[string id] => _slots[id];

        // PORTED_RVA: 0x89b5548
        public CurrentDailyShopModel(IUpdater<IUserTempEntity> updater, ICurrentDailyShop currentDailyShop)
        {
            foreach (var slot in currentDailyShop)
            {
                var field = new CurrentDailyShopSlotField(updater, slot);
                _slots.Add(slot.Id, field);
            }
        }

        // PORTED_RVA: 0x89b5dd4
        public void AddListener()
        {
            foreach (var slot in _slots.Values)
            {
                slot.AddListener();
            }
        }

        // PORTED_RVA: 0x89b6158
        public void RemoveListener()
        {
            foreach (var slot in _slots.Values)
            {
                slot.RemoveListener();
            }
        }
    }
}
