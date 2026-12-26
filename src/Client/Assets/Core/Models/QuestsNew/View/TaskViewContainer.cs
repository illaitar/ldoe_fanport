// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.TaskViewContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.UI.State;
using Assets.Core.Models.QuestsNew.View.Logics;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Assets.Core.Models.QuestsNew.View
{
    public sealed class TaskViewContainer : MonoBehaviour, ITaskCounterViewLogicContainer, IQuestTaskViewContainer, ITimerQuestTaskViewLogicContainer, IPauseReasonsQuestTaskViewLogicContainer
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Localize _taskTitleLocalize;
        [SerializeField]
        private Localize _pauseReasonLocalize;
        [SerializeField]
        private CustomText _taskTimerText;
        [SerializeField]
        private CustomText _taskGoalText;
        [Space]
        [SerializeField]
        private StateElementBase _taskTitleVisibilityState;
        [SerializeField]
        private StateElementBase _pauseReasonVisibilityState;
        [SerializeField]
        private StateElementBase _taskTimerVisibilityState;
        [SerializeField]
        private StateGameObject _taskGoalVisibilityState;
        [Space]
        public TaskPanelLogicsStateObserver ButtomContainerObserver;
        [Space]
        public QuestViewAnimatorContainer AnimatorContainer;
        [Space]
        public StateGameObject TaskPanelVisibilityState;

        private bool _taskIsPaused;
        private string _pausedGoalText;

        // PORTED_RVA: 0x5c71154
        public void Init(bool taskIsPaused, string pauseReasonDescriptionTerm, bool hasTitle, string titleTerm)
        {
            if (!taskIsPaused || string.IsNullOrEmpty(pauseReasonDescriptionTerm))
            {
                TriggerTitleVisibility(hasTitle);
                TriggerPauseReasonVisibility(false);
            }
            else
            {
                HideLogicExceptPauseReason();
                TriggerPauseReasonVisibility(true);
            }

            _taskTitleLocalize.SetTerm(titleTerm);
            _pauseReasonLocalize.SetTerm(pauseReasonDescriptionTerm);
            TriggerTaskCounterVisibility(false);
            TriggerTaskTimerVisibility(false);
        }

        // PORTED_RVA: 0x5c71314
        public void SetActive(bool state)
        {
            _root.SetSafeActive(state);
        }

        // PORTED_RVA: 0x5c6581c
        public void SetTaskPanelActive(bool isVisible)
        {
            TaskPanelVisibilityState.State = isVisible ? 1 : 0;
        }

        // PORTED_RVA: 0x5c712a4
        public void SetPauseReasonTerm(string term)
        {
            _pauseReasonLocalize.Term = term;
        }

        // PORTED_RVA: 0x5c712bc
        public void TriggerTaskCounterVisibility(bool isVisible)
        {
            if (_taskIsPaused)
            {
                return;
            }
            _taskGoalVisibilityState.State = isVisible ? 1 : 0;
        }

        // PORTED_RVA: 0x5c71320
        public void SetCounterValueText(string text)
        {
            if (!_taskIsPaused)
            {
                _taskGoalText.text = text;
                _pausedGoalText = string.Empty;
                return;
            }
            _pausedGoalText = text;
        }

        // PORTED_RVA: 0x5c712e8
        public void TriggerTaskTimerVisibility(bool isVisible)
        {
            if (_taskIsPaused)
            {
                return;
            }
            _taskTimerVisibilityState.State = isVisible ? 1 : 0;
        }

        // PORTED_RVA: 0x5c71368
        public void TriggerTaskTimerPauseReasonVisibility(bool isVisible)
        {
            if (!_taskIsPaused)
            {
                return;
            }
            _taskTimerVisibilityState.State = isVisible ? 1 : 0;
        }

        // PORTED_RVA: 0x5c71394
        public void SetTimerText(string text)
        {
            if (_taskIsPaused)
            {
                return;
            }
            _taskTimerText.text = text;
        }

        // PORTED_RVA: 0x5c713b8
        public void SetPauseReasonTimerText(string text)
        {
            if (!_taskIsPaused)
            {
                return;
            }
            _taskTimerText.text = text;
        }

        // PORTED_RVA: 0x5c71278
        public void TriggerTitleVisibility(bool isVisible)
        {
            if (_taskIsPaused)
            {
                return;
            }
            _taskTitleVisibilityState.State = isVisible ? 1 : 0;
        }

        // PORTED_RVA: 0x5c713dc
        public void SetTitleTerm(string term)
        {
            if (_taskIsPaused)
            {
                return;
            }
            _taskTitleLocalize.Term = term;
        }

        // PORTED_RVA: 0x5c71228
        public void TriggerPauseReasonVisibility(bool isVisible)
        {
            _taskIsPaused = isVisible;
            _pauseReasonVisibilityState.State = isVisible ? 1 : 0;
            if (string.IsNullOrEmpty(_pausedGoalText))
            {
                return;
            }
            if (!_taskIsPaused)
            {
                _taskGoalText.text = _pausedGoalText;
                _pausedGoalText = string.Empty;
            }
        }

        // PORTED_RVA: 0x5c711fc
        public void HideLogicExceptPauseReason()
        {
            TriggerTaskTimerVisibility(false);
            TriggerTitleVisibility(false);
            TriggerTaskCounterVisibility(false);
        }

        // PORTED_RVA: 0x5c71400
        public TaskViewContainer()
        {
        }
    }
}
