// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HasArmorEnabledRequirementObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class HasArmorEnabledRequirementObserver : RequirementObserver<HasArmorEnabledRequirement>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x47af2d0
        public HasArmorEnabledRequirementObserver(IEntity entity, HasArmorEnabledRequirement requirement)
            : base(entity, requirement)
        {
            _character = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x47af380
        protected override void OnAttach()
        {
            _character.ElementalArmor.Changed += OnArmorChanged;
        }

        // PORTED_RVA: 0x47af410
        protected override void OnDetach()
        {
            _character.ElementalArmor.Changed -= OnArmorChanged;
        }

        // PORTED_RVA: 0x47af4a0
        private void OnArmorChanged(IProperty property)
        {
            UpdateCompletedState();
        }
    }
}
