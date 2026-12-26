// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HasPlayerCharacterSurfaceRequirementObserver
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class HasPlayerCharacterSurfaceRequirementObserver : RequirementObserver<HasPlayerCharacterSurfaceRequirement>
    {
        private SurfaceModifiersApplicator _surfaceModifiersApplicator;

        // PORTED_RVA: 0x47b02cc
        public HasPlayerCharacterSurfaceRequirementObserver(IEntity entity, HasPlayerCharacterSurfaceRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b032c
        protected override void OnAttach()
        {
            if (_entity is CharacterModel characterModel && characterModel.SurfaceModifiersApplicator != null)
            {
                _surfaceModifiersApplicator = characterModel.SurfaceModifiersApplicator;
                _surfaceModifiersApplicator.SurfaceChanged += OnSurfaceChanged;
            }
        }

        // PORTED_RVA: 0x47b0404
        protected override void OnDetach()
        {
            if (_surfaceModifiersApplicator != null)
            {
                _surfaceModifiersApplicator.SurfaceChanged -= OnSurfaceChanged;
                _surfaceModifiersApplicator = null;
            }
        }

        // PORTED_RVA: 0x47b04b4
        private void OnSurfaceChanged(SurfaceDescription surface)
        {
            UpdateCompletedState();
        }
    }
}
