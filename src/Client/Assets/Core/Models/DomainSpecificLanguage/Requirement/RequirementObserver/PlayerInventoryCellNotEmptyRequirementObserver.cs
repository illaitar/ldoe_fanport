// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerInventoryCellNotEmptyRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerInventoryCellNotEmptyRequirementObserver : RequirementObserver<PlayerInventoryCellNotEmptyRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x47ba2a0
        public PlayerInventoryCellNotEmptyRequirementObserver(IEntity entity, PlayerInventoryCellNotEmptyRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47ba300
        protected override void OnAttach()
        {
            _state = Check();
            _cell = _entity.Get<PlayerInventoriesModel>("player_inventories").Get(_requirement.Inventories).InventoryParts[_requirement.Inventory].Cells[_requirement.Cell];
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x47ba634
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

        // PORTED_RVA: 0x47ba6e8
        protected override void OnDetach()
        {
            _cell.Changed -= OnCellChanged;
        }
    }
}
