// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.LevelRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class LevelRequirementObserver : RequirementObserver<LevelRequirement>
    {
        // PORTED_RVA: 0x47b46a4
        public LevelRequirementObserver(IEntity entity, LevelRequirement requirement)
            : base(entity.Context.Player, requirement)
        {
        }

        // PORTED_RVA: 0x47b4784
        protected override void OnAttach()
        {
            _requirement.GetExperienceResource(_entity).LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x47b4884
        protected override void OnDetach()
        {
            _requirement.GetExperienceResource(_entity).LevelChanged -= OnLevelChanged;
        }

        // PORTED_RVA: 0x47b4988
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            int targetLevel = _requirement.Level - 1;
            if (newValue >= targetLevel && oldValue < targetLevel)
            {
                CallCompleted();
            }
            else if (newValue < targetLevel && oldValue >= targetLevel)
            {
                CallIncompleted();
            }
        }
    }
}
