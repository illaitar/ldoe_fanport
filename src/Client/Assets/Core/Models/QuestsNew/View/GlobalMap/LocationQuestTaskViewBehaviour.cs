// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.GlobalMap.LocationQuestTaskViewBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Models.QuestsNew.View.GlobalMap
{
    public class LocationQuestTaskViewBehaviour : BaseCoreController, IQuestTaskViewBehaviour, IController
    {
        private readonly GameManager _manager;
        private readonly ITask _task;
        private readonly ITaskViewDescription _taskDescription;

        // PORTED_RVA: 0x5c72130
        public LocationQuestTaskViewBehaviour(GameManager manager, ITask task, ITaskViewDescription taskDescription)
        {
            _manager = manager;
            _task = task;
            _taskDescription = taskDescription;
            if (_taskDescription.AutoLaunchTip)
            {
                AddTaskTip();
            }
        }

        // PORTED_RVA: 0x5c77348
        protected override void OnActivate()
        {
            _task.StateChangedEvent += OnStateChanged;
        }

        // PORTED_RVA: 0x5c7743c
        private void OnStateChanged(TaskState _)
        {
            if (_taskDescription.AutoLaunchTip)
            {
                AddTaskTip();
            }
        }

        // PORTED_RVA: 0x5c77274
        private void AddTaskTip()
        {
            _manager.ModelView.TaskTipsModelView.TryAddTip(_task, _taskDescription.Tip);
        }

        // PORTED_RVA: 0x5c774f8
        public bool TryFocus()
        {
            if (_taskDescription.Tip is EmptyTaskTipDescription)
            {
                return false;
            }
            return _manager.ModelView.TaskTipsModelView.TryAddUserSelectedTip(_task, _taskDescription.Tip);
        }

        // PORTED_RVA: 0x5c77690
        protected override void OnDeactivate()
        {
            _manager.ModelView.TaskTipsModelView.CompleteTip(_task);
            _task.StateChangedEvent -= OnStateChanged;
        }
    }
}
