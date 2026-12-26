// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.GlobalTimerHasCompletionsRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class GlobalTimerHasCompletionsRequirementObserver : RequirementObserver<GlobalTimerHasCompletionsRequirement>
    {
        // PORTED_RVA: 0x47aeff8
        public GlobalTimerHasCompletionsRequirementObserver(IEntity entity, GlobalTimerHasCompletionsRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47af058
        protected override void OnAttach()
        {
            _entity.Context.GlobalTimersModelView.AddCompletionCallback(_requirement.GlobalTimerId, OnGlobalTimerCompleted);
        }

        // PORTED_RVA: 0x47af170
        private void OnGlobalTimerCompleted()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47af1b8
        protected override void OnDetach()
        {
            _entity.Context.GlobalTimersModelView.RemoveCompletionCallback(_requirement.GlobalTimerId, OnGlobalTimerCompleted);
        }
    }
}
