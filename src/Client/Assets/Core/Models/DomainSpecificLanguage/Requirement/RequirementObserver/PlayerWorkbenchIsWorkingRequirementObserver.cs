// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.PlayerWorkbenchIsWorkingRequirementObserver
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class PlayerWorkbenchIsWorkingRequirementObserver : RequirementObserver<PlayerWorkbenchIsWorkingRequirement>
    {
        private readonly IWorkbench _workbench;

        // PORTED_RVA: 0x47bd304
        public PlayerWorkbenchIsWorkingRequirementObserver(IEntity entity, PlayerWorkbenchIsWorkingRequirement requirement)
            : base(entity, requirement)
        {
            _entity.Context.Player.PlayerWorkbenches.TryGetExistingPlayerWorkbench(_requirement.PlayerWorkbenchId, out _workbench);
        }

        // PORTED_RVA: 0x47bd40c
        protected override void OnAttach()
        {
            if (_workbench == null)
            {
                return;
            }
            _workbench.Started += OnWorkbenchChanged;
            _workbench.Stopped += OnWorkbenchChanged;
            _workbench.Changed += OnWorkbenchChanged;
        }

        // PORTED_RVA: 0x47bd620
        protected override void OnDetach()
        {
            if (_workbench == null)
            {
                return;
            }
            _workbench.Started -= OnWorkbenchChanged;
            _workbench.Stopped -= OnWorkbenchChanged;
            _workbench.Changed -= OnWorkbenchChanged;
        }

        // PORTED_RVA: 0x47bd838
        private void OnWorkbenchChanged(IWorkbench workbench)
        {
            UpdateCompletedState();
        }
    }
}
