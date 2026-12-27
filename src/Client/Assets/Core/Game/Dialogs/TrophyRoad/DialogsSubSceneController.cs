// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.DialogsSubSceneController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Scenes;
using Assets.Core.Game.UI;
using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class DialogsSubSceneController : UISubSceneController, IWindowLayerContextProvider
    {
        private GameManager _manager;
        [Space]
        [SerializeField]
        private Canvas _dialogsCanvas;
        [SerializeField]
        private CanvasScaler _dialogsCanvasScaler;
        [Space]
        [SerializeField]
        private Canvas _overlayDialogsCanvas;
        [SerializeField]
        private CanvasScaler _overlayDialogsCanvasScaler;
        [SerializeField]
        private WindowLayerContext _windowLayerContext;

        // PORTED_RVA: 0x4decd5c
        public override Canvas SceneUICanvas => _dialogsCanvas;

        // PORTED_RVA: 0x4decd64
        public WindowLayerContext WindowLayerContext => _windowLayerContext;

        // PORTED_RVA: 0x4decd6c
        public void SetWindowLayerContext(WindowLayerContext windowLayerContext)
        {
            _windowLayerContext = windowLayerContext;
        }

        // PORTED_RVA: 0x4decd74
        protected override void OnInit(GameManager manager)
        {
            _manager = manager;
            SetupCamera();
            RegisterScalers();
        }

        // PORTED_RVA: 0x4deced8
        protected override void OnDispose()
        {
            _dialogsCanvas.worldCamera = null;
            _overlayDialogsCanvas.worldCamera = null;
        }

        // PORTED_RVA: 0x4decf10
        public override void AddChild(string id, ISceneController controller)
        {
            throw new Exception("In the DialogsSubScene scene there can not be child scenes.");
        }

        // PORTED_RVA: 0x4decf5c
        public override void OnSceneLoad(GameManager manager, string sceneName)
        {
            _manager = manager;
            RegisterScalers();
        }

        // PORTED_RVA: 0x4decf78
        public override void OnSceneUnload()
        {
            _manager.ScreenResolutionScaler.Unregister(_dialogsCanvasScaler);
            _manager.ScreenResolutionScaler.Unregister(_overlayDialogsCanvasScaler);
            if (_windowLayerContext != null)
            {
                _windowLayerContext.UnregisterScalers(_manager.ScreenResolutionScaler);
            }
            DialogsController.RemoveSceneDialogsFromStaticCache(gameObject.scene);
        }

        // PORTED_RVA: 0x4dece10
        private void RegisterScalers()
        {
            _manager.ScreenResolutionScaler.Register(_dialogsCanvasScaler);
            _manager.ScreenResolutionScaler.Register(_overlayDialogsCanvasScaler);
            if (_windowLayerContext != null)
            {
                _windowLayerContext.RegisterScalers(_manager.ScreenResolutionScaler);
            }
        }

        // PORTED_RVA: 0x4decd98
        private void SetupCamera()
        {
            Camera worldCamera = _manager.ModelView.DialogsModel.Dialogs.DialogsCanvas.worldCamera;
            _dialogsCanvas.worldCamera = worldCamera;
            _overlayDialogsCanvas.worldCamera = worldCamera;
        }

        // PORTED_RVA: 0x4ded084
        public DialogsSubSceneController()
        {
        }
    }
}
