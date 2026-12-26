// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EntityInventoryEmptySlotsRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EntityInventoryEmptySlotsRequirementObserver : RequirementObserver<EntityInventoryEmptySlotsRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x478e1a4
        public EntityInventoryEmptySlotsRequirementObserver(IEntity entity, EntityInventoryEmptySlotsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478e204
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _requirement.ResolveInventories(_entity);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x478e350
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

        // PORTED_RVA: 0x478e404
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
