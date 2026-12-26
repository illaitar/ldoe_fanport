// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InventoryEmptySlotRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InventoryEmptySlotRequirementObserver : RequirementObserver<InventoryEmptySlotRequirement>
    {
        private bool _state;

        // PORTED_RVA: 0x47b1c08
        public InventoryEmptySlotRequirementObserver(IEntity entity, InventoryEmptySlotRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b1c68
        protected override void OnAttach()
        {
            _state = Check();
            _entity.Context.Player.Character.Inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x47b1e08
        private void OnInventoriesChanged(IInventories inventories)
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

        // PORTED_RVA: 0x47b1ebc
        protected override void OnDetach()
        {
            _entity.Context.Player.Character.Inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
