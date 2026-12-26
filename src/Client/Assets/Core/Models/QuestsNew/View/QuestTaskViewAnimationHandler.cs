// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestTaskViewAnimationHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestTaskViewAnimationHandler
    {
        private readonly ContentView _animationsDescriptions;
        private readonly IQuest _quest;
        private readonly QuestViewContainer _container;
        private readonly GameManager _manager;
        private readonly Dictionary<string, TaskAnimationStruct> _tasksAnimations = new Dictionary<string, TaskAnimationStruct>();
        private readonly HashSet<string> _tasksToAnimateQueue = new HashSet<string>();
        private readonly int _taskCompletedKey = Animator.StringToHash("ToTaskCompleted");
        private readonly int _taskFailedKey = Animator.StringToHash("ToFailed");
        private readonly int _questCompletedKey = Animator.StringToHash("ToQuestCompleted");
        private readonly int _questFailedKey = Animator.StringToHash("ToQuestFailed");
        private readonly YieldInstruction _waitForTaskPanelFadeAnimation;
        private readonly YieldInstruction _waitForQuestItemFadeAnimation;
        private readonly Dictionary<string, Coroutine> _animateChangedTasksCoroutines = new Dictionary<string, Coroutine>();
        private Action _onTaskAnimationStart;
        private Action _onTaskAnimationPreComplete;
        private Action<string> _onTaskAnimationComplete;

        // PORTED_RVA: 0x5c641dc
        public QuestTaskViewAnimationHandler(GameManager manager, ContentView animationsDescriptions, IQuest quest, QuestViewContainer container)
        {
            _animationsDescriptions = animationsDescriptions;
            _quest = quest;
            _container = container;
            _manager = manager;
            _waitForTaskPanelFadeAnimation = new WaitForSeconds(_container.TaskPanelFadeAnimationDuration);
            _waitForQuestItemFadeAnimation = new WaitForSeconds(_container.QuestItemFadeAnimationDuration);
        }

        // PORTED_RVA: 0x5c64494
        public void SetTaskAnimation(TaskAnimationStruct value)
        {
            _tasksAnimations[value.Id] = value;
        }

        // PORTED_RVA: 0x5c64508
        public void AnimateChangedTasks(HashSet<string> changedTasks, TaskViewContainer taskViewContainer)
        {
            while (changedTasks.Any())
            {
                string taskId = changedTasks.First();
                changedTasks.Remove(taskId);
                _animateChangedTasksCoroutines.Add(taskId, _manager.StartCoroutine(AnimateChangedTasksCoroutine(taskId, taskViewContainer)));
            }
        }

        // PORTED_RVA: 0x5c646d4
        public void AddOnTaskAnimationStart(Action action)
        {
            _onTaskAnimationStart += action;
        }

        // PORTED_RVA: 0x5c64764
        public void AddOnTaskAnimationComplete(Action<string> action)
        {
            _onTaskAnimationComplete += action;
        }

        // PORTED_RVA: 0x5c6480c
        public IEnumerator AnimateQuestCoroutine(QuestsListViewController.QuestState questState)
        {
            bool questFinishingSuccessful = questState == QuestsListViewController.QuestState.FinishAnimationRequested;
            AnimationClip animationClip = questFinishingSuccessful ? _container.QuestCompletedClip : _container.QuestFailedClip;
            int animatorTrigger;
            if (questFinishingSuccessful)
            {
                animatorTrigger = _questCompletedKey;
                yield return _waitForTaskPanelFadeAnimation;
            }
            else
            {
                animatorTrigger = _questFailedKey;
            }

            yield return ShowQuestAnimation(_container, questFinishingSuccessful, animatorTrigger, animationClip);
            yield return HideQuestAnimation();
        }

        // PORTED_RVA: 0x5c648b0
        private IEnumerator ShowQuestAnimation(QuestViewContainer container, bool questFinishingSuccessful, int animatorTrigger, AnimationClip animationClip)
        {
            container.SetQuestBackgroundActive(true);
            container.SetAnimatorRootActive(true);
            container.ChangeQuestBackgroundColorState(questFinishingSuccessful);
            container.Animator.SetTrigger(animatorTrigger);
            container.QuestAnimationsBackgroundFadeAnimation.PlayInvert();

            if (questFinishingSuccessful)
            {
                container.CompletedTextLocalize.Term = _animationsDescriptions.ParamsNode.GetString("quest_completed_description", string.Empty);
            }
            else
            {
                container.FailedTextLocalize.Term = _animationsDescriptions.ParamsNode.GetString("quest_failed_description", string.Empty);
            }

            float duration = Mathf.Max(container.QuestAnimationsBackgroundFadeAnimation.Duration, animationClip.length);
            yield return new WaitForSeconds(duration);
        }

        // PORTED_RVA: 0x5c64990
        private IEnumerator HideQuestAnimation()
        {
            _container.QuestItemFadeAnimation.Play();
            yield return _waitForQuestItemFadeAnimation;
        }

        // PORTED_RVA: 0x5c64638
        private IEnumerator AnimateChangedTasksCoroutine(string changedTaskId, TaskViewContainer taskViewContainer)
        {
            if (_tasksAnimations.TryGetValue(changedTaskId, out TaskAnimationStruct taskAnimation) && taskAnimation.AnimationState != TaskAnimationStateEnum.Empty)
            {
                yield return AnimateSingleTaskCoroutine(changedTaskId, taskViewContainer);
                if (_animateChangedTasksCoroutines.TryGetValue(changedTaskId, out _))
                {
                    _animateChangedTasksCoroutines.Remove(changedTaskId);
                }
            }
        }

        // PORTED_RVA: 0x5c64a4c
        public void AnimateTask(string taskId, TaskAnimationStateEnum animationState, TaskViewContainer taskViewContainer)
        {
            _tasksToAnimateQueue.Add(taskId);
            SetTaskAnimation(new TaskAnimationStruct(taskId, animationState, _quest.Tasks[taskId].Description.SortOrder));
            AnimateChangedTasks(_tasksToAnimateQueue, taskViewContainer);
        }

        // PORTED_RVA: 0x5c64d20
        private IEnumerator AnimateSingleTaskCoroutine(string taskId, TaskViewContainer taskViewContainer)
        {
            _onTaskAnimationStart?.Invoke();
            taskViewContainer.AnimatorContainer.TaskPanelFadeAnimation.Play();
            yield return _waitForTaskPanelFadeAnimation;
            taskViewContainer.SetTaskPanelActive(false);

            TaskAnimationStruct taskAnimation = _tasksAnimations[taskId];
            bool taskCompletedSuccessfully = taskAnimation.AnimationState == TaskAnimationStateEnum.Completed;
            string localizationKey = taskCompletedSuccessfully
                ? _animationsDescriptions.ParamsNode.GetString("task_completed_description", string.Empty)
                : _animationsDescriptions.ParamsNode.GetString("task_failed_description", string.Empty);
            int animationTrigger = taskCompletedSuccessfully ? _taskCompletedKey : _taskFailedKey;

            yield return ShowTaskAnimation(
                taskViewContainer.AnimatorContainer,
                taskCompletedSuccessfully,
                localizationKey,
                animationTrigger,
                taskViewContainer.AnimatorContainer.TaskCompletedClip);

            _onTaskAnimationPreComplete?.Invoke();
            HideTaskAnimation(taskViewContainer.AnimatorContainer);
            yield return _waitForTaskPanelFadeAnimation;
            _onTaskAnimationComplete?.Invoke(taskId);
        }

        // PORTED_RVA: 0x5c64de4
        private IEnumerator ShowTaskAnimation(QuestViewAnimatorContainer container, bool taskCompletedSuccessfully, string localizationKey, int animationTrigger, AnimationClip animationClip)
        {
            container.SetAnimatorRootActive(true);
            container.AnimationsContainerFadeAnimation.PlayInvert();
            if (taskCompletedSuccessfully)
            {
                container.CompletedTextLocalize.Term = localizationKey;
            }
            else
            {
                container.FailedTextLocalize.Term = localizationKey;
            }

            yield return WaitForAnimatorToBecomeActive(container.Animator);
            container.Animator.SetTrigger(animationTrigger);
            yield return new WaitForSeconds(animationClip.length);
        }

        // PORTED_RVA: 0x5c64ec4
        private static IEnumerator WaitForAnimatorToBecomeActive(Animator animator)
        {
            while (!animator.isActiveAndEnabled)
            {
                yield return null;
            }
        }

        // PORTED_RVA: 0x5c64f58
        private void HideTaskAnimation(QuestViewAnimatorContainer container)
        {
            container.AnimationsContainerFadeAnimation.Play();
            container.AnimationsContainerScaleDownAnimation.Play();
        }

        // PORTED_RVA: 0x5c64fa4
        public void RemoveTaskAnimation(string taskId)
        {
            if (_animateChangedTasksCoroutines.TryGetValue(taskId, out Coroutine coroutine))
            {
                _manager.StopCoroutine(coroutine);
                _animateChangedTasksCoroutines.Remove(taskId);
            }
            _tasksToAnimateQueue.Remove(taskId);
        }

        // PORTED_RVA: 0x5c65078
        public void Dispose()
        {
            _onTaskAnimationStart = null;
            _onTaskAnimationPreComplete = null;
            _onTaskAnimationComplete = null;
            _container.StopAllAnimation();
            if (_animateChangedTasksCoroutines.Any())
            {
                foreach (Coroutine coroutine in _animateChangedTasksCoroutines.Values)
                {
                    _manager.StopCoroutine(coroutine);
                }
                _animateChangedTasksCoroutines.Clear();
            }
        }
    }
}
