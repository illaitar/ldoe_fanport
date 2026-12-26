// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.WeaponStackModuleContainsRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class WeaponStackModuleContainsRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.WeaponStackModuleContainsRequirement>
    {
        private bool _state;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _cell;

        // PORTED_RVA: 0x47c6640
        public WeaponStackModuleContainsRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.WeaponStackModuleContainsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c66a0
        protected override void OnAttach()
        {
            _state = Check();
            _cell = _requirement.GetCell(_entity);
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x47c67e4
        protected override void OnDetach()
        {
            _cell.Changed -= OnCellChanged;
        }

        // PORTED_RVA: 0x47c68d8
        private void OnCellChanged(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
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
    }
}
