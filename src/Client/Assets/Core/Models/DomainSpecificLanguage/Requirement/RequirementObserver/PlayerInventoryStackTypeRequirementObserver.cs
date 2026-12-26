// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerInventoryStackTypeRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerInventoryStackTypeRequirementObserver : RequirementObserver<PlayerInventoryStackTypeRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x47bbc9c
        public PlayerInventoryStackTypeRequirementObserver(IEntity entity, PlayerInventoryStackTypeRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bbcfc
        protected override void OnAttach()
        {
            _state = Check();
            _cell = _entity.Get<PlayerInventoriesModel>("player_inventories").Get(_requirement.Inventory).InventoryParts[_requirement.Part].Cells[_requirement.Cell];
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x47bc030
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

        // PORTED_RVA: 0x47bc0e4
        protected override void OnDetach()
        {
            _cell.Changed -= OnCellChanged;
        }
    }
}
