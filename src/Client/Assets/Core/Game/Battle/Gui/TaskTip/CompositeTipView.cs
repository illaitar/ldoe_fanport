// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.CompositeTipView
using System.Collections.Generic;
using Assets.Core.Factory;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class CompositeTipView : TaskTipView<CompositeTaskTipDescription>
    {
        private readonly List<ITaskTipView> _taskTips;
        private readonly HashSet<ITaskTipView> _shownTips = new HashSet<ITaskTipView>();

        // PORTED_RVA: 0x4c96a90
        public CompositeTipView(CompositeTaskTipDescription description, BattleController battleController)
            : base(description, battleController)
        {
            _taskTips = new List<ITaskTipView>(Description.TaskTips.Count);
            foreach (ITaskTipDescription tip in Description.TaskTips)
            {
                _taskTips.Add(FactoryManager.Factory.Build<ITaskTipView>(tip.Type, tip, battleController));
            }
        }

        // PORTED_RVA: 0x4c970d4
        protected override void OnShow()
        {
            UpdateTaskViewState();
        }

        // PORTED_RVA: 0x4c970d8
        private void UpdateTaskViewState()
        {
            foreach (ITaskTipView tipView in _taskTips)
            {
                if (tipView.Check())
                {
                    ShowTip(tipView);
                }
                else
                {
                    HideTip(tipView);
                }
            }
        }

        // PORTED_RVA: 0x4c971f8
        public override void Update()
        {
            foreach (ITaskTipView shownTip in _shownTips)
            {
                shownTip.Update();
            }

            UpdateTaskViewState();
        }

        // PORTED_RVA: 0x4c9739c
        private void ShowTip(ITaskTipView tipView)
        {
            if (!_shownTips.Contains(tipView))
            {
                tipView.Show();
                _shownTips.Add(tipView);
            }
        }

        // PORTED_RVA: 0x4c974a0
        private void HideTip(ITaskTipView tipView)
        {
            if (_shownTips.Contains(tipView))
            {
                tipView.Hide();
                _shownTips.Remove(tipView);
            }
        }

        // PORTED_RVA: 0x4c975a4
        protected override void OnHide()
        {
            foreach (ITaskTipView tipView in _taskTips)
            {
                HideTip(tipView);
            }
        }

        // PORTED_RVA: 0x4c976d0
        protected override void OnDispose()
        {
            foreach (ITaskTipView tipView in _taskTips)
            {
                tipView.Dispose();
            }

            _taskTips.Clear();
        }
    }
}
