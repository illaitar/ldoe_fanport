// PORTED_CLASS: Assets.Core.Manager.ModelViews.PreinitializedDialogsModelView
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Preinitialized;

namespace Assets.Core.Manager.ModelViews
{
    public class PreinitializedDialogsModelView
    {
        private readonly DialogModelView _dialogModelView;
        private readonly Dictionary<string, IPreinitializedDialogController> _preinitializedDialogs = new Dictionary<string, IPreinitializedDialogController>();
        private IPreinitializedDialogController _currentDialog;

        // PORTED_RVA: 0x5843378
        public event Action<IPreinitializedDialogController> DialogShown;

        // PORTED_RVA: 0x583aa5c
        public event Action<IPreinitializedDialogController> DialogHidden;

        // PORTED_RVA: 0x583cb84
        public string CurrentDialogId => _currentDialog != null ? _currentDialog.DialogId : string.Empty;

        // PORTED_RVA: 0x583b274
        public bool IsShown => _currentDialog != null;

        // PORTED_RVA: 0x5843588
        // PORTED_RVA: 0x5843590
        public bool HaveDialogQueue { get; private set; }

        // PORTED_RVA: 0x583a9c0
        public PreinitializedDialogsModelView(DialogModelView dialogModelView)
        {
            _dialogModelView = dialogModelView;
        }

        // PORTED_RVA: 0x5843598
        public void AddDialog(IPreinitializedDialogController dialog)
        {
            _preinitializedDialogs.Add(dialog.DialogId, dialog);
        }

        // PORTED_RVA: 0x583b9a8
        public void ShowDialog(string nameDialog, IDictionary<string, object> param = null)
        {
            _dialogModelView.EnsureDialogDependencies(nameDialog);
            HaveDialogQueue = true;
            HideDialog();
            if (!CloseOtherDialogs(param))
            {
                HaveDialogQueue = false;
                return;
            }

            _currentDialog = _preinitializedDialogs[nameDialog];
            _currentDialog.Show(param);
            DialogShown?.Invoke(_currentDialog);
            HaveDialogQueue = false;
        }

        // PORTED_RVA: 0x58437e8
        private bool CloseOtherDialogs(IDictionary<string, object> param)
        {
            _dialogModelView.HideAllOverlayDialogs();
            if (param != null && param.ContainsKey("dont_close_current_dialog"))
            {
                return true;
            }

            return _dialogModelView.HideDialog();
        }

        // PORTED_RVA: 0x583c9fc
        public void NativeReturn()
        {
            _currentDialog?.NativeReturn();
        }

        // PORTED_RVA: 0x5843668
        public void HideDialog(string dialogId = null)
        {
            if (_currentDialog == null)
            {
                return;
            }

            if (!string.IsNullOrEmpty(dialogId) && _currentDialog.DialogId != dialogId)
            {
                return;
            }

            IPreinitializedDialogController dialog = _currentDialog;
            _currentDialog = null;
            dialog.Hide();
            DialogHidden?.Invoke(dialog);
        }

        // PORTED_RVA: 0x679dcb0
        public T GetDialog<T>(string dialogId) where T : IPreinitializedDialogController
        {
            _dialogModelView.EnsureDialogDependencies(dialogId);
            return (T)_preinitializedDialogs[dialogId];
        }

        // PORTED_RVA: 0x583b940
        public bool ContainsDialog(string dialogId)
        {
            _dialogModelView.EnsureDialogDependencies(dialogId);
            return _preinitializedDialogs.ContainsKey(dialogId);
        }

        // PORTED_RVA: 0x58438d8
        public void Clear()
        {
            _preinitializedDialogs.Clear();
        }

        // PORTED_RVA: 0x583ac64
        public bool IsAnyShow()
        {
            return _preinitializedDialogs.Any(dialogController => dialogController.Value.IsShow);
        }
    }
}
