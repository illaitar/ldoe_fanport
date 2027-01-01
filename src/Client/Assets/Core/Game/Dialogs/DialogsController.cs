// PORTED_CLASS: Assets.Core.Game.Dialogs.DialogsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Scenes;
using Assets.Core.Game.UI;
using Assets.Core.Game.UI.ScreenScale;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public class DialogsController : ControllerBase
    {
        [Space]
        public Canvas DialogsCanvas;
        public CanvasScaler DialogsCanvasScaler;
        [SerializeField]
        private WindowLayerContext _windowLayerContext;

        private static readonly Dictionary<string, DialogController> _cachedDialogs = new Dictionary<string, DialogController>();
        private readonly Dictionary<string, DialogController> _runtimeDialogs = new Dictionary<string, DialogController>();
        private GameManager _gameManager;
        private Color _color;
        private Color _skyColor;
        private bool _hideMainUi;
        private Awaiter<Unit> _showAwaiter = new Awaiter<Unit>();

        // PORTED_RVA: 0x4d25ab4
        // PORTED_RVA: 0x4d25b64
        public event Action<string> OnDialogShow;

        // PORTED_RVA: 0x4d25c14
        // PORTED_RVA: 0x4d25cc4
        public event Action<DialogController> OnDialogHide;

        // PORTED_RVA: 0x4d25d74
        // PORTED_RVA: 0x4d25e10
        public event Action OnHideDialogsImmediately;

        // PORTED_RVA: 0x4d25eac
        // PORTED_RVA: 0x4d25f48
        public event OnCurrentDialogHiddenHandler OnCurrentDialogHidden;

        // PORTED_RVA: 0x4d25fe4
        public bool IsShown => CurrentDialog != null && CurrentDialog.IsShow;

        // PORTED_RVA: 0x4d2606c
        // PORTED_RVA: 0x4d26074
        public DialogController CurrentDialog { get; private set; }

        // PORTED_RVA: 0x4d2607c
        // PORTED_RVA: 0x4d26084
        public IMainSceneController SceneController { get; private set; }

        // PORTED_RVA: 0x4d2608c
        public string CurrentDialogId => CurrentDialog != null ? CurrentDialog.DialogId : string.Empty;

        // PORTED_RVA: 0x4d26124
        private bool IsDialogShowing => _showAwaiter != null && !_showAwaiter.IsCompleted;

        // PORTED_RVA: 0x4d26178
        public static void ClearStaticCache()
        {
            _cachedDialogs.Clear();
        }

        // PORTED_RVA: 0x4d261f0
        public async IAwaiter<Unit> Init(GameManager gameManager, IMainSceneController sceneController, string preloadDialogsId)
        {
            if (InitedController)
            {
                return Unit.unit;
            }

            CallInited();
            _gameManager = gameManager;
            SceneController = sceneController;
            _gameManager.ScreenResolutionScaler.Register(DialogsCanvasScaler);
            if (_windowLayerContext != null)
            {
                _windowLayerContext.RegisterScalers(_gameManager.ScreenResolutionScaler);
            }

            if (string.IsNullOrEmpty(preloadDialogsId))
            {
                _showAwaiter.Complete(Unit.unit);
                return Unit.unit;
            }

            foreach (DialogController dialog in _cachedDialogs.Values)
            {
                if (dialog != null)
                {
                    dialog.SetDialogsController(this);
                }
            }

            if (preloadDialogsId == "start_preload_dialogs")
            {
                _showAwaiter.Complete(Unit.unit);
                return Unit.unit;
            }

            IEnumerable<string> preloadIds = _gameManager.References.PreloadDialogsViewsDescription[preloadDialogsId]
                .GetDialogsIds(SystemRequirementHelper.GetDeviceRAMType());
            // LDOE_PATCH: kick off all preloaded dialog Addressables loads in parallel instead of awaiting one-by-one
            List<(string dialogId, IAwaiter<IEither<bool, DialogController>> awaiter)> pending =
                new List<(string, IAwaiter<IEither<bool, DialogController>>)>();
            foreach (string dialogId in preloadIds)
            {
                if (_cachedDialogs.ContainsKey(dialogId) || IsDisabledOfflinePreloadDialog(dialogId))
                {
                    continue;
                }

                DialogDescription desc = _gameManager.References.GetDialogDescription(dialogId);
                pending.Add((dialogId, LoadDialog(dialogId, GetCanvasFromDescription(desc).Item1)));
            }

            for (int i = 0; i < pending.Count; i++)
            {
                string dialogId = pending[i].dialogId;
                IEither<bool, DialogController> either = await pending[i].awaiter;
                if (!either.IsLeft)
                {
                    DialogController controller = either.AsRight;
                    try
                    {
                        controller.Init(_gameManager, this, _gameManager.References.GetDialogDescription(dialogId));
                        _cachedDialogs[controller.DialogId] = controller;
                    }
                    catch (NotImplementedException ex)
                    {
                        if (controller != null)
                        {
                            UnityEngine.Object.Destroy(controller.gameObject);
                        }
                        UnityEngine.Debug.LogWarning("[DialogsController] Skipped disabled-scope preload dialog '" + dialogId + "': " + ex.Message);
                    }
                }
            }

            _showAwaiter.Complete(Unit.unit);
            return Unit.unit;
        }

        private static bool IsDisabledOfflinePreloadDialog(string dialogId)
        {
            if (string.IsNullOrEmpty(dialogId))
            {
                return true;
            }
            return dialogId == "season"
                || dialogId == "sync_social_dialog"
                || dialogId == "sync_quick_tournament"
                || dialogId == "sync_craft_dialog"
                || dialogId == "sync_squad_dialog";
        }

        // PORTED_RVA: 0x4d2630c
        public async IAwaiter<Unit> Warmup()
        {
            foreach (DialogController dialog in _cachedDialogs.Values.ToList())
            {
                if (dialog != null && dialog.InitedController)
                {
                    await dialog.Warmup();
                }
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4d263c4
        public async IAwaiter<bool> ShowDialogAsync(string dialogId, IDictionary<string, object> param = default)
        {
            if (IsDialogShowing)
            {
                return false;
            }

            _showAwaiter = new Awaiter<Unit>();
            try
            {
                string prevName = CurrentDialogId;
                param ??= new Dictionary<string, object>();

                IEither<bool, DialogController> either = await GetDialogController(dialogId);
                if (either.IsLeft)
                {
                    _showAwaiter.Complete(Unit.unit);
                    return false;
                }

                InnerHideDialog();
                InnerShowDialog(either.AsRight, param, prevName);
                _gameManager.InputController.InputModel.StateMachine.SetState(InputState.GeneralUI);
                _showAwaiter.Complete(Unit.unit);
                return true;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogException(ex);
                _showAwaiter.Complete(Unit.unit);
                throw;
            }
        }

        // PORTED_RVA: 0x4d264c4
        public DialogDescription GetDialogDescription(string dialogId)
        {
            return _gameManager.References.GetDialogDescription(dialogId);
        }

        // PORTED_RVA: 0x4d264f4
        public void SetWindowLayerContext(WindowLayerContext windowLayerContext)
        {
            _windowLayerContext = windowLayerContext;
        }

        // PORTED_RVA: 0x4d264fc
        public bool TryAcquireUiToolkitRoot(DialogDescription dialogDescription, out WindowLayerHost host, out VisualElement root)
        {
            WindowLayerContext context = GetWindowLayerContext(dialogDescription);
            if (context != null && context.TryAcquireUiToolkitRoot(dialogDescription.UiLayer, out host, out root))
            {
                return true;
            }

            host = null;
            root = null;
            return false;
        }

        // PORTED_RVA: 0x4d26830
        private async IAwaiter<IEither<bool, DialogController>> GetDialogController(string dialogId)
        {
            if (SceneController is ILazyDialogDependenciesSceneController lazyDependencies)
            {
                lazyDependencies.EnsureDialogDependencies(dialogId);
            }

            if (_cachedDialogs.TryGetValue(dialogId, out DialogController dialog) && dialog != null)
            {
                if (!dialog.InitedController)
                {
                    dialog.Init(_gameManager, this, _gameManager.References.GetDialogDescription(dialogId));
                }
            }
            else
            {
                if (dialog == null)
                {
                    _cachedDialogs.Remove(dialogId);
                }
                DialogDescription description = _gameManager.References.GetDialogDescription(dialogId);
                (Canvas canvas, bool needCache) = GetCanvasFromDescription(description);
                IEither<bool, DialogController> either = await LoadDialog(dialogId, canvas);
                if (either.IsLeft)
                {
                    return either;
                }

                dialog = either.AsRight;
                dialog.Init(_gameManager, this, description);
                _runtimeDialogs[dialog.DialogId] = dialog;
                if (needCache)
                {
                    _cachedDialogs.Add(dialogId, dialog);
                }
            }

            return new Right<bool, DialogController>(dialog);
        }

        // PORTED_RVA: 0x4d26918
        public void UncacheDialog(string dialogId)
        {
            _cachedDialogs.Remove(dialogId);
        }

        // PORTED_RVA: 0x4d26998
        private ValueTuple<Canvas, bool> GetCanvasFromDescription(DialogDescription dialogDescription)
        {
            Canvas canvas;
            if (!dialogDescription.IsForSubScene)
            {
                canvas = GetUguiCanvas(dialogDescription, DialogsCanvas);
            }
            else
            {
                IEither<Unit, ISceneController> either = SceneController.GetChildSceneController(dialogDescription.SubScene);
                if (either.IsLeft)
                {
                    string message = "GetCanvasFromDescription No SubScene '" + dialogDescription.SubScene + "' for '" + dialogDescription.Id + "' dialog";
                    CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
                    canvas = DialogsCanvas;
                }
                else
                {
                    UISubSceneController subScene = (UISubSceneController)either.AsRight;
                    if (dialogDescription.UiTechnology == WindowUiTechnology.Ugui &&
                        subScene is IWindowLayerContextProvider provider &&
                        provider.WindowLayerContext != null &&
                        provider.WindowLayerContext.TryGetUguiCanvas(dialogDescription.UiLayer, out Canvas layerCanvas))
                    {
                        canvas = layerCanvas;
                    }
                    else
                    {
                        canvas = subScene.SceneUICanvas;
                    }
                }
            }

            return new ValueTuple<Canvas, bool>(canvas, dialogDescription.DoNotUnload);
        }

        // PORTED_RVA: 0x4d26f10
        private Canvas GetUguiCanvas(DialogDescription dialogDescription, Canvas fallbackCanvas)
        {
            if (dialogDescription.UiTechnology == WindowUiTechnology.Ugui &&
                _windowLayerContext != null &&
                _windowLayerContext.TryGetUguiCanvas(dialogDescription.UiLayer, out Canvas canvas))
            {
                return canvas;
            }

            return fallbackCanvas;
        }

        // PORTED_RVA: 0x4d265e4
        private WindowLayerContext GetWindowLayerContext(DialogDescription dialogDescription)
        {
            if (!dialogDescription.IsForSubScene)
            {
                return _windowLayerContext;
            }

            IEither<Unit, ISceneController> either = _gameManager.GameSceneManager.CurrentScene.SceneController.GetChildSceneController(dialogDescription.SubScene);
            if (either.IsLeft)
            {
                return null;
            }

            return (either.AsRight as IWindowLayerContextProvider)?.WindowLayerContext;
        }

        // PORTED_RVA: 0x4d26fc4
        private void InnerShowDialog(DialogController dialog, IDictionary<string, object> param, string prevName)
        {
            CurrentDialog = dialog;
            CurrentDialog.Show(prevName, param);
            DialogDescription description = CurrentDialog.DialogDescription;
            _gameManager.ModelView.UiFrameModelView.SetFrameMode(description.IsDrawOnlyUpperUi, description.IsSetUiCameraMode);
            OnDialogShow?.Invoke(CurrentDialog.DialogId);

            DialogDescription currentDescription = CurrentDialog.DialogDescription;
            _hideMainUi = currentDescription.FullScreen;
            DialogDescription.ShowHideInfoDescription animInfo = currentDescription.ShowHideMainUiInfo;
            SetMainUiVisibility(!_hideMainUi, animInfo.IsAnimated, animInfo.ShowAnimationDuration);
        }

        // PORTED_RVA: 0x4d272f4
        private async IAwaiter<IEither<bool, DialogController>> LoadDialog(string nameDialog, Canvas canvasToLoad)
        {
            string pathBundle = _gameManager.References.Dialogs[nameDialog].PathBundle;
            GameObject prefab = await _gameManager.LoadManager.GetLoader(LoaderType.Dialogs).GetAsync<GameObject>(pathBundle).ContinueInMainThread();
            if (!InitedController || !canvasToLoad || !canvasToLoad.transform || !prefab)
            {
                string message = string.Format(
                    "LoadDialog({0}) pathBundle({1}) fail because: InitedController={2} dialogsCanvasIsNull={3} prefabIsNull={4}",
                    nameDialog,
                    pathBundle,
                    InitedController,
                    DialogsCanvas == null,
                    prefab == null);
                CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
                return new Left<bool, DialogController>(false);
            }

            GameObject[] instances = await UnityEngine.Object.InstantiateAsync<GameObject>(
                prefab,
                new InstantiateParameters { parent = canvasToLoad.transform, worldSpace = false });
            GameObject instance = instances[0];
            instance.name = prefab.name;
            DialogController controller = instance.GetComponent<DialogController>();
            if (_gameManager.References.GetDialogDescription(nameDialog).UiTechnology == WindowUiTechnology.UiToolkit && !(controller is IUiToolkitWindow))
            {
                UnityEngine.Object.Destroy(instance);
                return new Left<bool, DialogController>(false);
            }

            return new Right<bool, DialogController>(controller);
        }

        // PORTED_RVA: 0x4d270b4
        public void SetMainUiVisibility(bool visibility, bool isAnimated = false, float duration = 0f)
        {
            if (SceneController == null)
            {
                return;
            }

            if (isAnimated)
            {
                SceneController.UiController.EnableUiAnimate(visibility, duration);
            }
            else
            {
                SceneController.UiController.EnableUi(visibility);
            }
        }

        // PORTED_RVA: 0x4d273f4
        public void AddExternalDialogs(List<DialogController> dialogs)
        {
            foreach (DialogController dialog in dialogs)
            {
                _cachedDialogs.Add(dialog.DialogId, dialog);
            }
        }

        // PORTED_RVA: 0x4d275a0
        public void HideDialogImmediate()
        {
            OnCurrentDialogHidden = null;
            OnDialogHide = null;
            HideDialog();
            OnHideDialogsImmediately?.Invoke();
        }

        // PORTED_RVA: 0x4d254f8
        public bool HideDialog()
        {
            if (IsDialogShowing)
            {
                return false;
            }

            InnerHideDialog();
            return true;
        }

        // PORTED_RVA: 0x4d275f0
        private void InnerHideDialog()
        {
            if (CurrentDialog == null)
            {
                return;
            }

            if (_hideMainUi)
            {
                DialogDescription.ShowHideInfoDescription animInfo = CurrentDialog.DialogDescription.ShowHideMainUiInfo;
                SetMainUiVisibility(true, animInfo.IsAnimated, animInfo.HideAnimationDuration);
            }

            CurrentDialog.Hide();
            OnDialogHide?.Invoke(CurrentDialog);
            string dialogId = CurrentDialog.DialogId;
            ClearCurrentDialog();
            OnCurrentDialogHidden?.Invoke(dialogId);
            OnCurrentDialogHidden = null;
        }

        // PORTED_RVA: 0x4d2770c
        private void ClearCurrentDialog()
        {
            if (CurrentDialog == null)
            {
                return;
            }

            _gameManager.ModelView.UiFrameModelView.ResetFrameMode();
            if (!_cachedDialogs.ContainsKey(CurrentDialog.DialogId))
            {
                _runtimeDialogs.Remove(CurrentDialog.DialogId);
                DestroyController(CurrentDialog);
            }

            CurrentDialog = null;
        }

        // PORTED_RVA: 0x4d27890
        private static void DestroyController(DialogController dialogController)
        {
            GameObject go = dialogController.gameObject;
            dialogController.Dispose();
            UnityEngine.Object.Destroy(go);
        }

        // PORTED_RVA: 0x4d27910
        public void AddOnHiddenCurrent(OnCurrentDialogHiddenHandler action)
        {
            OnCurrentDialogHidden += action;
        }

        // PORTED_RVA: 0x4d27914
        public void RemoveOnHiddenCurrent(OnCurrentDialogHiddenHandler action)
        {
            OnCurrentDialogHidden -= action;
        }

        // PORTED_RVA: 0x4d14298
        public void CloseSideChat()
        {
            SceneController?.CloseSideChat();
        }

        // PORTED_RVA: 0x4d27918
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _gameManager.ScreenResolutionScaler.Unregister(DialogsCanvasScaler);
            if (_windowLayerContext != null)
            {
                _windowLayerContext.UnregisterScalers(_gameManager.ScreenResolutionScaler);
            }

            OnDialogHide = null;
            OnCurrentDialogHidden = null;

            List<DialogController> permanentDialogs = new List<DialogController>();
            foreach (DialogController dialog in _cachedDialogs.Values)
            {
                if (IsPermanentDialog(dialog))
                {
                    permanentDialogs.Add(dialog);
                    dialog.Hide();
                }
                else
                {
                    dialog.Dispose();
                }
            }

            _cachedDialogs.Clear();
            foreach (DialogController dialog in permanentDialogs)
            {
                _cachedDialogs[dialog.DialogId] = dialog;
            }

            foreach (DialogController dialog in _runtimeDialogs.Values)
            {
                if (!IsPermanentDialog(dialog))
                {
                    dialog.Dispose();
                }
            }

            _runtimeDialogs.Clear();
            CurrentDialog = null;
        }

        // PORTED_RVA: 0x4d27f78
        public bool IsAnyShow()
        {
            return IsShown || _cachedDialogs.Values.Any(dialogController => dialogController.IsShow);
        }

        // PORTED_RVA: 0x4d280f0
        public static void RemoveFromStaticCache(DialogController dialog)
        {
            _cachedDialogs.Remove(dialog.DialogId);
            dialog.Dispose();
        }

        public void RebindCachedDialogs()
        {
            List<string> stale = null;
            foreach (KeyValuePair<string, DialogController> kv in _cachedDialogs)
            {
                if (kv.Value == null)
                {
                    stale ??= new List<string>();
                    stale.Add(kv.Key);
                }
                else
                {
                    kv.Value.SetDialogsController(this);
                }
            }
            if (stale != null)
            {
                for (int i = 0; i < stale.Count; i++)
                {
                    _cachedDialogs.Remove(stale[i]);
                }
            }
        }

        public void DisposeAdditive(Scene ownerScene)
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _gameManager.ScreenResolutionScaler.Unregister(DialogsCanvasScaler);
            if (_windowLayerContext != null)
            {
                _windowLayerContext.UnregisterScalers(_gameManager.ScreenResolutionScaler);
            }

            OnDialogHide = null;
            OnCurrentDialogHidden = null;

            RemoveSceneDialogsFromStaticCache(ownerScene);

            foreach (DialogController dialog in _runtimeDialogs.Values.ToList())
            {
                if (dialog != null && dialog.gameObject.scene == ownerScene)
                {
                    dialog.Dispose();
                }
            }

            _runtimeDialogs.Clear();
            CurrentDialog = null;
        }

        // PORTED_RVA: 0x4d28198
        public static void RemoveSceneDialogsFromStaticCache(Scene scene)
        {
            foreach (DialogController dialog in _cachedDialogs.Values.ToList())
            {
                if (dialog != null && dialog.gameObject.scene == scene)
                {
                    RemoveFromStaticCache(dialog);
                }
            }
        }

        // PORTED_RVA: 0x4d27f44
        private static bool IsPermanentDialog(DialogController dialogController)
        {
            return dialogController.InitedController &&
                   dialogController.DialogDescription != null &&
                   dialogController.DialogDescription.DoNotUnload;
        }

        // PORTED_RVA: 0x4d283e0
        private static void ResetStatics()
        {
            _cachedDialogs.Clear();
        }

        // PORTED_RVA: 0x4d28458
        public DialogsController()
        {
        }
    }
}
