// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerInventoryRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class PlayerInventoryRequirementObserver : RequirementObserver<PlayerInventoryRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x47babb4
        public PlayerInventoryRequirementObserver(IEntity entity, PlayerInventoryRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bac14
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _entity.Get<PlayerInventoriesModel>("player_inventories").Get(_requirement.Inventory);
            _inventories.StackAmountChanged += OnStackAmountChanged;
            _inventories.StackAdded += OnStackChanged;
            _inventories.StackRemoved += OnStackChanged;
        }

        // PORTED_RVA: 0x47baf3c
        private void OnStackAmountChanged(string stackId, int prevAmount, int newAmount)
        {
            Recompute();
        }

        // PORTED_RVA: 0x47baff4
        private void OnStackChanged(IInventoryCell cell, IInventoryStack stack)
        {
            Recompute();
        }

        // PORTED_RVA: 0x47baf40
        private void Recompute()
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

        // PORTED_RVA: 0x47baff8
        protected override void OnDetach()
        {
            _inventories.StackAmountChanged -= OnStackAmountChanged;
            _inventories.StackAdded -= OnStackChanged;
            _inventories.StackRemoved -= OnStackChanged;
        }
    }
}
