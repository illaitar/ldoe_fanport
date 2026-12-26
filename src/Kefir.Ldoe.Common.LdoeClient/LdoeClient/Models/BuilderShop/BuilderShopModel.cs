// PORTED_CLASS: LdoeClient.Models.BuilderShop.BuilderShopModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Model.BuilderShop;
using Models.Model.BuilderShopDescription;
using Models.Model.BuilderShopSlot;

namespace LdoeClient.Models.BuilderShop
{
    public class BuilderShopModel : IBuilderShopModel
    {
        private readonly IBuilderShop _builderShop;
        private readonly GenericField<IBuilderShop, long> _tsField;
        private readonly Dictionary<string, BuilderShopSlotModel> _slots;

        // PORTED_RVA: 0x89e2068
        public event Action<long, long> TsChanged;

        // PORTED_RVA: 0x89e2b5c
        public long Ts => _tsField.Value;

        // PORTED_RVA: 0x89e2b78
        public IBuilderShopDescription Description => _builderShop.Description;

        // PORTED_RVA: 0x89e2c18
        public bool HaveItemsForSale => _builderShop.HaveItemsForSale();

        // PORTED_RVA: 0x89e21c8
        public BuilderShopModel(IUpdater<IEntity> updater, IBuilderShop builderShop)
        {
            _slots = new Dictionary<string, BuilderShopSlotModel>();
            _builderShop = builderShop;
            _tsField = new GenericField<IBuilderShop, long>(
                updater,
                handler => builderShop.TsChanged += OnTsChanged,
                handler => builderShop.TsChanged -= OnTsChanged,
                () => builderShop.Ts);
            foreach (IBuilderShopSlot slot in builderShop.Slots)
            {
                BuilderShopSlotModel slotModel = new BuilderShopSlotModel(updater, slot);
                _slots.Add(slotModel.Id, slotModel);
            }
        }

        // PORTED_RVA: 0x89e2ac8
        public BuilderShopSlotModel GetSlot(string id)
        {
            return _slots.TryGetValue(id, out BuilderShopSlotModel slot) ? slot : null;
        }

        // PORTED_RVA: 0x89e2b40
        private void OnTsChanged(long oldValue, long newValue)
        {
            TsChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89e2cbc
        public void AddListeners()
        {
            _tsField.AddListener();
            foreach (BuilderShopSlotModel slot in _slots.Values)
            {
                slot.AddListeners();
            }
        }

        // PORTED_RVA: 0x89e2f58
        public void RemoveListeners()
        {
            _tsField.RemoveListener();
            foreach (BuilderShopSlotModel slot in _slots.Values)
            {
                slot.RemoveListeners();
            }
        }
    }
}
