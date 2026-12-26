// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EmptyLabReputationProgressAnimationController
using Assets.Core.Game.Dialogs.Inventory.Containers;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class EmptyLabReputationProgressAnimationController : ILabReputationProgressAnimationController
    {
        private readonly LabReputationItemsContainer _container;

        // PORTED_RVA: 0x5038dcc
        public EmptyLabReputationProgressAnimationController(LabReputationItemsContainer container)
        {
            _container = container;
        }

        // PORTED_RVA: 0x5038dfc
        public void Show()
        {
            _container.UpLevelNotifyAnimation.CanvasGroup.alpha = 0f;
        }

        // PORTED_RVA: 0x5038e2c
        public void UpdateProgress()
        {
        }

        // PORTED_RVA: 0x5038e30
        public void Hide()
        {
        }
    }
}
