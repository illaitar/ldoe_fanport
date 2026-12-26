// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InventoryIsEmptyRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InventoryIsEmptyRequirementObserver : RequirementObserver<InventoryIsEmptyRequirement>
    {
        private bool _state;
        private readonly IInventories _inventories;

        // PORTED_RVA: 0x47b2384
        public InventoryIsEmptyRequirementObserver(IEntity entity, InventoryIsEmptyRequirement requirement)
            : base(entity, requirement)
        {
            _inventories = _entity.TryGet<IInventories>(_requirement.Inventory);
        }

        // PORTED_RVA: 0x47b2490
        protected override void OnAttach()
        {
            _state = Check();
            if (_inventories != null)
            {
                _inventories.InventoryChanged += OnInventoriesChanged;
            }
        }

        // PORTED_RVA: 0x47b25b8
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

        // PORTED_RVA: 0x47b266c
        protected override void OnDetach()
        {
            if (_inventories != null)
            {
                _inventories.InventoryChanged -= OnInventoriesChanged;
            }
        }
    }
}
