// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ResourceLevelRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ResourceLevelRequirementObserver : RequirementObserver<ExperienceResourceLevelRequirement>
    {
        private IExperienceResource _experienceResource;

        // PORTED_RVA: 0x47c0890
        public ResourceLevelRequirementObserver(IEntity entity, ExperienceResourceLevelRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c08f0
        protected override void OnAttach()
        {
            _experienceResource = _entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_requirement.Resource);
            if (_experienceResource != null)
            {
                _experienceResource.LevelChanged += OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x47c0b48
        protected override void OnDetach()
        {
            if (_experienceResource != null)
            {
                _experienceResource.LevelChanged -= OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x47c0c48
        private void OnLevelChanged(IResource resource, int oldLevel, int newLevel)
        {
            if (newLevel >= _requirement.Level)
            {
                CallCompleted();
            }
        }
    }
}
