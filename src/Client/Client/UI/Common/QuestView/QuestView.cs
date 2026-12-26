using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using Assets.Core.UI.Common;
using Client.UI.Common.QuestTaskView;
using TMPro;
using UnityEngine;
using Extensions;

namespace Client.UI.Common.QuestView
{
    public class QuestView : ViewBase, IQuestView
    {
        [SerializeField]
        private CustomText _questTitle;

        [SerializeField]
        private CustomText _questDescription;

        [Space]
        [SerializeField]
        private bool _isDrawTaskList;

        [SerializeField]
        private QuestTaskView.QuestTaskView _activeTaskView;

        [SerializeField]
        private QuestTaskListView _questTaskListView;

        [Space]
        [SerializeField]
        private StateElementBase _state;

        [Space]
        [SerializeField]
        private List<RewardCell> _rewardCells;

        public bool IsDrawTaskList => _isDrawTaskList;

        protected override void OnInit()
        {
        }

        protected override void OnDispose()
        {
        }

        public void SetActive(bool isActive)
        {
            GameObject.SetSafeActive(isActive);
        }

        public void DrawQuest(string questTitle, string questDescription)
        {
            _questTitle.text = questTitle;
            if (_questDescription != null)
            {
                _questDescription.text = questDescription;
            }
        }

        public void DrawRewards(GameManager manager, IEnumerable<SingleRewardInfo> rewardInfos)
        {
            RewardsDrawer.DrawRewards(manager, _rewardCells, rewardInfos);
        }

        public void DrawTasks(IEnumerable<ITaskInfo> taskInfo)
        {
            if (_isDrawTaskList && _questTaskListView != null)
            {
                _questTaskListView.Draw(taskInfo);
            }
        }

        public void DrawActiveTask(ITaskInfo taskInfo)
        {
            if (!_isDrawTaskList && _activeTaskView != null)
            {
                _activeTaskView.Draw(taskInfo);
            }
        }

        public void SetState(int state)
        {
            _state.State = state;
        }
    }
}
