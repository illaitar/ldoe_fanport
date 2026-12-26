// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadQuestBinder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew;
using I2.Loc;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadQuestBinder : IVirtualListItem, IDeferredCallHandler, IDisposable
    {
        private readonly GameManager _manager;
        private readonly TrophyRoadCellFactory _cellFactory;
        private readonly VisualTreeAsset _taskTemplate;
        private readonly NewTrophyRoadQuestContainer _view;
        private readonly List<TrophyRoadCellBinder> _cells;
        private readonly List<TrophyRoadTaskBinder> _tasks;
        private readonly List<SingleRewardInfo> _rewardBuffer;
        private ITrophyRoadChapterPart _model;
        private int _index;
        private bool _isSubscribed;
        private bool _isRefreshPending;

        // PORTED_RVA: 0x4d72adc
        public NewTrophyRoadQuestContainer Root => _view;

        // PORTED_RVA: 0x4d72ae4
        public VisualElement Element => _view;

        // PORTED_RVA: 0x4d72930
        public TrophyRoadQuestBinder(GameManager manager, NewTrophyRoadQuestContainer view, TrophyRoadCellFactory cellFactory, VisualTreeAsset taskTemplate)
        {
            _cells = new List<TrophyRoadCellBinder>();
            _tasks = new List<TrophyRoadTaskBinder>();
            _rewardBuffer = new List<SingleRewardInfo>();
            _manager = manager;
            _view = view;
            _cellFactory = cellFactory;
            _taskTemplate = taskTemplate;
            _view.RefreshCall.Handler = this;
        }

        // PORTED_RVA: 0x4d72aec
        public void Bind(ITrophyRoadChapterPart model, int index)
        {
            CancelPendingRefresh();
            if (_isSubscribed)
            {
                RemoveModelHandlers();
            }

            _model = model;
            _index = index;
            if (_isSubscribed)
            {
                AddModelHandlers();
            }

            RefreshNow();
        }

        // PORTED_RVA: 0x4d72fdc
        public void Unbind()
        {
            Unsubscribe();
            _model = null;
            _rewardBuffer.Clear();
        }

        // PORTED_RVA: 0x4d73090
        public void Subscribe()
        {
            if (_isSubscribed || _model == null)
            {
                return;
            }

            _isSubscribed = true;
            AddModelHandlers();
        }

        // PORTED_RVA: 0x4d73064
        public void Unsubscribe()
        {
            CancelPendingRefresh();
            if (!_isSubscribed)
            {
                return;
            }

            _isSubscribed = false;
            RemoveModelHandlers();
        }

        // PORTED_RVA: 0x4d730b0
        public void Refresh()
        {
            if (_model == null || _isRefreshPending)
            {
                return;
            }

            _isRefreshPending = true;
            _view.RefreshCall.Request();
        }

        // PORTED_RVA: 0x4d730f4
        public void OnDeferredCall(DeferredCall call)
        {
            FlushRefresh();
        }

        // PORTED_RVA: 0x4d73108
        private void FlushRefresh()
        {
            if (!_isRefreshPending)
            {
                return;
            }

            _isRefreshPending = false;
            RefreshNow();
        }

        // PORTED_RVA: 0x4d72b54
        private void CancelPendingRefresh()
        {
            _isRefreshPending = false;
            _view.RefreshCall.Cancel();
        }

        // PORTED_RVA: 0x4d72fa8
        private void RefreshNow()
        {
            if (_model == null)
            {
                return;
            }

            ApplyTitle();
            ApplyState();
            RebuildRewards();
            RebuildTasks();
        }

        // PORTED_RVA: 0x4d7398c
        public void Dispose()
        {
            Unbind();
            _view.RefreshCall.Handler = null;
            foreach (TrophyRoadCellBinder cell in _cells)
            {
                cell.Dispose();
            }

            _cells.Clear();
            _tasks.Clear();
        }

        // PORTED_RVA: 0x4d72d94
        private void AddModelHandlers()
        {
            if (_model == null)
            {
                return;
            }

            _model.Changed += Refresh;
            _model.PartCompleted += Refresh;
            _model.TaskProgressChanged += Refresh;
        }

        // PORTED_RVA: 0x4d72b7c
        private void RemoveModelHandlers()
        {
            if (_model == null)
            {
                return;
            }

            _model.Changed -= Refresh;
            _model.PartCompleted -= Refresh;
            _model.TaskProgressChanged -= Refresh;
        }

        // PORTED_RVA: 0x4d7311c
        private void ApplyTitle()
        {
            if (_view.Title == null)
            {
                return;
            }

            string questName = GetQuestName();
            string prefix = (_index + 1).ToString();
            string translation = LocalizationManager.GetTranslation(questName);
            _view.Title.text = string.Concat(prefix, ". ", translation.ToUpperInvariant());
        }

        // PORTED_RVA: 0x4d73b54
        private string GetQuestName()
        {
            string questId = _model.Description.QuestId;
            if (string.IsNullOrEmpty(questId))
            {
                return string.Empty;
            }

            return _manager.Player.References.Quests.TryGetValue(questId, out QuestDescription questDescription)
                ? questDescription.QuestName
                : questId;
        }

        // PORTED_RVA: 0x4d7323c
        private void ApplyState()
        {
            _view.EnableInClassList("tr-quest--completed", _model.Completed);
            _view.EnableInClassList("tr-quest--locked", !_model.Started);
        }

        // PORTED_RVA: 0x4d733b0
        private void RebuildRewards()
        {
            if (_view.RewardsPanel == null || !_cellFactory.HasTemplate)
            {
                return;
            }

            PartRewardsInfo rewardsInfo = _model.GetPartRewardsInfo(_manager);
            rewardsInfo.CopyAllRewardsTo(_rewardBuffer);

            int index = 0;
            while (index < _rewardBuffer.Count)
            {
                TrophyRoadCellBinder cell = GetOrCreateCell(index);
                cell.SetDisplayed(true);
                cell.Bind(_rewardBuffer[index]);
                index++;
            }

            while (index < _view.RewardCells.Count)
            {
                GetOrCreateCell(index).SetDisplayed(false);
                index++;
            }
        }

        // PORTED_RVA: 0x4d73c8c
        private TrophyRoadCellBinder GetOrCreateCell(int index)
        {
            if (index < _cells.Count)
            {
                return _cells[index];
            }

            TrophyRoadCellBinder binder = _cellFactory.CreateBinder(GetCellView(index));
            _cells.Add(binder);
            return binder;
        }

        // PORTED_RVA: 0x4d73da8
        private TrophyRoadCellContainer GetCellView(int index)
        {
            if (index < _view.RewardCells.Count)
            {
                return _view.RewardCells[index];
            }

            TrophyRoadCellContainer cellView = _cellFactory.CreateView(_view.RewardsPanel);
            _view.RewardCells.Add(cellView);
            return cellView;
        }

        // PORTED_RVA: 0x4d73590
        private void RebuildTasks()
        {
            if (_view.TaskPanel == null || _taskTemplate == null)
            {
                return;
            }

            TrophyRoadChapterPartQuestInfo questInfo = GetQuestInfo();
            int index = 0;
            foreach (ITaskInfo taskInfo in questInfo.GetActiveTasksInfo())
            {
                TrophyRoadTaskBinder task = GetOrCreateTask(index);
                task.SetDisplayed(true);
                task.Bind(taskInfo);
                index++;
            }

            _view.EnableInClassList("tr-quest--has-tasks", index > 0);
            while (index < _view.Tasks.Count)
            {
                GetOrCreateTask(index).SetDisplayed(false);
                index++;
            }
        }

        // PORTED_RVA: 0x4d73ec4
        private TrophyRoadChapterPartQuestInfo GetQuestInfo()
        {
            return new TrophyRoadChapterPartQuestInfo(_model.Description.QuestId, _model, _manager.Player.QuestsCollection);
        }

        // PORTED_RVA: 0x4d73fb0
        private TrophyRoadTaskBinder GetOrCreateTask(int index)
        {
            if (index < _tasks.Count)
            {
                return _tasks[index];
            }

            TrophyRoadTaskBinder binder = new TrophyRoadTaskBinder(GetTaskView(index));
            _tasks.Add(binder);
            return binder;
        }

        // PORTED_RVA: 0x4d740f4
        private TrophyRoadTaskContainer GetTaskView(int index)
        {
            if (index < _view.Tasks.Count)
            {
                return _view.Tasks[index];
            }

            TrophyRoadTaskContainer taskView = UiToolkitViewUtils.Clone<TrophyRoadTaskContainer>(_taskTemplate, _view.TaskPanel);
            taskView.Build();
            _view.Tasks.Add(taskView);
            return taskView;
        }
    }
}
