// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CharacterHiddenRequirementObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CharacterHiddenRequirementObserver : RequirementObserver<CharacterHiddenRequirement>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4788a3c
        public CharacterHiddenRequirementObserver(IEntity entity, CharacterHiddenRequirement requirement) : base(entity, requirement)
        {
            _character = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x4788aec
        protected override void OnAttach()
        {
            _character.HidingObjectsDataInstance.MaskChanged += OnMaskChanged;
        }

        // PORTED_RVA: 0x4788b7c
        private void OnMaskChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x4788bc4
        protected override void OnDetach()
        {
            _character.HidingObjectsDataInstance.MaskChanged -= OnMaskChanged;
        }
    }
}
