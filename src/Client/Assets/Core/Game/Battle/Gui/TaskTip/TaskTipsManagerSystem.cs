// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.TaskTipsManagerSystem
using System.Threading.Tasks;
using Assets.Core.Ecs.System;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class TaskTipsManagerSystem : RateSystem<TaskTipModel>
    {
        private ITaskTipView _currentTipView;
        private readonly GameManager _manager;
        private readonly BattleController _battleController;
        private readonly TaskTipsModelView _tipsModelView;
        private bool _disposed;

        // PORTED_RVA: 0x4c99414
        public TaskTipsManagerSystem(GameManager gameManager, BattleController battleController)
            : base("task", 0.1f, 1)
        {
            _manager = gameManager;
            _battleController = battleController;
            _tipsModelView = _manager.ModelView.TaskTipsModelView;
            _tipsModelView.EventShowTip += ShowTip;
        }

        // PORTED_RVA: 0x4c99540
        private void ShowTip(TaskTipModel tipModel)
        {
            ClearCurrentTipView();
            _currentTipView = FactoryManager.Factory.Build<ITaskTipView>(
                tipModel.Description.Type,
                tipModel.Description,
                _battleController);
            _currentTipView.Show();
            WaitForCompletion(tipModel, _currentTipView);
        }

        // PORTED_RVA: 0x4c998dc
        // PORTED_RVA: 0x4c99b34
        private async void WaitForCompletion(TaskTipModel currentTipModel, ITaskTipView currentTipView)
        {
            while (!_disposed && !currentTipModel.Completed)
            {
                await Task.Yield();
            }

            if (!_disposed)
            {
                currentTipView.Hide();
            }
        }

        // PORTED_RVA: 0x4c999b4
        protected override void Update(TaskTipModel item, double deltaTime)
        {
        }

        // PORTED_RVA: 0x4c999b8
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            _currentTipView?.Update();
        }

        // PORTED_RVA: 0x4c997a8
        private void ClearCurrentTipView()
        {
            if (_currentTipView != null)
            {
                _currentTipView.Hide();
                _currentTipView.Dispose();
                _currentTipView = null;
            }
        }

        // PORTED_RVA: 0x4c99a94
        public void Dispose()
        {
            _disposed = true;
            ClearCurrentTipView();
            _tipsModelView.EventShowTip -= ShowTip;
        }
    }
}
