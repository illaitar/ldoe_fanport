// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EntityInventoryEmptySlotRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EntityInventoryEmptySlotRequirementObserver : RequirementObserver<EntityInventoryEmptySlotRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x478de54
        public EntityInventoryEmptySlotRequirementObserver(IEntity entity, EntityInventoryEmptySlotRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478deb4
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _requirement.ResolveInventories(_entity);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x478dffc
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

        // PORTED_RVA: 0x478e0b0
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
