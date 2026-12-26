// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog.ThreePictureTutorialSubDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public sealed class ThreePictureTutorialSubDialogController : BaseTutorialSubDialogController<ThreePictureTutorialSubDialogView>
    {
        private int _currentPage;

        // PORTED_RVA: 0x4f28b78
        public ThreePictureTutorialSubDialogController(GameManager manager, ThreePictureTutorialSubDialogView view)
            : base(manager, view)
        {
        }

        // PORTED_RVA: 0x4f28bd8
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x4f28bdc
        protected override void OnDeactivate()
        {
        }
    }
}
