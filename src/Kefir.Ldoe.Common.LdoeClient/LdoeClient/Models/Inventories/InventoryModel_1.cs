// PORTED_CLASS: LdoeClient.Models.Inventories.InventoryModel`1
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Ecs.Collection;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.DelayEvents;
using LdoeClient.Models.Fields;
using LdoeClient.Utils;
using Models.Model.Business;
using Models.Model.DescribedLong;
using Models.Model.Inventory;
using Models.Model.InventoryItem;
using Models.Model.Long;
using Models.Model.Slot;
using Models.Model.Spell;
using Models.UserEquipController;

namespace LdoeClient.Models.Inventories
{
    public abstract class InventoryModel<T> : IInventoryModel where T : IInventory
    {
        protected readonly T _inventory;
        private readonly string _entityId;
        private readonly IUpdater<IEntity> _updater;
        private readonly LogChannel _logChannel;
        private readonly IBusinessGradeChecker _businessGradeChecker;
        private readonly LongTsModel _expirationTs;
        private readonly InventoryLockedSlotsDelayEvent _lockedSlotsDelayEvent;
        private readonly UserEquipController _userEquipController;
        protected readonly IDictionary<string, ISlotModel> _slots = new Dictionary<string, ISlotModel>();

        // PORTED_RVA: 0x6de5560
        // PORTED_RVA: 0x6de55fc
        public event Action Emptied;

        // PORTED_RVA: 0x6de5698
        // PORTED_RVA: 0x6de5734
        public event Action Changed;

        // PORTED_RVA: 0x6de57d0
        // PORTED_RVA: 0x6de5880
        public event Action<InventorySlotValue> FastMoved;

        // PORTED_RVA: 0x6de5930
        // PORTED_RVA: 0x6de59cc
        public event Action LockedSlotsChanged;

        // PORTED_RVA: 0x6de99a8
        public int Size => _inventory.Size;

        // PORTED_RVA: 0x6de9cf4
        public string Id => _inventory.Id;

        // PORTED_RVA: 0x6de9d94
        public string EntityId => _entityId;

        // PORTED_RVA: 0x6de9d9c
        public IEnumerable<ISlotModel> Slots => _slots.Values;

        // PORTED_RVA: 0x6de9e40
        public long BindTs => _inventory.Description.AccessBinded ? _updater.Entity.Get<ILong>("bind_ts").Value : 0L;

        // PORTED_RVA: 0x6dea104
        public bool HasLockedCollection => _inventory.Description.LockedCollection != null;

        // PORTED_RVA: 0x6dea228
        public IInventoryDescription Description => _inventory.Description;

        // PORTED_RVA: 0x6dea2c8
        public IInventory InventoryForServerModel => _inventory;

        // PORTED_RVA: 0x6dea2d0
        public bool IsExpired => _inventory.Description.CheckLockedByTs(_updater.Entity, _inventory);

        // PORTED_RVA: 0x6dea470
        public ILongTsModel ExpirationTs => _expirationTs;

        // PORTED_RVA: 0x6dea478
        public int Count => _inventory.Count;

        // PORTED_RVA: 0x6dea51c
        public int GearScore => _userEquipController.GearScore;

        // PORTED_RVA: 0x6dea534
        public int UnlockedSlotsCount => _inventory.UnlockedSlotsCount;

        // PORTED_RVA: 0x6dea5d8
        public bool IsAnySlotsUnlocked => _inventory.UnlockedSlotsCount > 0;

        // PORTED_RVA: 0x6de5a68
        protected InventoryModel(
            string entityId,
            IUpdater<IEntity> updater,
            T inventory,
            LogChannel logChannel,
            IBusinessGradeChecker businessGradeChecker)
        {
            _entityId = entityId;
            _updater = updater;
            _inventory = inventory;
            _businessGradeChecker = businessGradeChecker;
            _logChannel = logChannel;

            LongField lockedTsField = inventory.Description.CheckInventoryCanBeLocked()
                ? new LongField(updater, updater.Entity.Get<IModels<IDescribedLong>>("longs")[inventory.Description.LockedTs.Id])
                : null;
            _expirationTs = new LongTsModel(lockedTsField, updater.Entity.Context.Timers);
            _lockedSlotsDelayEvent = new InventoryLockedSlotsDelayEvent(updater, _inventory);
            _userEquipController = new UserEquipController(_inventory);
        }

