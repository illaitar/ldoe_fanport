// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CurrentLocationRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class CurrentLocationRequirementObserver : RequirementObserver<CurrentLocationRequirement>
    {
        // PORTED_RVA: 0x478b57c
        public CurrentLocationRequirementObserver(IEntity entity, CurrentLocationRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478b5dc
        protected override void OnAttach()
        {
            _entity.Context.Player.GlobalMapMovement.Changed += OnGlobalMapMovementChanged;
        }

        // PORTED_RVA: 0x478b6e8
        private void OnGlobalMapMovementChanged()
        {
            CheckRequirement();
        }

        // PORTED_RVA: 0x478b6ec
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

        // PORTED_RVA: 0x478b780
        protected override void OnDetach()
        {
            _entity.Context.Player.GlobalMapMovement.Changed -= OnGlobalMapMovementChanged;
        }
    }
}
