// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CharacterTaggedEquipContainsStackWithTagRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CharacterTaggedEquipContainsStackWithTagRequirementObserver : RequirementObserver<CharacterTaggedEquipContainsStackWithTagRequirement>
    {
        private bool _state;
        private IInventoryCell _cell;

        // PORTED_RVA: 0x47899e8
        public CharacterTaggedEquipContainsStackWithTagRequirementObserver(IEntity entity, CharacterTaggedEquipContainsStackWithTagRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x4789a48
        protected override void OnAttach()
        {
            _state = Check();
            if (_entity.Context.Player.Character.TaggedEquip.TryGetValue(_requirement.EquipId, out TagInventoryCell cell))
            {
                _cell = cell;
                _cell.Changed += OnCellChanged;
            }
        }

        // PORTED_RVA: 0x4789c40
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

        // PORTED_RVA: 0x4789cf4
        protected override void OnDetach()
        {
            if (_cell != null)
            {
                _cell.Changed -= OnCellChanged;
            }
        }
    }
}
