// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EquipCellContainStackRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EquipCellContainStackRequirementObserver : RequirementObserver<EquipCellContainStackRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x478e5c4
        public EquipCellContainStackRequirementObserver(IEntity entity, EquipCellContainStackRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478e624
        protected override void OnAttach()
        {
            _state = Check();
            IInventory inventory = _entity.Get<IInventories>("equip").InventoryParts[0];
            if (_requirement.CellIndex < inventory.Cells.Count)
            {
                _cell = inventory.Cells[_requirement.CellIndex];
                _cell.Changed += OnCellChanged;
            }
        }

        // PORTED_RVA: 0x478e9cc
        private void OnCellChanged(IInventoryCell cell)
        {
            bool state = Check();
            if (_state != state)
            {
                _state = state;
                if (state)
                {
                    CallCompleted();
                }
                else
                {
                    CallIncompleted();
                }
            }
        }

        // PORTED_RVA: 0x478ea80
        protected override void OnDetach()
        {
            if (_cell != null)
            {
                _cell.Changed -= OnCellChanged;
            }
        }
    }
}
