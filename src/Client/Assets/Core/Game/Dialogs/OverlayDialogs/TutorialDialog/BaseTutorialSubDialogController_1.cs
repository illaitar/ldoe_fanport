// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog.BaseTutorialSubDialogController`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public abstract class BaseTutorialSubDialogController<TSubDialogView> : BaseCoreController, ITutorialSubDialogController where TSubDialogView : ITutorialSubDialogView
    {
        protected readonly GameManager _manager;
        protected readonly TSubDialogView _view;

        // PORTED_RVA: 0x7f9e098
        protected BaseTutorialSubDialogController(GameManager manager, TSubDialogView view)
        {
            _manager = manager;
            _view = view;
        }

        // PORTED_RVA: 0x7f9e0dc
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x7f9e0e0
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x7f9e0e4
        public virtual void Show(ITutorialSubDialogPageDescription description, string analyticsCategory, string analyticsAction, string windowId)
        {
            _view.Root.SetSafeActive(true);
            _view.UpdatePage(_manager, description);
            _manager.AnalyticsManager.SendTutorialPageOpen(analyticsCategory, analyticsAction, description.Order, windowId);
        }

        // PORTED_RVA: 0x7f9e2c8
        public void Hide()
        {
            _view.Root.SetSafeActive(false);
        }
    }
}
