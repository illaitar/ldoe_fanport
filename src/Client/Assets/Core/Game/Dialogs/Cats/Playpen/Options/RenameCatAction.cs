// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.Options.RenameCatAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;

namespace Assets.Core.Game.Dialogs.Cats.Playpen.Options
{
    public class RenameCatAction : AbstractCatButtonAction
    {
        private readonly OverlayDialogsController _overlayDialogsController;
        private readonly CatsModel _catsModel;

        // PORTED_RVA: 0x528a110
        public override string Id => "rename_cat";
        // PORTED_RVA: 0x528a150
        public override bool IsActive => true;

        // PORTED_RVA: 0x52896cc
        public RenameCatAction(GameManager manager, OverlayDialogsController overlayDialogsController)
            : base(manager)
        {
            _catsModel = manager.Player.CatsModel;
            _overlayDialogsController = overlayDialogsController;
        }

        // PORTED_RVA: 0x528a158
        public override void Do()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RenameDialogController dialog = _overlayDialogsController.Get<RenameDialogController>("rename");
            dialog.SetName(_catStack.Name);
            dialog.AddOnConfirm(OnRenamingConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x528a284
        private void OnRenamingConfirmed(string name)
        {
            _catsModel.SetName(_catStack, name);
        }
    }
}
