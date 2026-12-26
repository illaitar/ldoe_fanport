// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InventoryEmptySlotsRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InventoryEmptySlotsRequirementObserver : RequirementObserver<InventoryEmptySlotsRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x47b2034
        public InventoryEmptySlotsRequirementObserver(IEntity entity, InventoryEmptySlotsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b2094
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _requirement.ResolveInventories(_entity);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x47b21dc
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

        // PORTED_RVA: 0x47b2290
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
