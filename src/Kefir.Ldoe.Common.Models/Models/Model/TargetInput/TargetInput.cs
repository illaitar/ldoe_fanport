// PORTED_CLASS: Models.Model.TargetInput.TargetInput
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Maths;

namespace Models.Model.TargetInput
{
    public class TargetInput : Framework.Legacy.Ecs.Model.Model, ITargetInput, IModel, IProperty, IIdentified
    {
        private bool _isAirInput;
        private bool _isIndexInput;
        private bool _isPointInput;
        private bool _isInventorySlotIndexInput;
        private bool _isInventorySlotPointInput;
        private int _indexTarget;
        private Vector2D _pointTarget;
        private string _inventoryId;
        private string _slotId;

        // PORTED_RVA: 0x8b38504
        public bool IsHaveInput => _isAirInput || _isIndexInput || _isPointInput || _isInventorySlotIndexInput || _isInventorySlotPointInput;

        // PORTED_RVA: 0x8b3853c
        public bool IsAirInput => _isAirInput;

        // PORTED_RVA: 0x8b38544
        public bool IsIndexInput => _isIndexInput;

        // PORTED_RVA: 0x8b3854c
        public bool IsPointInput => _isPointInput;

        // PORTED_RVA: 0x8b38554
        public bool IsInventorySlotIndexInput => _isInventorySlotIndexInput;

        // PORTED_RVA: 0x8b3855c
        public bool IsInventorySlotPointInput => _isInventorySlotPointInput;

        // PORTED_RVA: 0x8b38564
        public int IndexTarget => _indexTarget;

        // PORTED_RVA: 0x8b3856c
        public Vector2D PointTarget => _pointTarget;

        // PORTED_RVA: 0x8b38574
        public string InventoryId => _inventoryId;

        // PORTED_RVA: 0x8b3857c
        public string SlotId => _slotId;

        // PORTED_RVA: 0x8b384fc
        public TargetInput(string id, IEntity entity)
            : base(id, entity)
        {
        }

        // PORTED_RVA: 0x8b38584
        public void SetAirTarget()
        {
            Clear();
            _isAirInput = true;
        }

        // PORTED_RVA: 0x8b38628
        public void SetIndexTarget(int index)
        {
            Clear();
            _indexTarget = index;
            _isIndexInput = true;
        }

        // PORTED_RVA: 0x8b38654
        public void SetPointTarget(Vector2D point)
        {
            Clear();
            _pointTarget = point;
            _isPointInput = true;
        }

        // PORTED_RVA: 0x8b38684
        public void SetInventorySlotIndexTarget(int index, string inventoryId, string slotId)
        {
            Clear();
            _indexTarget = index;
            _isInventorySlotIndexInput = true;
            _inventoryId = inventoryId;
            _slotId = slotId;
        }

        // PORTED_RVA: 0x8b386dc
        public void SetInventorySlotPointTarget(Vector2D point, string inventoryId, string slotId)
        {
            Clear();
            _isInventorySlotPointInput = true;
            _pointTarget = point;
            _inventoryId = inventoryId;
            _slotId = slotId;
        }

        // PORTED_RVA: 0x8b385a0
        public void Clear()
        {
            _isAirInput = false;
            _isIndexInput = false;
            _isPointInput = false;
            _isInventorySlotIndexInput = false;
            _isInventorySlotPointInput = false;
            _indexTarget = 0;
            _pointTarget = Vector2D.Zero;
            _inventoryId = null;
            _slotId = null;
        }
    }
}
