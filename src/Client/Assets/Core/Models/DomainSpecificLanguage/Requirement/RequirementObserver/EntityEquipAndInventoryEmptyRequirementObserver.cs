// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EntityEquipAndInventoryEmptyRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EntityEquipAndInventoryEmptyRequirementObserver : RequirementObserver<EntityEquipAndInventoryEmptyRequirement>
    {
        private bool _state;
        private IInventories _inventories;
        private IInventories _equip;

        // PORTED_RVA: 0x478d8d0
        public EntityEquipAndInventoryEmptyRequirementObserver(IEntity entity, EntityEquipAndInventoryEmptyRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478d930
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _entity.Get<IInventories>(_requirement.Inventory);
            _equip = _entity.Get<IInventories>(_requirement.Equip);
            _inventories.InventoryChanged += OnInventoriesChanged;
            _equip.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x478dc20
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

        // PORTED_RVA: 0x478dcd4
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
            _equip.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
