// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerInventoryStackTagAmountRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerInventoryStackTagAmountRequirementObserver : RequirementObserver<PlayerInventoryStackTagAmountRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x47bb760
        public PlayerInventoryStackTagAmountRequirementObserver(IEntity entity, PlayerInventoryStackTagAmountRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bb7c0
        protected override void OnAttach()
        {
            _state = Check();
            _cell = _entity.Get<PlayerInventoriesModel>("player_inventories").Get(_requirement.Inventory).InventoryParts[_requirement.Part].Cells[_requirement.Cell];
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x47bbaf4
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

        // PORTED_RVA: 0x47bbba8
        protected override void OnDetach()
        {
            _cell.Changed -= OnCellChanged;
        }
    }
}
