// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CellStackInventoryRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CellStackInventoryRequirementObserver : RequirementObserver<CellInventoryStackRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x47886f0
        public CellStackInventoryRequirementObserver(IEntity entity, CellInventoryStackRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4788750
        protected override void OnAttach()
        {
            _state = Check();
            _cell = _requirement.GetCell(_entity);
            _cell.Changed += OnCellChanged;
        }

        // PORTED_RVA: 0x4788894
        private void OnCellChanged(IInventoryCell cell)
        {
            bool state = Check();
            if (_state == state)
            {
                return;
            }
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

        // PORTED_RVA: 0x4788948
        protected override void OnDetach()
        {
            _cell.Changed -= OnCellChanged;
        }
    }
}
