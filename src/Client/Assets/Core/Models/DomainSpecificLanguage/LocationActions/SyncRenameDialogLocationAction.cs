// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.SyncRenameDialogLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Sync.Controllers.Social;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class SyncRenameDialogLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BattleContext _context;
        private readonly CharacterModel _character;
        private SyncRenameDialog _renameDialog;

        // PORTED_RVA: 0x45b387c
        public SyncRenameDialogLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target) : base(description, context, owner, target)
        {
            _context = context;
            _character = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x45b3954
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45b3958
        protected override void OnStart()
        {
            _character.States.Deactivate("default");
            _character.States.Activate("busy");
            _renameDialog = _context.ManagerModelView.ModalDialogsManager.SyncRenameDialog;
            if (!_renameDialog.CanBeUsed)
            {
                _renameDialog.Blocked = false;
                Complete();
                return;
            }

            _context.ManagerModelView.DialogsModel.HideDialogImmediate();
            _context.ManagerModelView.DialogsModel.HideAllOverlayDialogs(false);
            AttachDialog();
            _renameDialog.Show();
        }

        // PORTED_RVA: 0x45b3cb0
        private void OnConfirmed(string result)
        {
            Complete();
        }

        // PORTED_RVA: 0x45b3cf8
        private void OnCanceled()
        {
            Complete();
        }

        // PORTED_RVA: 0x45b3d40
        public override void Update(double deltaTime)
        {
            _character.ChangeSpeed(0f);
            _character.ClearDpadSpeed();
        }

        // PORTED_RVA: 0x45b3d74
        protected override void Completed()
        {
            base.Completed();
            _character.States.Activate("default");
            _character.States.Deactivate("busy");
            DetachDialog();
            _renameDialog = null;
        }

        // PORTED_RVA: 0x45b3b84
        private void AttachDialog()
        {
            if (_renameDialog == null)
            {
                return;
            }

            _renameDialog.Confirmed += OnConfirmed;
            _renameDialog.Canceled += OnCanceled;
        }

        // PORTED_RVA: 0x45b3f04
        private void DetachDialog()
        {
            if (_renameDialog == null)
            {
                return;
            }

            _renameDialog.Confirmed -= OnConfirmed;
            _renameDialog.Canceled -= OnCanceled;
        }

        // PORTED_RVA: 0x45b4030
        protected override void Disposed()
        {
            DetachDialog();
            _renameDialog = null;
        }
    }
}
