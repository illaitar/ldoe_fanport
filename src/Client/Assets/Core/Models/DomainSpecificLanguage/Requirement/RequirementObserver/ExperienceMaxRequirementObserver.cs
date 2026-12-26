// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ExperienceMaxRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ExperienceMaxRequirementObserver : RequirementObserver<ExperienceMaxRequirement>
    {
        private IExperienceResource _experienceResource;

        // PORTED_RVA: 0x478edd0
        public ExperienceMaxRequirementObserver(IEntity entity, ExperienceMaxRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478ee30
        protected override void OnAttach()
        {
            _experienceResource = _entity.Get<IResourceCollection>("resources").Get<IExperienceResource>(_requirement.ExperienceResource);
            if (_experienceResource != null)
            {
                _experienceResource.OnExperienceAmountChanged += OnExperienceAmountChanged;
                _experienceResource.LevelChanged += OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x478f140
        protected override void OnDetach()
        {
            if (_experienceResource != null)
            {
                _experienceResource.OnExperienceAmountChanged -= OnExperienceAmountChanged;
                _experienceResource.LevelChanged -= OnLevelChanged;
            }
        }

        // PORTED_RVA: 0x478f2fc
        private void OnExperienceAmountChanged(double oldValue, double newValue, double overdraft)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x478f344
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateCompletedState();
        }
    }
}
