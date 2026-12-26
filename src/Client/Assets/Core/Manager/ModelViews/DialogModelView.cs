// PORTED_CLASS: Assets.Core.Manager.ModelViews.DialogModelView
using System;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Base;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.Preinitialized;
using Assets.Core.Game.Scenes;
using Assets.Core.Game.Shop;
using Assets.Core.Models.Dialogs;
using Client.Manager.ModelViews;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager.ModelViews
{
    public class DialogModelView
    {
        public bool IsChatShowed;
        private readonly WindowStackCoordinator _windowStack = new WindowStackCoordinator();
        private DialogsController _currentDialogs;
        private OverlayDialogsController _overlayDialogs;
        private DialogsModel _uiToolkitDialogs;
        private bool _blockDpadByWindowStack;
        private SimpleCancellationToken _waitAllDialogsClosedCancellationToken = new SimpleCancellationToken();
        private IAwaiter<bool> _completedByTrueAwaiter = CompletedAwaiter.Of(true);
        private IAwaiter<bool> _completedByFalseAwaiter = CompletedAwaiter.Of(false);

        // PORTED_RVA: 0x5839c64
        public event Action Changed;

        // PORTED_RVA: 0x5839d9c
        public event Action<string> OverlayDialogOpened;

        // PORTED_RVA: 0x5839efc
        public event Action<string> OverlayDialogClosed;

        // PORTED_RVA: 0x5839584
        public event Action<string> OverlayDialogHidden;

        // PORTED_RVA: 0x583a05c
        public event Action<string> DialogHide;

        // PORTED_RVA: 0x583a1bc
        public event Action<string> DialogShow;

        // PORTED_RVA: 0x583a31c
        public event Action HideDialogsImmediately;

        // PORTED_RVA: 0x583a454
        public DialogsController Dialogs => _currentDialogs;

        // PORTED_RVA: 0x583a45c
        public PreinitializedDialogsModelView PreinitializedDialogsModelView { get; }

        // PORTED_RVA: 0x583a464
        public OverlayDialogsController OverlayDialogs => _overlayDialogs;

        // PORTED_RVA: 0x583a46c
        public string CurrentDialogId => _currentDialogs ? _currentDialogs.CurrentDialogId : string.Empty;

        // PORTED_RVA: 0x583a500
        public string CurrentOverlayDialogId => _overlayDialogs ? _overlayDialogs.CurrentDialogId : string.Empty;

        // PORTED_RVA: 0x583a58c
        public int OpenedOverlayDialogsCount => _windowStack.Count + (_uiToolkitDialogs?.CurrentDialogs.Count ?? 0);

        // PORTED_RVA: 0x583a608
        public int OpenedOverlayDecorativeDialogsCount => _windowStack.OpenedDialogs.Count(dialog => dialog.IsDecorativeNotification);

        // PORTED_RVA: 0x583a710
        public bool BlockDpad => _blockDpadByWindowStack || IsAnyUiToolkitDialogOpen;

        // PORTED_RVA: 0x583a784
        public bool IsAnyDialogOpened => CheckAnyDialogOpened();

        // PORTED_RVA: 0x583a724
        private bool IsAnyUiToolkitDialogOpen => _uiToolkitDialogs != null && _uiToolkitDialogs.HasCurrent.Value;

        // PORTED_RVA: 0x583a820
        public DialogModelView()
        {
            PreinitializedDialogsModelView = new PreinitializedDialogsModelView(this);
            PreinitializedDialogsModelView.DialogHidden += OnPreinitializedDialogsModelViewDialogHidden;
        }

        // PORTED_RVA: 0x583ab0c
        private void OnPreinitializedDialogsModelViewDialogHidden(IPreinitializedDialogController _)
        {
            if (PreinitializedDialogsModelView.IsAnyShow())
            {
                return;
            }

            if (_currentDialogs.IsAnyShow())
            {
                return;
            }

            _currentDialogs.SceneController?.UiController.EnableUi(true);
        }

        // PORTED_RVA: 0x583ad60
        public async void ShowShopPackDialogDeferred(string packId, SimpleCancellationToken cancellationToken = null)
        {
            if (await WaitUntilAllDialogsClosed(cancellationToken))
            {
                PreinitializedDialogsModelView.GetDialog<ShopDialogController>("shop")?.OpenShopPackDialog(packId);
            }
        }

        // PORTED_RVA: 0x583ae38
        public ValueTuple<bool, IShowDialogIntention> ShowOverlayDialog(DialogParams? dialogParams)
        {
            if (_overlayDialogs != null && dialogParams.HasValue)
            {
                var intention = _overlayDialogs.ShowDialog(dialogParams.Value.IdDialog, dialogParams.Value.Param);
                return new ValueTuple<bool, IShowDialogIntention>(true, intention);
            }

            return new ValueTuple<bool, IShowDialogIntention>(false, null);
        }

        // PORTED_RVA: 0x583af60
        public async void ShowOverlayDialogDeferred(DialogParams? dialogParams, SimpleCancellationToken cancellationToken = null)
        {
            if (dialogParams.HasValue && IsDialogOpen(dialogParams.Value.IdDialog))
            {
                return;
            }

            if (await WaitUntilAllDialogsClosed(cancellationToken))
            {
                ShowOverlayDialog(dialogParams);
            }
        }

        // PORTED_RVA: 0x583b048
        public IAwaiter<bool> ShowDialogAsync(DialogParams? dialogParams, bool ignorePreinitializedDialogs = false)
        {
            if (!dialogParams.HasValue)
            {
                return _completedByFalseAwaiter;
            }

            if (_overlayDialogs != null && _overlayDialogs.IsUiToolkitDialog(dialogParams.Value.IdDialog))
            {
                ShowOverlayDialog(dialogParams);
                return _completedByTrueAwaiter;
            }

            if (!dialogParams.HasValue || _currentDialogs == null)
            {
                return _completedByFalseAwaiter;
            }

            if (!ignorePreinitializedDialogs && PreinitializedDialogsModelView.IsShown)
            {
                return _completedByFalseAwaiter;
            }

            var description = _currentDialogs.GetDialogDescription(dialogParams.Value.IdDialog);
            if (description.CloseOverlayDialogs)
            {
                HideAllOverlayDialogs();
            }

            CloseSideChat();
            if (PreinitializedDialogsModelView.ContainsDialog(dialogParams.Value.IdDialog))
            {
                PreinitializedDialogsModelView.ShowDialog(dialogParams.Value.IdDialog, dialogParams.Value.Param);
                return _completedByTrueAwaiter;
            }

            return _currentDialogs.ShowDialogAsync(dialogParams.Value.IdDialog, dialogParams.Value.Param);
        }

        // PORTED_RVA: 0x583baf4
        public async void ShowDialogDeferred(DialogParams? dialogParams, SimpleCancellationToken cancellationToken = null)
        {
            if (dialogParams.HasValue && IsDialogOpen(dialogParams.Value.IdDialog))
            {
                return;
            }

            if (await WaitUntilAllDialogsClosed(cancellationToken))
            {
                await ShowDialogAsync(dialogParams);
            }
        }

        // PORTED_RVA: 0x583bbdc
        public async IAwaiter<bool> WaitUntilAllDialogsClosed(SimpleCancellationToken cancellationToken = null)
        {
            _waitAllDialogsClosedCancellationToken = new SimpleCancellationToken();
            while (CheckAnyDialogOpened())
            {
                if (_waitAllDialogsClosedCancellationToken.IsCancelled || (cancellationToken != null && cancellationToken.IsCancelled))
                {
                    return false;
                }

                await Task.Yield();
            }

            return !_waitAllDialogsClosedCancellationToken.IsCancelled && (cancellationToken == null || !cancellationToken.IsCancelled);
        }

        // PORTED_RVA: 0x583a788
        private bool CheckAnyDialogOpened()
        {
            return _windowStack.Count != 0
                || (PreinitializedDialogsModelView != null && PreinitializedDialogsModelView.IsShown)
                || (_currentDialogs != null && _currentDialogs.IsShown)
                || IsAnyUiToolkitDialogOpen;
        }

        // PORTED_RVA: 0x583b284
        public void HideAllOverlayDialogs(bool includeIgnoreAutoClose = false)
        {
            using (_windowStack.OpenedDialogs.ToListFromPool(out var openedDialogs))
            {
                foreach (var modalWindow in openedDialogs)
                {
                    if (modalWindow.IsShow && (includeIgnoreAutoClose || !modalWindow.IgnoreAutoClose))
                    {
                        modalWindow.Hide();
                    }
                }

                if (_uiToolkitDialogs != null)
                {
                    using (_uiToolkitDialogs.CurrentDialogs.ToListFromPool(out var uiToolkitDialogs))
                    {
                        foreach (var dialog in uiToolkitDialogs)
                        {
                            if (includeIgnoreAutoClose || !dialog.DialogDescription.IgnoreAutoClose)
                            {
                                dialog.Hide();
                            }
                        }
                    }
                }

                CloseSideChat();
            }
        }

        // PORTED_RVA: 0x583bcc4
        public void HideDialogsClosedOnSceneRestart()
        {
            if (_uiToolkitDialogs == null)
            {
                return;
            }

            using (_uiToolkitDialogs.CurrentDialogs.ToListFromPool(out var uiToolkitDialogs))
            {
                foreach (var dialog in uiToolkitDialogs)
                {
                    if (dialog.DialogDescription.AutoClose == WindowAutoClose.OnSceneRestart)
                    {
                        dialog.Hide();
                    }
                }
            }
        }

        // PORTED_RVA: 0x583bfac
        public void HideDialogImmediate()
        {
            if (_currentDialogs != null)
            {
                _currentDialogs.HideDialogImmediate();
            }
        }

        // PORTED_RVA: 0x583c030
        public bool HideDialog()
        {
            return _currentDialogs == null || _currentDialogs.HideDialog();
        }

        // PORTED_RVA: 0x583c0b8
        public void HideOverlayDialog(string dialogId)
        {
            if (_overlayDialogs != null)
            {
                _overlayDialogs.Hide(dialogId);
            }
        }

        // PORTED_RVA: 0x583c150
        public void SetMainUiVisibility(bool visibility)
        {
            _currentDialogs.SetMainUiVisibility(visibility);
        }

        // PORTED_RVA: 0x583c174
        public void EnsureDialogDependencies(string dialogId)
        {
            if (_currentDialogs?.SceneController is ILazyDialogDependenciesSceneController controller)
            {
                controller.EnsureDialogDependencies(dialogId);
            }
        }

        // PORTED_RVA: 0x583b8bc
        private void CloseSideChat()
        {
            if (_currentDialogs != null)
            {
                _currentDialogs.SceneController?.CloseSideChat();
            }
        }

        // PORTED_RVA: 0x583c240
        public void AddActionOnHiddenCurrentDialog(OnCurrentDialogHiddenHandler action)
        {
            if (_currentDialogs != null)
            {
                _currentDialogs.OnCurrentDialogHidden += action;
            }
        }

        // PORTED_RVA: 0x583c2d8
        public void RemoveActionOnHiddenCurrentDialog(OnCurrentDialogHiddenHandler action)
        {
            if (_currentDialogs != null)
            {
                _currentDialogs.OnCurrentDialogHidden -= action;
            }
        }

        // PORTED_RVA: 0x583c370
        public void SetDialogs(DialogsController dialogsController)
        {
            ClearDialogs();
            _currentDialogs = dialogsController;
            if (_currentDialogs == null)
            {
                return;
            }

            _currentDialogs.OnDialogHide += OnDialogHide;
            _currentDialogs.OnDialogShow += OnDialogShow;
            _currentDialogs.OnHideDialogsImmediately += OnHideDialogsImmediately;
        }

        // PORTED_RVA: 0x583c524
        public void ClearDialogs()
        {
            if (_currentDialogs != null)
            {
                _currentDialogs.OnDialogHide -= OnDialogHide;
                _currentDialogs.OnDialogShow -= OnDialogShow;
                _currentDialogs.OnHideDialogsImmediately -= OnHideDialogsImmediately;
            }

            _currentDialogs = null;
            _waitAllDialogsClosedCancellationToken.Cancel();
        }

        // PORTED_RVA: 0x583c6cc
        public void SetOverlayDialogs(OverlayDialogsController overlayDialogs)
        {
            _overlayDialogs = overlayDialogs;
        }

        // PORTED_RVA: 0x583c6d4
        public void SetUiToolkitDialogs(DialogsModel uiToolkitDialogs)
        {
            _uiToolkitDialogs = uiToolkitDialogs;
        }

        // PORTED_RVA: 0x583c6dc
        public void ClearUiToolkitDialogs()
        {
            _uiToolkitDialogs = null;
        }

        // PORTED_RVA: 0x583c6e8
        public void ClearOverlayDialogs()
        {
            _overlayDialogs = null;
            _windowStack.Clear();
            _blockDpadByWindowStack = false;
            _waitAllDialogsClosedCancellationToken.Cancel();
        }

        // PORTED_RVA: 0x583c738
        private void UpdateDpadBlockingStatus()
        {
            _blockDpadByWindowStack = _windowStack.BlocksDpad;
        }

        // PORTED_RVA: 0x583c764
        public bool ContainsOverlayDialog(IModalWindow modalDialogController)
        {
            return _windowStack.Contains(modalDialogController);
        }

        // PORTED_RVA: 0x583c77c
        public bool IsTopOverlayDialog(IModalWindow modalDialogController)
        {
            return _windowStack.IsTop(modalDialogController);
        }

        // PORTED_RVA: 0x583c794
        public bool NativeReturn()
        {
            if (_windowStack.TryHandleNativeReturn())
            {
                return true;
            }

            if (TryHandleUiToolkitNativeReturn())
            {
                return true;
            }

            if (_currentDialogs != null && _currentDialogs.IsShown)
            {
                _currentDialogs.CurrentDialog.NativeReturn();
                return true;
            }

            if (PreinitializedDialogsModelView.IsShown)
            {
                PreinitializedDialogsModelView.NativeReturn();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x583c818
        private bool TryHandleUiToolkitNativeReturn()
        {
            var currentDialog = _uiToolkitDialogs?.CurrentDialog;
            if (currentDialog == null || !currentDialog.IsShow.Value)
            {
                return false;
            }

            if (string.IsNullOrEmpty(currentDialog.DialogDescription.CloseButtonName))
            {
                currentDialog.CallEscape();
            }
            else
            {
                currentDialog.Hide();
            }

            return true;
        }

        // PORTED_RVA: 0x583caa8
        public bool IsDialogOpen(string dialogId)
        {
            if (CurrentDialogId == dialogId)
            {
                return true;
            }

            if (_overlayDialogs != null && _overlayDialogs.IsShow(dialogId))
            {
                return true;
            }

            if (_uiToolkitDialogs != null && _uiToolkitDialogs.IsDialogShown(dialogId))
            {
                return true;
            }

            return PreinitializedDialogsModelView.CurrentDialogId == dialogId;
        }

        // PORTED_RVA: 0x583cc40
        public void AddOverlayDialog(IModalWindow modalDialogController)
        {
            if (_windowStack.Add(modalDialogController))
            {
                UpdateDpadBlockingStatus();
                OverlayDialogOpened?.Invoke(modalDialogController.Id);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x583cd64
        public void RemoveOverlayDialog(IModalWindow modalDialogController)
        {
            if (_windowStack.Remove(modalDialogController))
            {
                UpdateDpadBlockingStatus();
                OverlayDialogClosed?.Invoke(modalDialogController.Id);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x583ce6c
        public void NotifyOverlayDialogHidden(string dialogId)
        {
            OverlayDialogHidden?.Invoke(dialogId);
        }

        // PORTED_RVA: 0x583ce88
        private void OnHideDialogsImmediately()
        {
            HideDialogsImmediately?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x583cecc
        private void OnDialogShow(string dialogId)
        {
            DialogShow?.Invoke(dialogId);
            CallChanged();
        }

        // PORTED_RVA: 0x583cf10
        private void OnDialogHide(DialogController dialog)
        {
            DialogHide?.Invoke(dialog.DialogId);
            CallChanged();
        }

        // PORTED_RVA: 0x583cd48
        private void CallChanged()
        {
            Changed?.Invoke();
        }
    }
}
