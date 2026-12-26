// PORTED_CLASS: LdoeClient.Models.Inventories.SizeInventoryModel
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Utils;
using Models.Model.Business;
using Models.Model.Inventory;

namespace LdoeClient.Models.Inventories
{
    public class SizeInventoryModel : InventoryModel<ISizeInventory>, ISizeInventoryModel, IInventoryModel
    {
        private readonly ISizeInventory _sizeInventory;
        private readonly SizeInventoryField _sizeInventoryField;

        // PORTED_RVA: 0x8989568
        // PORTED_RVA: 0x8989604
        public event global::Models.Model.Inventory.SizeChangedHandler SizeChanged;

        // PORTED_RVA: 0x89896a0
        // PORTED_RVA: 0x898973c
        public event GradeChangedHandler GradeChanged;

        // PORTED_RVA: 0x8989eb0
        public int CurrentGrade => _sizeInventory.CurrentGrade;

        // PORTED_RVA: 0x8989f54
        public int MaxGrade => _sizeInventory.MaxGrade;

        // PORTED_RVA: 0x8989ff8
        public bool IsConsistencySize => _sizeInventory.Size == _slots.Count;

        // PORTED_RVA: 0x89869dc
        public SizeInventoryModel(
            string entityId,
            IUpdater<IEntity> updater,
            ISizeInventory inventory,
            LogChannel logChannel,
            IBusinessGradeChecker businessGradeChecker)
            : base(entityId, updater, inventory, logChannel, businessGradeChecker)
        {
            _sizeInventory = inventory;
            _sizeInventoryField = new SizeInventoryField(updater, inventory);
        }

        // PORTED_RVA: 0x89897d8
        protected override void OnInit()
        {
            _sizeInventory.GradeChanged += OnInventoryGradeChanged;
            _sizeInventoryField.AddListener();
            _sizeInventoryField.SizeChanged += OnInventorySizeChanged;
            _sizeInventoryField.SlotAdded += OnSlotAdded;
            _sizeInventoryField.SlotRemoved += OnSlotRemoved;
        }

        // PORTED_RVA: 0x89899f0
        public bool CheckGrade(IEntity entity)
        {
            return _sizeInventory.CheckGrade(entity);
        }

        // PORTED_RVA: 0x8989a9c
        private void OnInventorySizeChanged(int oldSize, int newSize)
        {
            if (oldSize < newSize)
            {
                for (int i = oldSize; i < newSize; i++)
                {
                    string id = i.ToString();
                    if (!_slots.ContainsKey(id))
                    {
                        _slots.Add(id, CreateSlot(id));
                    }
                }
            }
            else
            {
                if (oldSize <= newSize)
                {
                    return;
                }

                for (int i = oldSize - 1; i >= newSize; i--)
                {
                    DeleteSlot(i.ToString());
                }
            }

            CallSizeChanged(oldSize, newSize);
        }

        // PORTED_RVA: 0x8989cac
        private void DeleteSlot(string id)
        {
            DisposeSlot(_slots[id]);
            _slots.Remove(id);
        }

        // PORTED_RVA: 0x8989c90
        private void CallSizeChanged(int old, int newSize)
        {
            SizeChanged?.Invoke(old, newSize);
        }

        // PORTED_RVA: 0x8989de8
        private void OnInventoryGradeChanged(int oldGrade, int newGrade)
        {
            GradeChanged?.Invoke(oldGrade, newGrade);
        }

        // PORTED_RVA: 0x8989e04
        public ISizeInventoryGradeDescription GetGradeDescription(int grade)
        {
            return _sizeInventory.GetGradeDescription(grade);
        }

        // PORTED_RVA: 0x898a120
        public override void Dispose()
        {
            _sizeInventoryField.RemoveListener();
            _sizeInventoryField.Clear();
            _sizeInventoryField.SizeChanged -= OnInventorySizeChanged;
            _sizeInventoryField.SlotAdded -= OnSlotAdded;
            _sizeInventoryField.SlotRemoved -= OnSlotRemoved;
            _sizeInventory.GradeChanged -= OnInventoryGradeChanged;
            base.Dispose();
        }
    }
}
