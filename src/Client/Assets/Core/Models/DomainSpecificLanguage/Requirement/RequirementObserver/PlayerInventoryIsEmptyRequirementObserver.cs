// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerInventoryIsEmptyRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerInventoryIsEmptyRequirementObserver : RequirementObserver<PlayerInventoryIsEmptyRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x47ba7dc
        public PlayerInventoryIsEmptyRequirementObserver(IEntity entity, PlayerInventoryIsEmptyRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47ba83c
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _entity.Context.Player.PlayerInventories.Get(_requirement.Inventory);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x47baa0c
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

        // PORTED_RVA: 0x47baac0
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