        // PORTED_RVA: 0x6de6170
        public void Init()
        {
            OnInit();
            _expirationTs.AddListeners();
            _lockedSlotsDelayEvent.Changed += OnLockedSlotsChanged;
            _lockedSlotsDelayEvent.AddListeners();
            foreach (var key in _inventory.Keys)
            {
                _slots.Add(key, CreateSlot(key));
            }
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x6de65c0
        public ISlotModel GetSlotForPutItem(IInventoryItemDescription item)
        {
            if (!CheckPut() || IsExpired)
            {
                return null;
            }

            ISlotModel candidate = null;
            foreach (var slot in _slots.Values)
            {
                if (!CheckSlotInteract(slot) || !slot.CheckPutItem(item))
                {
                    continue;
                }

                if (slot.IsEmpty())
                {
                    return slot;
                }

                if (candidate == null)
                {
                    candidate = slot;
                }
            }

            return candidate;
        }

        // PORTED_RVA: 0x6de6a14
        public IEnumerable<ISlotModel> GetSlotsForPutItem(IInventoryItemDescription item)
        {
            var result = new List<ISlotModel>();
            if (!CheckPut() || IsExpired)
            {
                return result;
            }

            foreach (var slot in _slots.Values)
            {
                if (CheckSlotInteract(slot) && slot.CheckPutItem(item))
                {
                    result.Add(slot);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x6de6ea0
        public ISlotModel GetSlotForItem(IInventoryItemDescription item)
        {
            if (!CheckPut() || IsExpired)
            {
                return null;
            }

            ISlotModel emptySlot = null;
            foreach (var slot in _slots.Values)
            {
                if (!CheckSlotInteract(slot) || !slot.CheckPutItem(item))
                {
                    continue;
                }

                if (slot.IsEmpty())
                {
                    if (emptySlot == null)
                    {
                        emptySlot = slot;
                    }

                    continue;
                }

                if (slot.CheckAdd(item))
                {
                    return slot;
                }
            }

            return emptySlot;
        }

        // PORTED_RVA: 0x6de7368
        public ISlotModel GetEmptySlotForItem(IInventoryItemDescription item)
        {
            if (!CheckPut() || IsExpired)
            {
                return null;
            }

            foreach (var slot in _slots.Values)
            {
                if (slot.IsEmpty() && slot.CheckPutItem(item) && CheckSlotInteract(slot))
                {
                    return slot;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x6de77b0
        public bool TryGetSlotForStallItem(IInventoryItemDescription item, int amount, out ISlotModel slotModel)
        {
            slotModel = Slots.FirstOrDefault(slot =>
                !slot.IsPredicted &&
                (slot.IsEmpty() || (slot.ItemDescription == item && amount <= slot.ItemDescription.Size - slot.Amount)));
            return slotModel != null;
        }

        // PORTED_RVA: 0x6de78dc
        public bool CheckPutItem(IInventoryItemDescription item, int amount)
        {
            int capacity = 0;
            foreach (var slot in _slots.Values)
            {
                if (!CheckSlotInteract(slot) || !slot.CheckPutItem(item))
                {
                    continue;
                }

                if (slot.IsEmpty())
                {
                    capacity += item.Size;
                }
                else if (slot.IsSameItem(item))
                {
                    capacity += item.Size - slot.Amount;
                }
            }

            return CheckPut() && !IsExpired && capacity >= amount;
        }

        // PORTED_RVA: 0x6de7f18
        protected ISlotModel CreateSlot(string slotId)
        {
            ISlotModel slot = new SlotModel(_updater, _inventory, slotId, _businessGradeChecker);
            slot.FastMoved += OnFastMoved;
            return slot;
        }

        // PORTED_RVA: 0x6de8060
        protected void DisposeSlot(ISlotModel slot)
        {
            slot.FastMoved -= OnFastMoved;
            slot.Dispose();
        }

        // PORTED_RVA: 0x6de81a8
        public bool ContainsSlot(string slotId)
        {
            return _slots.ContainsKey(slotId);
        }

        // PORTED_RVA: 0x6de8254
        public bool CheckTake()
        {
            return _inventory.Description.Take;
        }

        // PORTED_RVA: 0x6de8368
        public bool CheckPut()
        {
            return _inventory.Description.Put;
        }

        // PORTED_RVA: 0x6de8480
        public bool CheckUse(string slotId)
        {
            ISlotModel slot = _slots[slotId];
            return _inventory.Description.Use && slot.CheckUseItem();
        }

        // PORTED_RVA: 0x6de86a0
        public bool CheckUseOnMap(string slotId)
        {
            ISlotModel slot = _slots[slotId];
            return _inventory.Description.Use && slot.CheckUseItemOnMap();
        }

        // PORTED_RVA: 0x6de88c0
        public bool CheckSpellCast(string slotId, ISpellDescription spell)
        {
            ISlotModel slot = _slots[slotId];
            return _inventory.Description.Use && slot.CheckSpellCastItem(spell);
        }

        // PORTED_RVA: 0x6de8af4
        public bool CheckSplit(string slotId)
        {
            ISlotModel slot = _slots[slotId];
            return CheckTake() && slot.CheckSplit() && GetEmptySlotForItem(slot.ItemDescription) != null;
        }

        // PORTED_RVA: 0x6de8cb8
        protected void OnSlotAdded(IInventory inventory, IReadOnlySlot slot)
        {
            ClientLogger.LogFormat(_logChannel, "AddItem slotid: {0}", slot.Id);
            _slots[slot.Id].AddItem(inventory, slot);
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x6de8f90
        protected void OnSlotRemoved(IInventory inventory, IReadOnlySlot slot)
        {
            ClientLogger.LogFormat(_logChannel, "RemoveItem slotid: {0}", slot.Id);
            _slots[slot.Id].RemoveItem(inventory, slot);
            Changed?.Invoke();
            if (_inventory.Count == 0)
            {
                Emptied?.Invoke();
            }
        }

        // PORTED_RVA: 0x6de92fc
        public bool CheckInteract(IEntity entity, IEntity inventoryEntity)
        {
            return _inventory.Description.CheckInteract(entity, inventoryEntity, _inventory);
        }

        // PORTED_RVA: 0x6de9434
        public ISlotModel GetSlot(string id)
        {
            return _slots[id];
        }

        // PORTED_RVA: 0x6de94dc
        public bool HasAmount(IInventoryItemDescription item, int amount)
        {
            return GetAmount(item) >= amount;
        }

        // PORTED_RVA: 0x6de9504
        public int GetAmount(IInventoryItemDescription item)
        {
            return _slots.Values
                .Where(slot => !slot.IsPredicted && slot.IsSameItem(item))
                .Aggregate(0, (counter, slot) => counter + slot.Amount);
        }

        // PORTED_RVA: 0x6de97c0
        public bool CheckMoveItem(ISlotModel fromSlot, ISlotModel toSlot)
        {
            return toSlot.IsEmpty() && !fromSlot.IsEmpty() && CheckSlotInteract(fromSlot) && toSlot.CheckPutItem(fromSlot.ItemDescription);
        }

        // PORTED_RVA: 0x6de9a4c
        public bool IsEmpty()
        {
            return _inventory.IsEmpty();
        }

        // PORTED_RVA: 0x6de9af0
        private bool CheckSlotInteract(ISlotModel slot)
        {
            return !slot.IsPredicted && !slot.IsLocked;
        }

        // PORTED_RVA: 0x6de9c04
        private void OnFastMoved(ISlotModel slot)
        {
            if (CheckTake() && !IsExpired)
            {
                CallFastMoved(slot);
            }
        }

        // PORTED_RVA: 0x6de9c48
        private void CallFastMoved(ISlotModel slot)
        {
            FastMoved?.Invoke(new InventorySlotValue(this, slot));
        }

        // PORTED_RVA: 0x6de9cd8
        private void OnLockedSlotsChanged()
        {
            LockedSlotsChanged?.Invoke();
        }

        // PORTED_RVA: 0x6dea688
        public virtual void Dispose()
        {
            foreach (var slot in _slots.Values)
            {
                DisposeSlot(slot);
            }

            _expirationTs.RemoveListeners();
            _lockedSlotsDelayEvent.Changed -= OnLockedSlotsChanged;
            _lockedSlotsDelayEvent.RemoveListeners();
        }
    }
}
