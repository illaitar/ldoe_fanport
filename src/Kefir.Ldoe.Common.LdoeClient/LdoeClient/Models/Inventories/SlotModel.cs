// PORTED_CLASS: LdoeClient.Models.Inventories.SlotModel
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Utils;
using Models.Model.Business;
using Models.Model.ClanCoop;
using Models.Model.Inventory;
using Models.Model.InventoryItem;
using Models.Model.SelectedBattleAgent;
using Models.Model.Slot;
using Models.Model.Spell;

namespace LdoeClient.Models.Inventories
{
    public class SlotModel : FieldsModel, ISlotModel
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly IInventory _inventory;
        private readonly string _id;
        private readonly IBusinessGradeChecker _businessGradeChecker;
        private readonly ISlotDescription _slotDescription;
        private IInventoryItemDescription _itemDescription;
        private int _amount;
        private int _durability;
        private bool _isPredicted;
        private long _predictDiffTs;
        private bool _isLockedInStall;
        private ISlotField _slotField;

        // PORTED_RVA: 0x898a368
        // PORTED_RVA: 0x898a404
        public event NumberChangeEventHandler AmountChanged;

        // PORTED_RVA: 0x898a4a0
        // PORTED_RVA: 0x898a53c
        public event NumberChangeEventHandler DurabilityChanged;

        // PORTED_RVA: 0x898a5d8
        // PORTED_RVA: 0x898a674
        public event ItemDescriptionEventHandler ItemDescriptionChanged;

        // PORTED_RVA: 0x898a710
        // PORTED_RVA: 0x898a7ac
        public event Action PredictionChanged;

        // PORTED_RVA: 0x898a848
        // PORTED_RVA: 0x898a8e4
        public event Action UsePredicted;

        // PORTED_RVA: 0x898a980
        // PORTED_RVA: 0x898aa30
        public event Action<ISlotModel> FastMoved;

        // PORTED_RVA: 0x898aae0
        // PORTED_RVA: 0x898ab7c
        public event Action LockedInStallChanged;

        // PORTED_RVA: 0x898ac18
        // PORTED_RVA: 0x898acc8
        public event Action<long, ISpellDescription> SpellCastStarted;

        // PORTED_RVA: 0x898ad78
        // PORTED_RVA: 0x898ae14
        public event Action SpellCastCompleted;

        // PORTED_RVA: 0x898aeb0
        // PORTED_RVA: 0x898af4c
        public event Action SpellCastStopped;

        // PORTED_RVA: 0x898cdbc
        public bool IsFullDurability => (float)_durability / (float)_itemDescription.MaxDurability >= 1f;

        // PORTED_RVA: 0x898ce80
        public bool IsLowDurability => (float)_durability / (float)_itemDescription.MaxDurability <= 0.25f;

        // PORTED_RVA: 0x898cf44
        // PORTED_RVA: 0x898cf4c
        public bool IsLockedInStall
        {
            get => _isLockedInStall;
            set
            {
                if (_isLockedInStall != value)
                {
                    _isLockedInStall = value;
                    LockedInStallChanged?.Invoke();
                }
            }
        }

        // PORTED_RVA: 0x898cf7c
        public string Id => _id;

        // PORTED_RVA: 0x898cf84
        public ISlotDescription SlotDescription => _slotDescription;

        // PORTED_RVA: 0x898cf8c
        public bool IsPredicted => _isPredicted;

        // PORTED_RVA: 0x898cf94
        public IInventoryItemDescription ItemDescription => _itemDescription;

        // PORTED_RVA: 0x898cf9c
        public int Amount => _amount;

        // PORTED_RVA: 0x898cfa4
        public int Durability => _durability;

        // PORTED_RVA: 0x898cb9c
        public bool IsLocked => _inventory.IsSlotLocked(_id);

        // PORTED_RVA: 0x898afe8
        public SlotModel(
            IUpdater<IEntity> updater,
            IInventory inventory,
            string id,
            IBusinessGradeChecker businessGradeChecker)
        {
            _updater = updater;
            _updater.Updated += OnUpdated;
            _inventory = inventory;
            _id = id;
            _businessGradeChecker = businessGradeChecker;
            _slotDescription = _inventory.GetSlotDescription(id);
            if (!_inventory.IsEmpty(id))
            {
                IReadOnlySlot slot = inventory.GetSlot(id);
                _slotField = CreateItemField(slot);
                _itemDescription = slot.ItemDescription;
                _amount = slot.Amount;
                _durability = slot.Durability;
            }
        }

