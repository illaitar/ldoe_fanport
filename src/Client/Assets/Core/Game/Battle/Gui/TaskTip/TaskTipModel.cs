// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipModel
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public sealed class TaskTipModel
    {
        private readonly Timer _timer;
        private readonly ITask _task;

        // PORTED_RVA: 0x4c98f34
        public static TaskTipModel EmptyTip { get; } = new TaskTipModel();

        // PORTED_RVA: 0x4c98f8c
        public ITaskTipDescription Description { get; }

        // PORTED_RVA: 0x4c98f94
        public bool Completed
        {
            get
            {
                if (_task != null && _task.State == TaskState.Completed)
                {
                    return true;
                }

                if (_timer.IsCompleted)
                {
                    return true;
                }

                return _task != null && _task.State == TaskState.Failed;
            }
        }

        // PORTED_RVA: 0x4c990d4
        private TaskTipModel()
        {
            Description = EmptyTaskTipDescription.Instance;
            _timer = new Timer(-1.0);
        }

        // PORTED_RVA: 0x4c991b0
        public TaskTipModel(ITask task, ITaskTipDescription description)
        {
            _task = task;
            Description = description;
            _timer = new Timer(description.Duration);
        }

        // PORTED_RVA: 0x4c992d0
        public void Update(float deltaTime)
        {
            _timer.Update(deltaTime);
        }

        // PORTED_RVA: 0x4c992ec
        public void Complete()
        {
            _timer.Stop();
        }

        // PORTED_RVA: 0x4c99304
        public double GetPriority(EntityContext context) => Description.GetPriority(context);
    }
}
