// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.TaskViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew.View.GlobalMap;
using Assets.Core.Models.QuestsNew.View.Logics;

namespace Assets.Core.Models.QuestsNew.View
{
    public sealed class TaskViewController : ControllerBase
    {
        public TaskViewContainer TaskViewContainer;
        private GameManager _manager;
        private ITaskViewDescription _taskDescription;
        private QuestTaskViewAnimationHandler _questTaskViewAnimationHandler;
        private TaskViewLogicsVisibilityMediator _logicsVisibilityMediator;
        private readonly Dictionary<string, IQuestTaskViewLogic> _questTaskViewLogics = new Dictionary<string, IQuestTaskViewLogic>();
        private ITask _task;
        private IQuestTaskViewBehaviour _behaviour;

        // PORTED_RVA: 0x5c68668
        public void Init(GameManager manager, ITask task, ITaskViewDescription activeTaskDescription, QuestTaskViewAnimationHandler animationHandler)
        {
            _manager = manager;
            _task = task;
            _taskDescription = activeTaskDescription;
            _questTaskViewAnimationHandler = animationHandler;
            _behaviour = CreateTaskBehaviour(_manager, task, activeTaskDescription);
            _behaviour.Activate();

            string pauseReasonTerm = GetPauseReasonTerm(activeTaskDescription);
            TaskViewContainer.Init(task.State == TaskState.Paused, pauseReasonTerm, _taskDescription.HasTitle, _taskDescription.Title);
            CreateTaskViewLogics(task, _taskDescription);
            TaskViewContainer.ButtomContainerObserver.Init();
        }

        // PORTED_RVA: 0x5c714d4
        private static string GetPauseReasonTerm(ITaskViewDescription activeTaskDescription)
        {
            if (activeTaskDescription.Logics.TryGetValue("pause_reasons", out IQuestTaskViewLogicDescription logicDescription))
            {
                PauseReasonsQuestTaskViewLogicDescription pauseReasonsDescription = (PauseReasonsQuestTaskViewLogicDescription)logicDescription;
                return pauseReasonsDescription.PauseReasons.FirstOrDefault()?.Description;
            }
            return null;
        }

        // PORTED_RVA: 0x5c71704
        private void CreateTaskViewLogics(ITask task, ITaskViewDescription taskViewDescription)
        {
            foreach (KeyValuePair<string, IQuestTaskViewLogicDescription> pair in taskViewDescription.Logics)
            {
                string key = pair.Key;
                IQuestTaskViewLogicDescription logicDescription = pair.Value;
                IQuestTaskViewLogic logic = FactoryManager.Factory.Build<IQuestTaskViewLogic>(
                    logicDescription.Type,
                    _manager,
                    task,
                    _taskDescription,
                    logicDescription,
                    TaskViewContainer);
                logic.Init();
                _questTaskViewLogics[key] = logic;
            }

            _logicsVisibilityMediator = new TaskViewLogicsVisibilityMediator(_questTaskViewLogics, TaskViewContainer, taskViewDescription.HasTitle);
            _logicsVisibilityMediator.Init();
        }

        // PORTED_RVA: 0x5c696b8
        public void UpdateLocalize()
        {
            TaskViewContainer.SetTitleTerm(_taskDescription.Title);
        }

        // PORTED_RVA: 0x5c69f80
        public void UpdateQuestTaskViewLogics()
        {
            foreach (KeyValuePair<string, IQuestTaskViewLogic> pair in _questTaskViewLogics)
            {
                pair.Value.Update();
            }
        }

        // PORTED_RVA: 0x5c6a130
        public void SetActive(bool state)
        {
            TaskViewContainer.SetActive(state);
        }

        // PORTED_RVA: 0x5c68f9c
        public void SetAsLastSibling()
        {
            transform.SetAsLastSibling();
        }

        // PORTED_RVA: 0x5c6a6bc
        public void HandleTask()
        {
            TaskState state = _task.State;
            TaskAnimationStateEnum animationState = _task.State == TaskState.Completed
                ? TaskAnimationStateEnum.Completed
                : TaskAnimationStateEnum.Failed;

            if (state != TaskState.Completed && state != TaskState.Failed)
            {
                return;
            }

            _questTaskViewAnimationHandler.AnimateTask(_task.Id, animationState, TaskViewContainer);
        }

        // PORTED_RVA: 0x5c71408
        private static IQuestTaskViewBehaviour CreateTaskBehaviour(GameManager manager, ITask task, ITaskViewDescription activeTaskDescription)
        {
            if (manager.Player.GlobalMapMovement.IsInsideLocation)
            {
                return new LocationQuestTaskViewBehaviour(manager, task, activeTaskDescription);
            }
            return new GlobalMapQuestTaskViewBehaviour(manager, task, activeTaskDescription);
        }

        // PORTED_RVA: 0x5c69330
        public bool TryFocus()
        {
            return _behaviour.TryFocus();
        }

        // PORTED_RVA: 0x5c722ac
        public override void Dispose()
        {
            _logicsVisibilityMediator.Dispose();
            _logicsVisibilityMediator = null;
            TaskViewContainer.ButtomContainerObserver.Dispose();
            foreach (IQuestTaskViewLogic logic in _questTaskViewLogics.Values)
            {
                logic.Dispose();
            }
            _behaviour.Deactivate();
            _questTaskViewLogics.Clear();
        }

        // PORTED_RVA: 0x5c72558
        public TaskViewController()
        {
        }
    }
}
