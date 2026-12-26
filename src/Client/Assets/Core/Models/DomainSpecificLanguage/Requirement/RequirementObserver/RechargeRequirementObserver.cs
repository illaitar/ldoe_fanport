// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RechargeRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class RechargeRequirementObserver : RequirementObserver<RechargeRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x47bed00
        public RechargeRequirementObserver(IEntity entity, RechargeRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47bed60
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _entity.Get<IInventories>(_requirement.Inventory);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x47bef34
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

        // PORTED_RVA: 0x47befe8
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
