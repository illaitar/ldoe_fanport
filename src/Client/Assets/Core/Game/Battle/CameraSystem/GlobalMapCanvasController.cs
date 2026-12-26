// PORTED_CLASS: Assets.Core.Game.Battle.CameraSystem.GlobalMapCanvasController
namespace Assets.Core.Game.Battle.CameraSystem
{
    public class GlobalMapCanvasController : global::Assets.Core.Game.ControllerBase
    {
        public global::UnityEngine.GameObject MapUiCanvas;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Any.Tween.AlphaAnimation _mapUiAlphaAnimation;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Camera _uiCamera;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.GraphicRaycaster _globalMapUIPointsRaycaster;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.CanvasGroup _globalMapUICanvasGroup;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Camera[] _worldOverlayCameras;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject[] _mapPointRoots;
        private global::Assets.Core.Manager.GameManager _gameManager;
        private global::UnityEngine.GameObject[] _hiddenMapPointRoots;

        private bool FrameModeWithAnimation
        {
            // PORTED_RVA: 0x4beea2c
            get
            {
                global::Assets.Core.Game.Dialogs.DialogsController dialogs = _gameManager.ModelView.DialogsModel.Dialogs;
                global::Assets.Core.Game.Dialogs.DialogController currentDialog = dialogs != null ? dialogs.CurrentDialog : null;
                return currentDialog != null && currentDialog.DialogDescription.IsWithAnimation;
            }
        }

        // PORTED_RVA: 0x4beeb00
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }
            _gameManager = manager;
            _gameManager.ModelView.CameraModelView.GlobalMapUiCamera = _uiCamera;
            _gameManager.ModelView.UiFrameModelView.OnDrawAll += OnEnableFullFrame;
            _gameManager.ModelView.UiFrameModelView.OnDrawOnlyUpperUi += OnDisableFullFrame;
            CallInited();
        }

        // PORTED_RVA: 0x4beec58
        private void OnDisableFullFrame()
        {
            if (_gameManager.ModelView.UiFrameModelView.UiCameraMode)
            {
                SetWorldOverlayCamerasEnabled(false);
                HideMapPoints();
            }
            if (!ReferenceEquals(_mapUiAlphaAnimation, null) && FrameModeWithAnimation)
            {
                _mapUiAlphaAnimation.PlayInvert();
                _globalMapUIPointsRaycaster.enabled = false;
                _globalMapUICanvasGroup.blocksRaycasts = false;
                return;
            }
            if (MapUiCanvas.activeSelf)
            {
                MapUiCanvas.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4beef48
        private void OnEnableFullFrame()
        {
            SetWorldOverlayCamerasEnabled(true);
            RestoreMapPoints();
            if (!ReferenceEquals(_mapUiAlphaAnimation, null) && FrameModeWithAnimation)
            {
                _mapUiAlphaAnimation.Play();
                _globalMapUIPointsRaycaster.enabled = true;
                _globalMapUICanvasGroup.blocksRaycasts = true;
                return;
            }
            if (!MapUiCanvas.activeSelf)
            {
                MapUiCanvas.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4beed04
        private void SetWorldOverlayCamerasEnabled(bool isEnabled)
        {
            for (int i = 0; i < _worldOverlayCameras.Length; i++)
            {
                global::UnityEngine.Camera camera = _worldOverlayCameras[i];
                if (camera != null)
                {
                    camera.enabled = isEnabled;
                }
            }
        }

        // PORTED_RVA: 0x4beedd4
        private void HideMapPoints()
        {
            if (_hiddenMapPointRoots != null || _mapPointRoots == null)
            {
                return;
            }
            _hiddenMapPointRoots = global::System.Array.FindAll(_mapPointRoots, root => root != null && root.activeSelf);
            for (int i = 0; i < _hiddenMapPointRoots.Length; i++)
            {
                _hiddenMapPointRoots[i].SetActive(false);
            }
        }

        // PORTED_RVA: 0x4beefd4
        private void RestoreMapPoints()
        {
            if (_hiddenMapPointRoots == null)
            {
                return;
            }
            for (int i = 0; i < _hiddenMapPointRoots.Length; i++)
            {
                global::UnityEngine.GameObject root = _hiddenMapPointRoots[i];
                if (root != null)
                {
                    root.SetActive(true);
                }
            }
            _hiddenMapPointRoots = null;
        }

        // PORTED_RVA: 0x4bef0c0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            _gameManager.ModelView.CameraModelView.GlobalMapUiCamera = null;
            _gameManager.ModelView.UiFrameModelView.OnDrawAll -= OnEnableFullFrame;
            _gameManager.ModelView.UiFrameModelView.OnDrawOnlyUpperUi -= OnDisableFullFrame;
            CallDisposed();
        }

        // PORTED_RVA: 0x4bef200
        public GlobalMapCanvasController()
        {
        }
    }
}
