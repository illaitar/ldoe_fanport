// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.QuestsNew.View.Logics;
using Framework.Legacy.Core.Either;
using I2.Loc;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View
{
    public sealed class QuestViewController : ControllerBase
    {
        [SerializeField]
        private QuestViewContainer _container;

        private readonly HashSet<string> _unhandledTasks = new HashSet<string>();
        private readonly Dictionary<string, TaskViewController> _taskViewControllers = new Dictionary<string, TaskViewController>();
        private readonly Dictionary<string, List<IRequirementObserver>> _taskPauseReasonObservers = new Dictionary<string, List<IRequirementObserver>>();
        private IQuestViewDescription _description;
        private IQuest _questModel;
        private GameManager _manager;

        // PORTED_RVA: 0x5c65f34
        // PORTED_RVA: 0x5c65f3c
        public QuestTaskViewAnimationHandler AnimationHandler { get; private set; }

        // PORTED_RVA: 0x5c65f44
        public void Init(IQuest questModel, IQuestViewDescription questDescription, GameManager manager)
        {
            if (InitedController)
            {
                return;
            }

            _manager = manager;
            _questModel = questModel;
            _description = questDescription;

            AnimationHandler = new QuestTaskViewAnimationHandler(
                manager,
                manager.References.ContentViews["complete_quest_notify_description"],
                _questModel,
                _container);
            AnimationHandler.AddOnTaskAnimationComplete(ClearTaskViewControllers);

            _container.QuestName.text = LocalizationManager.GetTermTranslation(_description.QuestName, true, 0, true, false, null, null, true);
            _container.QuestDescription.text = LocalizationManager.GetTermTranslation(_description.QuestDescriptionText, true, 0, true, false, null, null, true);
            _container.TriggerQuestDescriptionVisibility(_description.HasDescription);
            _container.ChangeUIId("quest_hud_" + _questModel.Id);

            FindAndSetActiveTask();
            UpdateTasks();
            UpdateControllerQuestTaskViewLogics();
            Attach();
            CallInited();
        }

        // PORTED_RVA: 0x5c672cc
        private void ClearTaskViewControllers(string finishedTaskId)
        {
            ITask task = _questModel.Tasks[finishedTaskId];
            if (_taskViewControllers.TryGetValue(task.Id, out _))
            {
                if (task.State == TaskState.Completed || task.State == TaskState.Failed)
                {
                    RemoveTaskViewController(task);
                }
            }
        }

        // PORTED_RVA: 0x5c663ec
        private void FindAndSetActiveTask()
        {
            IEnumerable<ITask> activeTasks = _questModel.GetActiveTasks();
            if (!activeTasks.Any())
            {
                return;
            }

            foreach (ITask task in SelectActiveTasksOnThisLocation(activeTasks))
            {
                if (!_taskViewControllers.TryGetValue(task.Id, out _))
                {
                    AddTaskViewController(task);
                }
            }

            PrepareQuestViewColors(_description.ViewType, _questModel.IsPinnedByPlayer);
        }

        // PORTED_RVA: 0x5c67578
        private void RemoveTaskViewController(ITask task)
        {
            AnimationHandler.RemoveTaskAnimation(task.Id);
            _taskViewControllers[task.Id].Dispose();
            Destroy(_taskViewControllers[task.Id].gameObject);
            _taskViewControllers.Remove(task.Id);

            if (_taskPauseReasonObservers.TryGetValue(task.Id, out List<IRequirementObserver> observers))
            {
                foreach (IRequirementObserver observer in observers)
                {
                    observer.Detach();
                    observer.Changed -= OnTaskPauseReasonChanged;
                }
                _taskPauseReasonObservers.Remove(task.Id);
            }
        }

        // PORTED_RVA: 0x5c67d28
        private void AddTaskViewController(ITask task)
        {
            ITaskViewDescription taskViewDescription = task.Description;
            TaskViewController prefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetComponent<TaskViewController>("prefab_TaskView");
            TaskViewController controller = Instantiate(prefab, transform);
            controller.Init(_manager, task, taskViewDescription, AnimationHandler);
            _taskViewControllers.Add(task.Id, controller);

            if (!TryGetPauseReasonDescription(taskViewDescription, out PauseReasonsQuestTaskViewLogicDescription pauseReasonDescription))
            {
                return;
            }

            _taskPauseReasonObservers.TryAdd(task.Id, new List<IRequirementObserver>(pauseReasonDescription.PauseReasons.Count));
            List<IRequirementObserver> observers = _taskPauseReasonObservers[task.Id];
            foreach (IQuestTaskViewPauseReasonDescription reason in pauseReasonDescription.PauseReasons)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(
                    reason.Requirement.Type,
                    _manager.Player,
                    reason.Requirement);
                observer.Attach();
                observer.Changed += OnTaskPauseReasonChanged;
                observers.Add(observer);
            }
        }

        // PORTED_RVA: 0x5c67b4c
        private IEnumerable<ITask> SelectActiveTasksOnThisLocation(IEnumerable<ITask> activeTasks)
        {
            return activeTasks
                .OrderBy(task => task.State != TaskState.InProcess)
                .ThenBy(task => task.Description.SortOrder)
                .ToList();
        }

        // PORTED_RVA: 0x5c68b5c
        private IEnumerable<ITask> SelectViewedTasksInHudOrder()
        {
            return SelectActiveTasksOnThisLocation(_taskViewControllers.Keys.Select(taskId => _questModel.Tasks[taskId]));
        }

        // PORTED_RVA: 0x5c68c2c
        private void SortTaskViewsInHierarchy()
        {
            foreach (ITask task in SelectViewedTasksInHudOrder())
            {
                _taskViewControllers[task.Id].SetAsLastSibling();
            }
        }

        // PORTED_RVA: 0x5c68628
        private void PrepareQuestViewColors(QuestViewType viewType, bool isPinnedByPlayer)
        {
            int state = viewType == QuestViewType.Daily
                ? 2
                : (viewType == QuestViewType.Side ? 1 : 0);
            _container.QuestColorStateGroup.State = isPinnedByPlayer ? 0 : state;
        }

        // PORTED_RVA: 0x5c68fbc
        public void FocusQuest()
        {
            foreach (ITask task in SelectViewedTasksInHudOrder())
            {
                if (_taskViewControllers[task.Id].TryFocus())
                {
                    break;
                }
            }
        }

        // PORTED_RVA: 0x5c693d0
        private void OnLocalizeEvent()
        {
            if (_description == null)
            {
                return;
            }

            _container.QuestName.text = LocalizationManager.GetTermTranslation(_description.QuestName, true, 0, true, false, null, null, true);
            _container.QuestDescription.text = LocalizationManager.GetTermTranslation(_description.QuestDescriptionText, true, 0, true, false, null, null, true);
            foreach (TaskViewController taskController in _taskViewControllers.Values)
            {
                taskController.UpdateLocalize();
            }
        }

        // PORTED_RVA: 0x5c69770
        public void TickUpdate()
        {
            if (_unhandledTasks.Count > 0)
            {
                UpdateTasks();
            }
            UpdateControllerQuestTaskViewLogics();
        }

        // PORTED_RVA: 0x5c66908
        private void UpdateTasks()
        {
            IEnumerable<ITask> tasks = SelectActiveTasksOnThisLocation(_questModel.GetActiveTasks())
                .Concat(_unhandledTasks.Select(taskId => _questModel.Tasks[taskId]));

            bool addedAny = false;
            foreach (ITask task in tasks)
            {
                if (task.State == TaskState.Empty)
                {
                    continue;
                }

                if (!_taskViewControllers.TryGetValue(task.Id, out _))
                {
                    AddTaskViewController(task);
                    addedAny = true;
                }

                PrepareTaskForAnimation(task.Id);
            }

            if (addedAny)
            {
                SortTaskViewsInHierarchy();
            }

            PrepareQuestViewColors(_description.ViewType, _questModel.IsPinnedByPlayer);
            GroupAndDisplayPausedTasksByPauseReasons();
            _unhandledTasks.Clear();
        }

        // PORTED_RVA: 0x5c66fa4
        private void UpdateControllerQuestTaskViewLogics()
        {
            foreach (TaskViewController taskController in _taskViewControllers.Values)
            {
                taskController.UpdateQuestTaskViewLogics();
            }
        }

        // PORTED_RVA: 0x5c6982c
        private void GroupAndDisplayPausedTasksByPauseReasons()
        {
            HashSet<string> shownPauseReasons = new HashSet<string>();
            Dictionary<string, ITaskInfo> taskInfos = _manager.Player.QuestsCollection.GetQuestInfo(_questModel.Id)
                .GetAllTaskInfo()
                .ToDictionary(taskInfo => taskInfo.Id, taskInfo => taskInfo);

            foreach (string taskId in _taskViewControllers.Keys)
            {
                if (!taskInfos.TryGetValue(taskId, out ITaskInfo taskInfo))
                {
                    continue;
                }

                if (taskInfo == null || taskInfo.State != TaskState.Paused)
                {
                    _taskViewControllers[taskId].SetActive(true);
                    continue;
                }

                IEither<Unit, IQuestTaskViewPauseReasonDescription> activeReason = TryGetActivePauseReason(taskInfo);
                TaskViewController taskViewController = _taskViewControllers[taskId];
                bool isVisible = activeReason.IsRight && shownPauseReasons.Add(activeReason.AsRight.Description);
                taskViewController.SetActive(isVisible);
            }
        }

        // PORTED_RVA: 0x5c6a150
        private IEither<Unit, IQuestTaskViewPauseReasonDescription> TryGetActivePauseReason(ITaskInfo taskInfo)
        {
            if (!TryGetPauseReasonDescription(taskInfo.Description, out PauseReasonsQuestTaskViewLogicDescription pauseReasonDescription))
            {
                return new Left<Unit, IQuestTaskViewPauseReasonDescription>(Unit.unit);
            }
            return pauseReasonDescription.GetActiveReason(_manager.EntityContext);
        }

        // PORTED_RVA: 0x5c6894c
        private static bool TryGetPauseReasonDescription(ITaskViewDescription taskViewDescription, out PauseReasonsQuestTaskViewLogicDescription pauseReasonDescription)
        {
            pauseReasonDescription = null;
            if (!taskViewDescription.Logics.TryGetValue("pause_reasons", out IQuestTaskViewLogicDescription logicDescription))
            {
                return false;
            }
            pauseReasonDescription = logicDescription as PauseReasonsQuestTaskViewLogicDescription;
            return pauseReasonDescription != null;
        }

        // PORTED_RVA: 0x5c670f0
        private void Attach()
        {
            _container.QuestPanelButton.onClick.AddListener(FocusQuest);
            _questModel.TaskChangedEvent += OnTaskChanged;
            LocalizationManager.OnLocalizeEvent += OnLocalizeEvent;
        }

        // PORTED_RVA: 0x5c6a484
        private void Detach()
        {
            _container.QuestPanelButton.onClick.RemoveListener(FocusQuest);
            _questModel.TaskChangedEvent -= OnTaskChanged;
            LocalizationManager.OnLocalizeEvent -= OnLocalizeEvent;
        }

        // PORTED_RVA: 0x5c6a660
        private void OnTaskPauseReasonChanged(IRequirementObserver observer)
        {
            GroupAndDisplayPausedTasksByPauseReasons();
        }

        // PORTED_RVA: 0x5c6a664
        private void OnTaskChanged(string questId, string taskId)
        {
            _unhandledTasks.Add(taskId);
        }

        // PORTED_RVA: 0x5c697cc
        private void PrepareTaskForAnimation(string taskId)
        {
            _taskViewControllers[taskId].HandleTask();
        }

        // PORTED_RVA: 0x5c6a870
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            Detach();
            foreach (TaskViewController taskController in _taskViewControllers.Values)
            {
                taskController.Dispose();
            }
            _taskViewControllers.Clear();
            AnimationHandler.Dispose();

            foreach (IRequirementObserver observer in _taskPauseReasonObservers.SelectMany(x => x.Value))
            {
                observer.Detach();
                observer.Changed -= OnTaskPauseReasonChanged;
            }
            _taskPauseReasonObservers.Clear();
            CallDisposed();
        }

        // PORTED_RVA: 0x5c6aeb0
        public QuestViewController()
        {
        }
    }
}
