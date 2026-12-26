// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CurrentLocationLevelRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CurrentLocationLevelRequirementObserver : RequirementObserver<CurrentLocationLevelRequirement>
    {
        // PORTED_RVA: 0x478b26c
        public CurrentLocationLevelRequirementObserver(IEntity entity, CurrentLocationLevelRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478b2cc
        protected override void OnAttach()
        {
            _entity.Context.Player.GlobalMapMovement.LocationLevelChanged += OnLocationLevelChanged;
        }

        // PORTED_RVA: 0x478b3d8
        private void OnLocationLevelChanged(GlobalMapMovement globalMapMovement, int currentLevel)
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x478b3dc
        private void CheckRequirement()
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x478b470
        protected override void OnDetach()
        {
            _entity.Context.Player.GlobalMapMovement.LocationLevelChanged -= OnLocationLevelChanged;
        }
    }
}
