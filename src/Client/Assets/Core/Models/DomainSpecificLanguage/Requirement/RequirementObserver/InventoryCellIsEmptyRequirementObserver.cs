// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InventoryCellIsEmptyRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InventoryCellIsEmptyRequirementObserver : RequirementObserver<InventoryCellIsEmptyRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x47b16f0
        public InventoryCellIsEmptyRequirementObserver(IEntity entity, InventoryCellIsEmptyRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b1750
        protected override void OnAttach()
        {
            _state = Check();
            _cell = _entity.Get<IInventories>(_requirement.Inventory).InventoryParts[_requirement.PartId].Cells[_requirement.Cell];
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x47b1a60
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

        // PORTED_RVA: 0x47b1b14
        protected override void OnDetach()
        {
            _cell.Changed -= OnCellChanged;
        }
    }
}
