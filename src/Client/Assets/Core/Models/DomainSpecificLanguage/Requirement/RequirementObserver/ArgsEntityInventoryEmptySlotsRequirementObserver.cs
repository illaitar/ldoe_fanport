// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ArgsEntityInventoryEmptySlotsRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ArgsEntityInventoryEmptySlotsRequirementObserver : RequirementObserver<ArgsEntityInventoryEmptySlotsRequirement>
    {
        private bool _state;
        private IInventories _inventories;

        // PORTED_RVA: 0x4784b04
        public ArgsEntityInventoryEmptySlotsRequirementObserver(IEntity entity, ArgsEntityInventoryEmptySlotsRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4784b64
        protected override void OnAttach()
        {
            _state = Check();
            _inventories = _requirement.ResolveInventories(_entity);
            _inventories.InventoryChanged += OnInventoriesChanged;
        }

        // PORTED_RVA: 0x4784cb0
        private void OnInventoriesChanged(IInventories inventories)
        {
            bool state = Check();
            if (_state != state)
            {
                _state = state;
                CallChanged(this);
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

        // PORTED_RVA: 0x4784d64
        protected override void OnDetach()
        {
            _inventories.InventoryChanged -= OnInventoriesChanged;
        }
    }
}
