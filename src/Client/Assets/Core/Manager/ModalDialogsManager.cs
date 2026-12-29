using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Auth;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.Overlay;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.News;
using Assets.Core.Sync.Controllers.Social;
using Assets.Core.Sync.Views.Dialog.Recipes;
using Assets.Core.Sync.Views.Social.Invites;
using Client.Manager.ModelViews;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class ModalDialogsManager : MonoManagerBase
    {
        public CloseAppDialogController CloseAppDialog;
        public PlaytestProgressResetDialog PlaytestProgressResetDialog;
        public ConnectionLostDialogController ConnectionLostDialog;
        public SignInDialogController SignInDialog;
        public KefirIdProviderDialogController KefirIdProviderDialog;
        public AccountSwitchDialogController AccountSwitchDialog;
        public AccountSwitchConfirmDialogController AccountSwitchConfirmDialog;
        public ServerSelectionDialogController ServerSelectionDialogController;
        public LicenseDialogController LicenseDialogController;
        public UpdateGameDialogController UpdateGameDialogController;
        public ActionInProgressDialog ActionInProgressDialog;
        public SystemRequirementsDialogController SystemRequirementsDialogController;
        public NotifyAndQuitDialog NotifyAndQuitDialog;
        public NotifyAndQuitDialog SaveOutdatedDialog;
        public RenameDialogController RenameDialog;
        public CountdownDialogView CountdownDialogView;
        public SyncRecipeNotifyView SyncRecipeNotifyView;
        public SyncRenameDialog SyncRenameDialog;
        public SystemNotificationDialog SystemNotificationDialog;
        public ShowMessageNotifyDialog ShowMessageNotifyDialog;
        public NewsDialog NewsDialog;
        public IdfaDialog IdfaDialog;
        public ModalDialogController PlatformRemovedNotificationDialog;
        public SB2420Dialog ConfirmLawProhibitionDialog;
        [SerializeField]
        private WindowLayerContext _windowLayerContext;
        private readonly DialogModelFactory _dialogModelFactory = new DialogModelFactory();
        private global::Assets.Core.Game.Dialogs.Overlay.OverlayDialogsController _overlayDialogsController;
        private GameManager _manager;

        public DialogsModel OverlayDialogs { get; } = new DialogsModel();

        public bool CanShowUiToolkitDialog(string dialogId)
        {
            return _dialogModelFactory.CanCreate(dialogId);
        }

        public IShowDialogIntention ShowUiToolkitDialog(string dialogId, IDictionary<string, object> param)
        {
            DialogModel dialogModel = _dialogModelFactory.Create(_manager, dialogId, param);
            OverlayDialogs.Show(dialogModel);
            return dialogModel;
        }

        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            _manager = manager;
            _overlayDialogsController = new global::Assets.Core.Game.Dialogs.Overlay.OverlayDialogsController(manager, OverlayDialogs, _windowLayerContext, manager.LoadManager.GetLoader(LoaderType.OverlayDialogs));
            _overlayDialogsController.Activate();
            manager.ModelView.DialogsModel.SetUiToolkitDialogs(OverlayDialogs);
            CloseAppDialog.Init(manager);
            PlaytestProgressResetDialog.Init(manager);
            ConnectionLostDialog.Init(manager);
            SignInDialog.Init(manager);
            KefirIdProviderDialog.Init(manager);
            AccountSwitchDialog.Init(manager);
            AccountSwitchConfirmDialog.Init(manager);
            ServerSelectionDialogController.Init(manager);
            LicenseDialogController.Init(manager);
            UpdateGameDialogController.Init(manager);
            ActionInProgressDialog.Init(manager);
            SystemRequirementsDialogController.Init(manager);
            NotifyAndQuitDialog.Init(manager);
            SaveOutdatedDialog.Init(manager);
            RenameDialog.Init(manager);
            SyncRenameDialog.Init(manager);
            // DISABLED_SCOPE: SyncRecipeNotifyView skipped in offline single-player mode
            ShowMessageNotifyDialog.Init(manager);
            NewsDialog.Init(manager);
            IdfaDialog.Init(manager);
            PlatformRemovedNotificationDialog.Init(manager);
            SystemNotificationDialog.Init(manager);
            ConfirmLawProhibitionDialog.Init(manager);
            return CompletedAwaiter.Default<Unit>();
        }

        public override void Dispose()
        {
            CloseAppDialog.Dispose();
            PlaytestProgressResetDialog.Dispose();
            ConnectionLostDialog.Dispose();
            SignInDialog.Dispose();
            KefirIdProviderDialog.Dispose();
            AccountSwitchDialog.Dispose();
            AccountSwitchConfirmDialog.Dispose();
            ServerSelectionDialogController.Dispose();
            LicenseDialogController.Dispose();
            UpdateGameDialogController.Dispose();
            ActionInProgressDialog.Dispose();
            SystemRequirementsDialogController.Dispose();
            NotifyAndQuitDialog.Dispose();
            SaveOutdatedDialog.Dispose();
            RenameDialog.Dispose();
            SyncRenameDialog.Dispose();
            // DISABLED_SCOPE: CountdownDialogView skipped in offline single-player mode
            ShowMessageNotifyDialog.Dispose();
            NewsDialog.Dispose();
            IdfaDialog.Dispose();
            PlatformRemovedNotificationDialog.Dispose();
            ConfirmLawProhibitionDialog.Dispose();
            _overlayDialogsController.Deactivate();
            _manager.ModelView.DialogsModel.ClearUiToolkitDialogs();
        }

        public void ShowSyncReferencesNotValidDialog()
        {
            ShowNotifyAndQuitDialog("system_requirements_dialog_title", "sync_error_reload_description", "");
        }

        public void ShowConnectionLostDialog(string error = "")
        {
            ShowNotifyAndQuitDialog("system_requirements_dialog_title", "ui_connection_lost_dialog_text", error);
        }

        public void ShowMaintenanceDialog()
        {
            ShowNotifyAndQuitDialog("ui_maintenance_dialog_title", "ui_maintenance_dialog_text", "");
        }

        public void ShowNotifyAndQuitDialogWithError(string error)
        {
            ShowConnectionLostDialog(error);
        }

        public void ShowNotifyAndQuitDialog(string headerTerm, string textTerm, string error = "")
        {
            NotifyAndQuitDialog.SetHeader(headerTerm);
            NotifyAndQuitDialog.SetText(textTerm);
            NotifyAndQuitDialog.SetError(error);
            NotifyAndQuitDialog.Show();
        }

        public void ShowPlatformRemovedDialog(string uid)
        {
            PlatformRemovedNotificationDialog.SetupParams(new Dictionary<string, object>
            {
                { "uid", uid }
            });
            PlatformRemovedNotificationDialog.Show();
        }
    }
}
