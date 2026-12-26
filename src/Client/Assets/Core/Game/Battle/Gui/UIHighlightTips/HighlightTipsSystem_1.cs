// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.HighlightTipsSystem`1
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public abstract class HighlightTipsSystem<T> : global::Assets.Core.Ecs.System.RateSystem<T> where T : global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipModel
    {
        private global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView _currentTipView;

        // PORTED_RVA: 0x6c975f8
        protected HighlightTipsSystem(string id, float rate, int chunkCount = 1)
            : base(id, rate, chunkCount)
        {
        }

        // PORTED_RVA: 0x6c97608
        protected override void Update(T item, double deltaTime)
        {
        }

        // PORTED_RVA: 0x6c9760c
        protected void ShowTip(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipModel currentTipModel, global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView currentTipTipView)
        {
            ClearCurrentHighlightView();
            _currentTipView = currentTipTipView;
            _currentTipView.Show();
            WaitForCompletion(currentTipModel, _currentTipView);
        }

        // PORTED_RVA: 0x6c976f4
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            _currentTipView?.Update(deltaTime);
        }

        // PORTED_RVA: 0x6c977d4
        // PORTED_RVA: 0x847b2dc
        // PORTED_RVA: 0x69c5ac4
        protected async void WaitForCompletion(global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipModel tipModel, global::Assets.Core.Game.Battle.Gui.UIHighlightTips.IHighlightTipView tipView)
        {
            await AsyncExtensions.WaitForConditionAsync(() => tipModel.IsComplete);
            tipView.Hide();
        }

        // PORTED_RVA: 0x6c97878
        protected void ClearCurrentHighlightView()
        {
            if (_currentTipView == null)
            {
                return;
            }

            _currentTipView.Hide();
            _currentTipView.Dispose();
            _currentTipView = null;
        }

        protected abstract void OnDispose();

        // PORTED_RVA: 0x6c979ac
        public void Dispose()
        {
            ClearCurrentHighlightView();
            OnDispose();
        }
    }
}
