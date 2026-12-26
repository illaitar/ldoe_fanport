// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.Logics.TaskCounterViewLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.QuestsNew.View.Logics
{
    public class TaskCounterViewLogic : QuestTaskViewLogicBase<TaskCounterViewLogicDescription, ITaskCounterViewLogicContainer>
    {
        private readonly Arguments.Arguments _args;
        private string _maxCounterValueString;

        // PORTED_RVA: 0x5c72fcc
        public TaskCounterViewLogic(GameManager manager, ITask task, ITaskViewDescription taskDescription, TaskCounterViewLogicDescription logicDescription, ITaskCounterViewLogicContainer container)
            : base(manager, task, taskDescription, logicDescription, container)
        {
            _args = new Arguments.Arguments();
            _args.AddEntity("player", _manager.Player);
            _args.AddEntity("location", _manager.EntityContext.Location);
            _args.Set<IEntity>("character", _manager.Player.Character);
        }

        // PORTED_RVA: 0x5c73154
        public override void OnInit()
        {
            _maxCounterValueString = _logicDescription.MaxCounterValue.ToString();
            RenderGoalValue(_task.TaskCounter);
            SetVisibilityState(Type, _task.State != TaskState.Paused);
            _task.ChangedEvent += OnTaskChanged;
        }

        // PORTED_RVA: 0x5c734c0
        protected override void OnVisibilityChange(bool isVisible)
        {
            _container.TriggerPauseReasonVisibility(!isVisible);
            _container.TriggerTaskCounterVisibility(isVisible);
        }

        // PORTED_RVA: 0x5c735e0
        private void OnTaskChanged(string taskId)
        {
            RenderGoalValue(_task.TaskCounter);
        }

        // PORTED_RVA: 0x5c733b4
        private void RenderGoalValue(int taskCounterValue)
        {
            int max = _logicDescription.MaxCounterValue;
            int clamped = taskCounterValue < 0 ? 0 : (taskCounterValue >= max ? max : taskCounterValue);
            _container.SetCounterValueText(clamped + "/" + _maxCounterValueString);
        }

        // PORTED_RVA: 0x5c73690
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x5c73694
        protected override void OnDispose()
        {
            _task.ChangedEvent -= OnTaskChanged;
        }
    }
}
