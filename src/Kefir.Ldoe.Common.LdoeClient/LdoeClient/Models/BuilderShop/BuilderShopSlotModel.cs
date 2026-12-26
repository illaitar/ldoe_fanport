// PORTED_CLASS: LdoeClient.Models.BuilderShop.BuilderShopSlotModel
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using Models.Model.BuilderShopItemDescription;
using Models.Model.BuilderShopSlot;

namespace LdoeClient.Models.BuilderShop
{
    public class BuilderShopSlotModel
    {
        private readonly IBuilderShopSlot _slot;
        private readonly GenericField<IBuilderShopSlot, int> _indexField;
        private readonly GenericField<IBuilderShopSlot, bool> _isBoughtField;

        // PORTED_RVA: 0x89e347c
        public event Action<bool, bool> IsBoughtChanged;

        // PORTED_RVA: 0x89e35dc
        public event Action<IBuilderShopItemDescription, IBuilderShopItemDescription> ItemChanged;

        // PORTED_RVA: 0x89e2a28
        public string Id => _slot.Id;

        // PORTED_RVA: 0x89e39f8
        public IBuilderShopItemDescription Item => GetItem(_indexField.Value);

        // PORTED_RVA: 0x89e3a28
        public bool IsBought => _isBoughtField.Value;

        // PORTED_RVA: 0x89e3a44
        public bool IsEmpty => _slot.CheckEmpty(_indexField.Value);

        // PORTED_RVA: 0x89e2750
        public BuilderShopSlotModel(IUpdater<IEntity> updater, IBuilderShopSlot slot)
        {
            _slot = slot;
            _indexField = new GenericField<IBuilderShopSlot, int>(
                updater,
                handler => slot.IndexChanged += handler,
                handler => slot.IndexChanged -= handler,
                () => slot.Index);
            _isBoughtField = new GenericField<IBuilderShopSlot, bool>(
                updater,
                handler => slot.IsBoughtChanged += handler,
                handler => slot.IsBoughtChanged -= handler,
                () => slot.IsBought);
        }

        // PORTED_RVA: 0x89e3744
        private void OnIsBoughtChanged(string entityId, bool oldValue, bool newValue)
        {
            IsBoughtChanged?.Invoke(oldValue, newValue);
        }

        // PORTED_RVA: 0x89e376c
        private void OnIndexChanged(string entityId, int oldValue, int newValue)
        {
            ItemChanged?.Invoke(GetItem(oldValue), GetItem(newValue));
        }

        // PORTED_RVA: 0x89e37d4
        private IBuilderShopItemDescription GetItem(int index)
        {
            if (_slot.CheckEmpty(index))
            {
                return null;
            }
            return _slot.Description.Pool[index];
        }

        // PORTED_RVA: 0x89e2e1c
        public void AddListeners()
        {
            _indexField.AddListener();
            _isBoughtField.AddListener();
            _indexField.ValueChanged += OnIndexChanged;
            _isBoughtField.ValueChanged += OnIsBoughtChanged;
        }

        // PORTED_RVA: 0x89e30b8
        public void RemoveListeners()
        {
            _indexField.RemoveListener();
            _isBoughtField.RemoveListener();
            _indexField.ValueChanged -= OnIndexChanged;
            _isBoughtField.ValueChanged -= OnIsBoughtChanged;
        }
    }
}
