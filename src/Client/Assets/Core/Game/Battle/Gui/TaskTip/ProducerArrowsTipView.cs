// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.ProducerArrowsTipView
using Assets.Core.Factory;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public sealed class ProducerArrowsTipView : TaskTipView<ProducerArrowsTipDescription>
    {
        private ITaskTipDescription _arrow;
        private ITaskTipView _view;
        private bool _shown;
        private bool _visible;

        // PORTED_RVA: 0x4c97ec4
        public ProducerArrowsTipView(ProducerArrowsTipDescription description, BattleController battleController)
            : base(description, battleController)
        {
        }

        // PORTED_RVA: 0x4c97f24
        protected override void OnShow()
        {
            _visible = true;
            Sync();
        }

        // PORTED_RVA: 0x4c9824c
        public override void Update()
        {
            if (!_visible)
            {
                return;
            }

            Sync();
            if (_shown)
            {
                _view.Update();
            }
        }

        // PORTED_RVA: 0x4c98310
        protected override void OnHide()
        {
            _visible = false;
            HideView();
        }

        // PORTED_RVA: 0x4c983d4
        protected override void OnDispose()
        {
            OnHide();
            DisposeView();
        }

        // PORTED_RVA: 0x4c97f30
        private void Sync()
        {
            ITaskTipDescription arrow = Description.Arrow;
            if (arrow != _arrow)
            {
                DisposeView();
                _arrow = arrow;
                if (_arrow != null)
                {
                    _view = FactoryManager.Factory.Build<ITaskTipView>(_arrow.Type, _arrow, BattleController);
                }
            }

            if (_view != null)
            {
                if (_view.Check())
                {
                    if (!_shown)
                    {
                        _shown = true;
                        _view.Show();
                    }
                }
                else
                {
                    HideView();
                }
            }
        }

        // PORTED_RVA: 0x4c98318
        private void HideView()
        {
            if (_shown)
            {
                _shown = false;
                _view.Hide();
            }
        }

        // PORTED_RVA: 0x4c983f4
        private void DisposeView()
        {
            HideView();
            _view?.Dispose();
            _view = null;
            _arrow = null;
        }
    }
}
