using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.QuestsNew;
using Assets.Core.UI.Common;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.QuestTaskView
{
    public class QuestTaskListView : ViewBase
    {
        [SerializeField]
        private QuestTaskView _taskPrefab;

        [SerializeField]
        private Transform _taskContainer;

        private readonly List<QuestTaskView> _taskList = new List<QuestTaskView>();

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }

        public void Draw(IEnumerable<ITaskInfo> tasks)
        {
            int index = 0;
            foreach (ITaskInfo task in tasks)
            {
                if (_taskList.Count <= index)
                {
                    _taskList.Add(CreateNewOne());
                }
                _taskList[index].Draw(task);
                _taskList[index].Root.SetActive(true);
                index++;
            }
            for (; index < _taskList.Count; index++)
            {
                _taskList[index].Root.SetActive(false);
            }
        }

        private QuestTaskView CreateNewOne()
        {
            _taskPrefab.Root.SetSafeActive(false);
            return Object.Instantiate(_taskPrefab, _taskContainer, false);
        }
    }
}
