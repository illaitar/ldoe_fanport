using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Client.UI.Common.QuestTaskView
{
    public class QuestTaskViewController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly QuestTaskView _taskView;
        private readonly ITask _task;

        public QuestTaskViewController(GameManager manager, QuestTaskView taskView, ITask task)
        {
            _manager = manager;
            _taskView = taskView;
            _task = task;
        }

        protected override void OnActivate()
        {
            _taskView.Root.SetSafeActive(true);
            _task.ChangedEvent += OnChanged;
        }

        private void OnChanged(string taskId)
        {
            _taskView.Draw(new TaskInfo(_task));
        }

        protected override void OnDeactivate()
        {
            _task.ChangedEvent -= OnChanged;
        }
    }
}
