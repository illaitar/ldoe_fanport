// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.HealthBar.TweenAnimatedImageViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.HealthBar
{
    public class TweenAnimatedImageViewController
    {
        private readonly global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.TweenAnimatedImageContainer _container;

        // PORTED_RVA: 0x4cd90cc
        public TweenAnimatedImageViewController(global::Assets.Core.Game.Battle.Gui.MainUI.HealthBar.TweenAnimatedImageContainer container)
        {
            _container = container;
        }

        // PORTED_RVA: 0x4cd90fc
        public void Show(bool immediately = false)
        {
            _container.CanvasGroup.alpha = 1f;
            _container.Animation.Play(immediately, null);
        }

        // PORTED_RVA: 0x4cd9158
        public void Hide()
        {
            _container.Animation.StopAndReset();
            _container.CanvasGroup.alpha = 0f;
        }
    }
}
