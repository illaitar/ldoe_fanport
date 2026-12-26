// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EmptyPlayerInventoryRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EmptyPlayerInventoryRequirementObserver : RequirementObserver<EmptyPlayerInventory>
    {
        private bool _state;
        private readonly IInventories _inventories;

        // PORTED_RVA: 0x478d470
        public EmptyPlayerInventoryRequirementObserver(IEntity entity, EmptyPlayerInventory requirement)
            : base(entity, requirement)
        {
            _inventories = _entity.Get<PlayerInventoriesModel>("player_inventories").Get(_requirement.Inventory);
        }

        // PORTED_RVA: 0x478d5a4
        protected override void OnAttach()
        {
            _state = Check();
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x478d6c0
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

        // PORTED_RVA: 0x478d774
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
