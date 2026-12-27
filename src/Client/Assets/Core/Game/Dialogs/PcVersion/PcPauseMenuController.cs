// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcPauseMenuController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcPauseMenuController : MonoBehaviour
    {
        public PcPauseMenuDialog PauseMenuDialog;
        private GameManager _manager;
        private const string _actionName = "General/Settings";
        private EventsInfo _eventsInfo;

        // PORTED_RVA: 0x4f00a58
        public void Init(GameManager manager, DialogsController dialogsController)
        {
            _manager = manager;
            _eventsInfo = manager.InputController.InputSource.GetBindingInfo(_actionName).EventsInfo;
            _eventsInfo.ButtonDownEventSource.Callback += ShowDialog;
            PauseMenuDialog.Init(manager, dialogsController, _manager.References.GetDialogDescription(dialogsController.CurrentDialogId));
        }

        // PORTED_RVA: 0x4f00bac
        private void ShowDialog(PointerEventData eventData)
        {
            DialogModelView dialogModelView = _manager.ModelView.DialogsModel;
            if (!dialogModelView.IsChatShowed)
            {
                if (dialogModelView.OpenedOverlayDialogsCount == dialogModelView.OpenedOverlayDecorativeDialogsCount)
                {
                    dialogModelView.ShowDialogAsync(new DialogParams("pc_pause_menu_dialog"));
                    return;
                }
                dialogModelView.HideAllOverlayDialogs();
                return;
            }
            dialogModelView.Dialogs.SceneController?.CloseSideChat();
        }

        // PORTED_RVA: 0x4f00cdc
        public void Dispose()
        {
            _eventsInfo.ButtonUpEventSource.Callback -= ShowDialog;
            PauseMenuDialog.Dispose();
        }

        // PORTED_RVA: 0x4f00d80
        public PcPauseMenuController()
        {
        }
    }
}
