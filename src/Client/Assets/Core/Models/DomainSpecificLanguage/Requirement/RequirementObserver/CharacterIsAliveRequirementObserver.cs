// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CharacterIsAliveRequirementObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CharacterIsAliveRequirementObserver : RequirementObserver<CharacterIsAliveRequirement>
    {
        private readonly CharacterModel _character;

        // PORTED_RVA: 0x4788c54
        public CharacterIsAliveRequirementObserver(IEntity entity, CharacterIsAliveRequirement requirement) : base(entity, requirement)
        {
            _character = (CharacterModel)entity;
        }

        // PORTED_RVA: 0x4788d04
        protected override void OnAttach()
        {
            _character.Died += OnDied;
        }

        // PORTED_RVA: 0x4788d94
        protected override void OnDetach()
        {
            _character.Died -= OnDied;
        }

        // PORTED_RVA: 0x4788e24
        private void OnDied(CharacterModel character)
        {
            UpdateCompletedState();
        }
    }
}
