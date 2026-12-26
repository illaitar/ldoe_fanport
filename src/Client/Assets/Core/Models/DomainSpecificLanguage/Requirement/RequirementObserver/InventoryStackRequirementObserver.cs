// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.InventoryStackRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class InventoryStackRequirementObserver : RequirementObserver<InventoryStackRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x47b30cc
        public InventoryStackRequirementObserver(IEntity entity, InventoryStackRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b312c
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _entity.Get<IInventories>(_requirement.Inventory);
            _inventories.StackAmountChanged += OnStackAmountChanged;
        }

        // PORTED_RVA: 0x47b3300
        private void OnStackAmountChanged(string stackId, int prevAmount, int newAmount)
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

        // PORTED_RVA: 0x47b33b4
        protected override void OnDetach()
        {
            _inventories.StackAmountChanged -= OnStackAmountChanged;
        }
    }
}
