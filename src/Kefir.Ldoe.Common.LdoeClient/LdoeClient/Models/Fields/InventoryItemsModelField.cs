// PORTED_CLASS: LdoeClient.Models.Fields.InventoryItemsModelField
using System.Collections.Generic;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.InventoryItemsModel;

namespace LdoeClient.Models.Fields
{
    public class InventoryItemsModelField : Field<IEnumerable<KeyValuePair<string, int>>>, IInventoryItemsModelField, IField<IEnumerable<KeyValuePair<string, int>>>, IListener
    {
        private readonly IInventoryItemsModel _model;
        private long _lastTs;

        // PORTED_RVA: 0x89accd4
        public override IEnumerable<KeyValuePair<string, int>> Value => _model.Items;

        // PORTED_RVA: 0x89ac86c
        public InventoryItemsModelField(IUpdater<IBattleCharacterEntity> updater, IInventoryItemsModel model) : base(updater)
        {
            _model = model;
            _lastTs = model.Ts;
        }

        // PORTED_RVA: 0x89ac958
        private void OnItemsChanged(IInventoryItemsModel model)
        {
            if (_model.Ts > _lastTs)
            {
                MarkDirty(Value);
                _lastTs = model.Ts;
            }
        }

        // PORTED_RVA: 0x89acab0
        public override void AddListener()
        {
            _model.ItemsChanged += OnItemsChanged;
            base.AddListener();
        }

        // PORTED_RVA: 0x89acbc0
        public override void RemoveListener()
        {
            _model.ItemsChanged -= OnItemsChanged;
            base.RemoveListener();
        }
    }
}
