// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TaskCounterRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class TaskCounterRequirementObserver : RequirementObserver<TaskCounterRequirement>
    {
        private readonly ICountableTask _task;

        // PORTED_RVA: 0x47c30ec
        public TaskCounterRequirementObserver(IEntity entity, TaskCounterRequirement requirement)
            : base(entity, requirement)
        {
            _task = (ICountableTask)entity.Context.Player.QuestsCollection.ActiveQuests[requirement.Quest].Tasks[requirement.Task];
        }

        // PORTED_RVA: 0x47c335c
        protected override void OnAttach()
        {
            _task.CounterChanged += OnCounterChanged;
        }

        // PORTED_RVA: 0x47c344c
        private void OnCounterChanged(string taskId, int newValue)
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

        // PORTED_RVA: 0x47c34e0
        protected override void OnDetach()
        {
            _task.CounterChanged -= OnCounterChanged;
        }
    }
}
