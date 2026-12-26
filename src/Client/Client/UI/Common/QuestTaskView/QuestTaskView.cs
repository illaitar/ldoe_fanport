using System;
using Assets.Core.Models.QuestsNew;
using Assets.Core.UI.Common;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace Client.UI.Common.QuestTaskView
{
    public class QuestTaskView : ViewBase
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private CustomText _taskName;

        [SerializeField]
        private CustomText _taskCounter;

        [SerializeField]
        private StateElementBase _taskState;

        public GameObject Root => _root;
        public CustomText TaskName => _taskName;
        public CustomText TaskCounter => _taskCounter;

        public void Draw(ITaskInfo taskInfo)
        {
            _taskName.text = LocalizationManager.GetTermTranslation(taskInfo.Description.Title);
            (bool hasCounter, int maxCounter) = QuestTaskHelper.GetCounterLogicData(taskInfo.Description);
            _taskCounter.gameObject.SetActive(hasCounter);
            _taskCounter.text = hasCounter
                ? string.Format("{0}/{1}", Math.Min(taskInfo.TaskCounter, maxCounter), maxCounter)
                : string.Empty;
            SetTaskState(taskInfo.State);
        }

        private void SetTaskState(TaskState taskModelState)
        {
            if (taskModelState == TaskState.Completed)
            {
                _taskState.State = 2;
                return;
            }
            _taskState.State = taskModelState == TaskState.InProcess ? 1 : 0;
        }

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }
    }
}
