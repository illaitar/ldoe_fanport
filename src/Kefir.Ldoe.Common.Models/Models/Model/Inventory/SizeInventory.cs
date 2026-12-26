// PORTED_CLASS: Models.Model.Inventory.SizeInventory
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.Inventory
{
    public class SizeInventory : Inventory<ISizeInventoryDescription>, ISizeInventory, IInventory, IDescribedModel<IInventoryDescription>, IModel, IProperty, IIdentified, IDescribed<IInventoryDescription>
    {
        private readonly IList<string> _slotIdCache;
        private readonly IntProperty _size = new IntProperty("size", 0);
        private readonly IntProperty _grade = new IntProperty("grade", 0);
        private readonly IntProperty _unlockedSlots = new IntProperty("unlocked_slots", 0);
        private readonly ICollection<string> _keys = new HashSet<string>();
        private readonly ICollection<string> _unlockedSlotIds = new HashSet<string>();

        // PORTED_RVA: 0x8ba6b30
        // PORTED_RVA: 0x8ba6bcc
        public event SizeChangedHandler SizeChanged;

        // PORTED_RVA: 0x8ba6c68
        // PORTED_RVA: 0x8ba6d04
        public event GradeChangedHandler GradeChanged;

        // PORTED_RVA: 0x8ba72fc
        public override IEnumerable<string> Keys => _keys;

        // PORTED_RVA: 0x8ba73b0
        public override int Size => Description.Size + _size.Value;

        // PORTED_RVA: 0x8ba7470
        public override int UnlockedSlotsCount => Description.LockableSlots ? _unlockedSlots.Value : Size;

        // PORTED_RVA: 0x8ba80f4
        public int MaxGrade => Description.Grades.Count;

        // PORTED_RVA: 0x8ba820c
        public int CurrentGrade => _grade.Value;

        // PORTED_RVA: 0x8ba6da0
        public SizeInventory(string id, IEntity entity, ISizeInventoryDescription description, IList<string> slotIdCache)
            : base(id, entity, description, slotId => description.Slot)
        {
            _slotIdCache = slotIdCache;
            _data.AddProperty(_size);
            _data.AddProperty(_grade);
            _data.AddProperty(_unlockedSlots);
            _size.Updated += OnSizeUpdated;
            _grade.Updated += OnGradeUpdated;
            _unlockedSlots.Updated += OnUnlockedSlotsUpdated;
            UpdateKeys();
            UpdateUnlockedSlots();
        }

        // PORTED_RVA: 0x8ba7304
        public override bool Contains(string slotId)
        {
            return _keys.Contains(slotId);
        }

        // PORTED_RVA: 0x8ba7550
        public override bool IsSlotLocked(string slotId)
        {
            return Description.LockableSlots && CheckSlotLocked(slotId);
        }

        // PORTED_RVA: 0x8ba7618
        private bool CheckSlotLocked(string slotId)
        {
            return !_unlockedSlotIds.Contains(slotId);
        }

        // PORTED_RVA: 0x8ba76d0
        private void OnSizeUpdated(int oldValue, int newValue)
        {
            UpdateKeys();
            CallSizeChanged(Description.Size + oldValue, Description.Size + newValue);
        }

        // PORTED_RVA: 0x8ba7854
        private void OnGradeUpdated(int oldValue, int newValue)
        {
            CallGradeChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8ba788c
        private void OnUnlockedSlotsUpdated(int oldValue, int newValue)
        {
            UpdateUnlockedSlots();
            CallLockedSlotsChanged();
        }

        // PORTED_RVA: 0x8ba71e0
        private void UpdateKeys()
        {
            UpdateSlots(_keys, Description.Size + _size.Value);
        }

        // PORTED_RVA: 0x8ba72ac
        private void UpdateUnlockedSlots()
        {
            UpdateSlots(_unlockedSlotIds, _unlockedSlots.Value);
        }

        // PORTED_RVA: 0x8ba78dc
        private void UpdateSlots(ICollection<string> slotsCollection, int newSize)
        {
            int count = slotsCollection.Count;
            UpdateSlotIdCache(newSize);
            for (int i = count; i < newSize; i++)
            {
                slotsCollection.Add(_slotIdCache[i]);
            }

            for (int i = count - 1; i >= newSize; i--)
            {
                slotsCollection.Remove(_slotIdCache[i]);
            }
        }

        // PORTED_RVA: 0x8ba7b88
        private void UpdateSlotIdCache(int newSize)
        {
            for (int i = _slotIdCache.Count; i < newSize; i++)
            {
                _slotIdCache.Add(GetSlotId(i));
            }
        }

        // PORTED_RVA: 0x8ba7ccc
        private string GetSlotId(int index)
        {
            return Convert.ToString(index);
        }

        // PORTED_RVA: 0x8ba7d24
        public bool CheckGrade(IEntity entity)
        {
            if (_grade.Value >= Description.Grades.Count)
            {
                return false;
            }

            return Description.CheckGrade(entity, Description.Grades[_grade.Value]);
        }

        // PORTED_RVA: 0x8ba7fd0
        public ISizeInventoryGradeDescription GetGradeDescription(int grade)
        {
            return Description.Grades[grade];
        }

        // PORTED_RVA: 0x8ba7830
        private void CallSizeChanged(int oldSize, int newSize)
        {
            if (oldSize != newSize)
            {
                SizeChanged?.Invoke(oldSize, newSize);
            }
        }

        // PORTED_RVA: 0x8ba7870
        private void CallGradeChanged(int oldGrade, int newGrade)
        {
            GradeChanged?.Invoke(oldGrade, newGrade);
        }
    }
}
