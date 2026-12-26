// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ExperienceNotMaxRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ExperienceNotMaxRequirementObserver : RequirementObserver<ExperienceNotMaxRequirement>
    {
        private IExperienceResource _experienceResource;

        // PORTED_RVA: 0x478f38c
        public ExperienceNotMaxRequirementObserver(IEntity entity, ExperienceNotMaxRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478f3ec
        protected override void OnAttach()
        {
            _experienceResource = _entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_requirement.ExperienceResource);
            if (_experienceResource != null)
            {
                _experienceResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
                _experienceResource.LevelChanged += OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x478f6fc
        protected override void OnDetach()
        {
            if (_experienceResource != null)
            {
                _experienceResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
                _experienceResource.LevelChanged -= OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x478f8b8
        private void OnExperienceAmountChanged(double oldValue, double newValue, double overdraft)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478f900
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateCompletedState();
        }
    }
}
