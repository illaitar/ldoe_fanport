// PORTED_CLASS: Assets.Core.Manager.ModelViews.TaskTipsModelView
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.TaskTip;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Client.Models.Common;

namespace Assets.Core.Manager.ModelViews
{
    public sealed class TaskTipsModelView : IUpdated
    {
        private readonly GameManager _manager;
        private readonly Dictionary<ITask, TaskTipModel> _tips = new Dictionary<ITask, TaskTipModel>();
        private readonly HashSet<ITask> _tipsToRemove = new HashSet<ITask>();
        private EntityContext _context;
        private TaskTipModel _currentTip = TaskTipModel.EmptyTip;
        private TaskTipModel _userSelectedTip = TaskTipModel.EmptyTip;
        private bool _inited;

        // PORTED_RVA: 0x584eff8
        // PORTED_RVA: 0x584f0a8
        public event Action<TaskTipModel> EventShowTip;

        // PORTED_RVA: 0x584f158
        public TaskTipsModelView(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x584f300
        public void Init()
        {
            _context = _manager.EntityContext;
            _inited = true;
        }

        // PORTED_RVA: 0x584f33c
        public bool TryAddUserSelectedTip(ITask task, ITaskTipDescription taskTipDescription)
        {
            bool result = TryAddTip(task, taskTipDescription);
            if (result)
            {
                _userSelectedTip = _tips[task];
            }

            return result;
        }

        // PORTED_RVA: 0x584f3d0
        public bool TryAddTip(ITask task, ITaskTipDescription taskTipDescription)
        {
            if (!_tips.ContainsKey(task))
            {
                if (!CheckTip(taskTipDescription))
                {
                    return false;
                }

                _tips.Add(task, new TaskTipModel(task, taskTipDescription));
            }

            return true;
        }

        // PORTED_RVA: 0x584f58c
        public void CompleteTip(ITask task)
        {
            if (_tips.TryGetValue(task, out TaskTipModel tip))
            {
                tip.Complete();
            }
        }

        // PORTED_RVA: 0x584f60c
        public void Update(double deltaTime)
        {
            if (!_inited)
            {
                return;
            }

            RemoveCompletedTips();
            UpdateTips((float)deltaTime);
            ShowCurrentTip();
        }

        // PORTED_RVA: 0x584fb2c
        private void ShowCurrentTip()
        {
            TaskTipModel selected = SelectCurrentTip();
            if (selected != _currentTip)
            {
                _currentTip = selected;
                CallShowTip(_currentTip);
            }
        }

        // PORTED_RVA: 0x584fb8c
        private TaskTipModel SelectCurrentTip()
        {
            if (_userSelectedTip != TaskTipModel.EmptyTip)
            {
                return _userSelectedTip;
            }

            TaskTipModel selected = TaskTipModel.EmptyTip;
            foreach (TaskTipModel tip in _tips.Values)
            {
                if (tip.GetPriority(_context) > selected.GetPriority(_context))
                {
                    selected = tip;
                }
            }

            return selected;
        }

        // PORTED_RVA: 0x584f648
        private void RemoveCompletedTips()
        {
            foreach (ITask key in _tips.Keys)
            {
                MarkToRemove(_tips[key], key);
            }

            foreach (ITask key in _tipsToRemove)
            {
                if (_tips[key] == _userSelectedTip)
                {
                    _userSelectedTip = TaskTipModel.EmptyTip;
                }

                _tips.Remove(key);
            }

            _tipsToRemove.Clear();
        }

        // PORTED_RVA: 0x584f9cc
        private void UpdateTips(float deltaTime)
        {
            foreach (TaskTipModel tip in _tips.Values)
            {
                tip.Update(deltaTime);
            }
        }

        // PORTED_RVA: 0x584fe08
        private void MarkToRemove(TaskTipModel currentTip, ITask tipKey)
        {
            if (!currentTip.Completed && CheckTip(currentTip.Description))
            {
                return;
            }

            currentTip.Complete();
            _tipsToRemove.Add(tipKey);
        }

        // PORTED_RVA: 0x584f4b4
        private bool CheckTip(ITaskTipDescription taskTipDescription)
        {
            return taskTipDescription.Check(_context.Player, _context.Arguments);
        }

        // PORTED_RVA: 0x584fdec
        private void CallShowTip(TaskTipModel taskTipModel)
        {
            EventShowTip?.Invoke(taskTipModel);
        }

        // PORTED_RVA: 0x584ff58
        public void Clear()
        {
            _tipsToRemove.UnionWith(_tips.Keys);
            RemoveCompletedTips();
        }

        // PORTED_RVA: 0x584ffdc
        public void Dispose()
        {
            _inited = false;
            Clear();
        }
    }
}
