// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallItemsModel
#pragma warning disable 0414
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Battle.Updater;
using Models.Entities;
using Models.Model.StallDescription;
using Models.Model.StallItem;
using Models.Model.StallItems;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallItemsModel : IStallItemsModel, IEnumerable<IStallItemModel>, IEnumerable
    {
        private readonly IUpdater<IBattleWorldEntity> _updater;
        private readonly IStallItems _stallItems;
        private readonly INow _now;
        private readonly IStallDescription _stallDescription;
        private readonly Dictionary<string, StallItemModel> _stallItemModels = new Dictionary<string, StallItemModel>();
        private readonly ITimers _timers;
        private readonly IStallSlotsModel _slotsModel;
        private IStallItemModel _selectedItem;

        // PORTED_RVA: 0x8a23be8
        // PORTED_RVA: 0x8a23c98
        public event Action<IStallItemModel> ItemFastMoved;

        // PORTED_RVA: 0x8a23d48
        // PORTED_RVA: 0x8a23df8
        public event Action<IStallItemModel> ItemSelected;

        // PORTED_RVA: 0x8a23ea8
        // PORTED_RVA: 0x8a23f58
        public event Action<IStallItemModel> ItemAdded;

        // PORTED_RVA: 0x8a24008
        // PORTED_RVA: 0x8a240b8
        public event Action<IStallItemModel> ItemRemoved;

        // PORTED_RVA: 0x8a243d8
        public IStallItemModel this[string slotId] => _stallItemModels[slotId];

        // PORTED_RVA: 0x8a24aac
        public IStallItemModel SelectedItem => _selectedItem;

        // PORTED_RVA: 0x8a25210
        public string GetNextEmptySlotId
        {
            get
            {
                if (!IsEmptySlotAvailable)
                {
                    throw new InvalidOperationException("Empty slot not found!");
                }

                int index = 0;
                string slotId;
                do
                {
                    slotId = index.ToString();
                    index++;
                }
                while (_stallItemModels.ContainsKey(slotId));

                return slotId;
            }
        }

        // PORTED_RVA: 0x8a252f0
        public bool IsEmptySlotAvailable => _stallItemModels.Count < _stallDescription.SlotsCount;

        // PORTED_RVA: 0x8a24168
        public StallItemsModel(
            IUpdater<IBattleWorldEntity> updater,
            IStallItems stallItems,
            INow now,
            IStallDescription stallDescription,
            ITimers timers,
            IStallSlotsModel slotsModel)
        {
            _updater = updater;
            _stallItems = stallItems;
            _now = now;
            _stallDescription = stallDescription;
            _timers = timers;
            _slotsModel = slotsModel;
        }

        // PORTED_RVA: 0x8a24280
        public void SetSelected(IStallItemModel item)
        {
            if (_selectedItem != item)
            {
                _selectedItem = item;
                ItemSelected?.Invoke(_selectedItem);
            }
        }

        // PORTED_RVA: 0x8a242d8
        public bool Contains(string slotId)
        {
            return _stallItems.Contains(slotId);
        }

        // PORTED_RVA: 0x8a24380
        public void ClearSelection()
        {
            if (_selectedItem != null)
            {
                _selectedItem = null;
                ItemSelected?.Invoke(_selectedItem);
            }
        }

        // PORTED_RVA: 0x8a24430
        private void AddItem(IStallItem stallItem)
        {
            StallItemModel model = new StallItemModel(_updater, stallItem, _stallDescription, _timers, _slotsModel);
            _stallItemModels.Add(stallItem.Id, model);
            model.AddListener();
            model.FastMoved += OnFastMoved;
            ItemAdded?.Invoke(model);
        }

        // PORTED_RVA: 0x8a245ec
        private void RemoveItem(string id)
        {
            StallItemModel model = _stallItemModels[id];
            _stallItemModels.Remove(id);
            model.FastMoved -= OnFastMoved;
            model.RemoveListener();
            if (_selectedItem == model)
            {
                SetSelected(null);
            }

            ItemRemoved?.Invoke(model);
        }

        // PORTED_RVA: 0x8a24724
        private void OnItemAdd(ICollectionModel<IStallItem> _, IStallItem stallItem)
        {
            if (_stallItemModels.TryGetValue(stallItem.Id, out StallItemModel oldModel))
            {
                RemoveItem(stallItem.Id);
                AddItem(stallItem);
                if (oldModel == _selectedItem)
                {
                    _selectedItem = _stallItemModels[stallItem.Id];
                }
            }
            else
            {
                AddItem(stallItem);
            }
        }

        // PORTED_RVA: 0x8a24930
        private void OnFastMoved(IStallItemModel stallItem)
        {
            ItemFastMoved?.Invoke(stallItem);
        }

        // PORTED_RVA: 0x8a2494c
        private void OnItemRemove(ICollectionModel<IStallItem> _, IStallItem stallItem)
        {
            RemoveItem(stallItem.Id);
        }

        // PORTED_RVA: 0x8a249f8
        public IEnumerator<IStallItemModel> GetEnumerator()
        {
            return _stallItemModels.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8a24aa8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8a24ab4
        public void AddListener()
        {
            _stallItems.Added += OnItemAdd;
            _stallItems.Removed += OnItemRemove;
            foreach (IStallItem stallItem in _stallItems)
            {
                AddItem(stallItem);
            }
        }

        // PORTED_RVA: 0x8a24eb0
        public void RemoveListener()
        {
            _stallItems.Added -= OnItemAdd;
            _stallItems.Removed -= OnItemRemove;
            foreach (StallItemModel model in _stallItemModels.Values)
            {
                model.RemoveListener();
                model.FastMoved -= OnFastMoved;
                ItemRemoved?.Invoke(model);
            }

            _stallItemModels.Clear();
        }
    }
}