        // PORTED_RVA: 0x898b414
        private ISlotField CreateItemField(IReadOnlySlot slot)
        {
            var slotField = new SlotField(_updater, slot);
            slotField.AddListener();
            slotField.ValueChanged += OnItemFieldValueChanged;
            return slotField;
        }

        // PORTED_RVA: 0x898b504
        private void RemoveItemField()
        {
            _slotField.ValueChanged -= OnItemFieldValueChanged;
            _slotField.RemoveListener();
            _slotField = null;
        }

        // PORTED_RVA: 0x898b684
        private void OnItemFieldValueChanged(string entityId, IInventoryItemDescription oldItem, IInventoryItemDescription newItem)
        {
            ResetPrediction();
        }

        // PORTED_RVA: 0x898b688
        public void ResetPrediction()
        {
            if (_inventory.IsEmpty(_id))
            {
                ClearSlot();
            }
            else
            {
                SetSlot();
            }
        }

        // PORTED_RVA: 0x898b788
        private void SetSlot()
        {
            SetPrediction(false);
            IReadOnlySlot slot = _inventory.GetSlot(_id);
            if (_slotField == null)
            {
                _slotField = CreateItemField(slot);
            }

            SetItemDescription(slot.ItemDescription);
            SetAmount(slot.Amount);
            SetDurability(slot.Durability);
        }

        // PORTED_RVA: 0x898b750
        private void ClearSlot()
        {
            SetPrediction(false);
            if (_slotField != null)
            {
                RemoveItemField();
            }

            SetItemDescription(null);
            _amount = 0;
            _durability = 0;
        }

