// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Playpen.Options.RemoveCatAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Cats.Playpen.Options
{
    public class RemoveCatAction : AbstractCatButtonAction
    {
        private readonly OverlayDialogsController _overlayDialogsController;
        private readonly ConfirmRemoveCatOptionsDescription _removeDialogParams;
        private readonly CatsModel _catsModel;

        // PORTED_RVA: 0x5289f40
        public override string Id => "remove_cat";
        // PORTED_RVA: 0x5289f80
        public override bool IsActive => !(_catStack is CatInventoryStack adultCat) || (!adultCat.Busy && !adultCat.InHouse);

        // PORTED_RVA: 0x5289814
        public RemoveCatAction(GameManager manager, OverlayDialogsController overlayDialogsController, ConfirmRemoveCatOptionsDescription removeDialogParams)
            : base(manager)
        {
            _catsModel = manager.Player.CatsModel;
            _overlayDialogsController = overlayDialogsController;
            _removeDialogParams = removeDialogParams;
        }

        // PORTED_RVA: 0x5289fa0
        public override void Do()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            YesNoDialog dialog = _overlayDialogsController.Get<YesNoDialog>("yes_no");
            dialog.Setup(_removeDialogParams.Caption, _removeDialogParams.Body, _removeDialogParams.Confirm, true);
            dialog.AddOnConfirm(OnDeleteConfirmClick);
            dialog.Show();
        }

        // PORTED_RVA: 0x528a0c8
        private void OnDeleteConfirmClick(bool result)
        {
            if (result && _catsModel.CanRemoveCat(_catStack))
            {
                _catsModel.RemoveCat(_catStack);
            }
        }
    }
}