        // PORTED_RVA: 0x898b9bc
        private void SetPrediction(bool value)
        {
            if (_isPredicted == value)
            {
                return;
            }

            _isPredicted = value;
            if (!value)
            {
                _predictDiffTs = 0L;
            }

            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "SlotModel.PredictionChanged id={0} _isPredicted={1}", _id, _isPredicted);
            PredictionChanged?.Invoke();
        }

        // PORTED_RVA: 0x898bdd8
        private void SetAmount(int amount)
        {
            if (_amount == amount)
            {
                return;
            }

            int oldAmount = _amount;
            _amount = amount;
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "SlotModel.AmountChanged id={0} old={1} new={2}", _id, oldAmount, amount);
            AmountChanged?.Invoke(this, oldAmount, amount);
        }

        // PORTED_RVA: 0x898bf7c
        private void SetDurability(int durability)
        {
            if (_durability == durability)
            {
                return;
            }

            int oldDurability = _durability;
            _durability = durability;
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "SlotModel.DurabilityChanged id={0} old={1} new={2}", _id, oldDurability, durability);
            DurabilityChanged?.Invoke(this, oldDurability, durability);
        }

        // PORTED_RVA: 0x898bb14
        private void SetItemDescription(IInventoryItemDescription itemDescription)
        {
            if (_itemDescription == itemDescription)
            {
                return;
            }

            IInventoryItemDescription oldItem = _itemDescription;
            _itemDescription = itemDescription;
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "SlotModel.ItemDescriptionChanged id={0} old={1} new={2}", _id, oldItem?.Id, itemDescription?.Id);
            ItemDescriptionChanged?.Invoke(this, oldItem, itemDescription);
        }

        // PORTED_RVA: 0x898c120
        public void AddItem(IInventory inventory, IReadOnlySlot slot)
        {
            ResetPrediction();
        }

        // PORTED_RVA: 0x898c124
        public void RemoveItem(IInventory inventory, IReadOnlySlot slot)
        {
            ClearSlot();
        }

        // PORTED_RVA: 0x898c128
        public void PredictSetItemDescription(IInventoryItemDescription itemDescription)
        {
            SetPrediction(true);
            SetItemDescription(itemDescription);
        }

        // PORTED_RVA: 0x898c154
        public void PredictUnsetItemDescription()
        {
            SetPrediction(true);
        }

        // PORTED_RVA: 0x898c15c
        public void PredictItemAmount(int amount)
        {
            SetPrediction(true);
            SetAmount(amount);
        }

        // PORTED_RVA: 0x898c188
        public void PredictItemDurability(int durability)
        {
            SetPrediction(true);
            SetDurability(durability);
        }

        // PORTED_RVA: 0x898c1b4
        public void PredictUseItem(int count)
        {
            SetPrediction(true);
            SetAmount(_amount - count);
            UsePredicted?.Invoke();
        }

        // PORTED_RVA: 0x898c208
        public void StartSpellCastItem(long startTs, ISpellDescription spellDescription)
        {
            if (!_isPredicted)
            {
                SetPrediction(true);
            }

            SpellCastStarted?.Invoke(startTs, spellDescription);
        }

        // PORTED_RVA: 0x898c264
        public void CompleteSpellCastItem()
        {
            if (_isPredicted)
            {
                SetPrediction(false);
            }

            SpellCastCompleted?.Invoke();
        }

        // PORTED_RVA: 0x898c2a4
        public void StopSpellCastItem()
        {
            if (_isPredicted)
            {
                ResetPrediction();
            }

            SpellCastStopped?.Invoke();
        }

        // PORTED_RVA: 0x898c2e0
        private void OnUpdated(long ts)
        {
            if (_isPredicted && _predictDiffTs > 0 && ts > _predictDiffTs)
            {
                ResetPrediction();
            }
        }

        // PORTED_RVA: 0x898c304
        public void SetPredictDiffTs(long ts)
        {
            _predictDiffTs = ts;
        }

        // PORTED_RVA: 0x898c30c
        public int GetAmountToMove(IInventoryItemDescription item, int amount)
        {
            int available = _slotField == null ? item.Size : _itemDescription.Size - _amount;
            return amount <= available ? amount : available;
        }

        // PORTED_RVA: 0x898c440
        public bool CheckMoveItem(IInventoryItemDescription item)
        {
            if (!CheckInteract() || !CheckPutItem(item))
            {
                return false;
            }

            if (_slotField == null)
            {
                return true;
            }

            return CheckAdd(item);
        }

        // PORTED_RVA: 0x898c594
        public bool CheckAdd(IInventoryItemDescription item)
        {
            if (_itemDescription != item || !CheckBusinessGrade())
            {
                return false;
            }

            if (_itemDescription.HasDurability)
            {
                return false;
            }

            return _amount < _itemDescription.Size;
        }

        // PORTED_RVA: 0x898c4cc
        public bool CheckPutItem(IInventoryItemDescription item)
        {
            return CheckBusinessGrade() && _slotDescription.CheckItem(item);
        }

        // PORTED_RVA: 0x898c884
        public bool CheckUseItem()
        {
            return CheckInteract() && _itemDescription != null && _itemDescription.Usable;
        }

        // PORTED_RVA: 0x898c940
        public bool CheckUseItemOnMap()
        {
            return CheckInteract() && _itemDescription != null && _itemDescription.UsableOnMap;
        }

        // PORTED_RVA: 0x898c9fc
        public bool CheckSpellCastItem(ISpellDescription spell)
        {
            return CheckInteract() && _itemDescription != null && _itemDescription.CheckUseSpell(spell);
        }

        // PORTED_RVA: 0x898cac0
        public bool CheckSplit()
        {
            return CheckInteract() && _itemDescription != null && _itemDescription.IsStackable && _amount > 1;
        }

        // PORTED_RVA: 0x898cb88
        public int GetSplitAmount()
        {
            return _amount / 2;
        }

        // PORTED_RVA: 0x898c49c
        private bool CheckInteract()
        {
            return !_isPredicted && !IsLocked && CheckBusinessGrade();
        }

        // PORTED_RVA: 0x898c6d0
        public bool IsSameItem(IInventoryItemDescription itemDescription)
        {
            return _itemDescription == itemDescription;
        }

        // PORTED_RVA: 0x898cc48
        public bool IsEqualItem(ISlotModel otherSlot)
        {
            return _itemDescription == otherSlot.ItemDescription && _durability == otherSlot.Durability;
        }

        // PORTED_RVA: 0x898cd6c
        public void FastMove()
        {
            if (_itemDescription != null && CheckInteract())
            {
                FastMoved?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x898cdac
        public bool IsEmpty()
        {
            return _itemDescription == null;
        }

        // PORTED_RVA: 0x898c6e0
        public bool CheckBusinessGrade()
        {
            return !_slotDescription.IsBusinessLocked ||
                IsCoopLocation() ||
                _businessGradeChecker.CheckGradeFinished(_slotDescription.RequiredBusinessGrade);
        }

        // PORTED_RVA: 0x898cfac
        private bool IsCoopLocation()
        {
            if (!_updater.Entity.TryGet<ISelectedBattleAgent>("battle_agent", out var battleAgent))
            {
                return false;
            }

            string battleId = battleAgent.Value.BattleDescription.Id;
            return _updater.Entity.Context.References.Get<ClanCoopDescription>("clan_coop")["default"].IsCoopLocation(battleId);
        }

        // PORTED_RVA: 0x898d524
        public void Dispose()
        {
            _updater.Updated -= OnUpdated;
            if (_slotField != null)
            {
                RemoveItemField();
            }
        }
    }
}
