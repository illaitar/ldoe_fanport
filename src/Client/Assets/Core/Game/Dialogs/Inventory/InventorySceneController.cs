// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventorySceneController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventorySceneController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Scenes.ISceneController
    {
        private const string StatsDialogId = "stats";
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Canvas _dialogsCanvas;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.CanvasScaler _dialogsCanvasScaler;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController _inventoryUiController;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.DialogController> _dialogs;
        private global::Assets.Core.Manager.GameManager _manager;
        // PORTED_RVA: 0x5062710
        public event global::System.Action OnInited;

        // PORTED_RVA: 0x5062848
        public bool ContainsDialog(string dialogId)
        {
            foreach (var dialog in _dialogs)
            {
                if (dialog.DialogId == dialogId)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x50629a8
        public void EnsureStatsDialogInitialized()
        {
            var dialog = GetDialog(StatsDialogId);
            if (dialog == null || dialog.InitedController)
            {
                return;
            }
            dialog.Init(_manager, _manager.ModelView.DialogsModel.Dialogs, _manager.References.GetDialogDescription(dialog.DialogId));
        }

        // PORTED_RVA: 0x5062c28
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            SetupCamera();
            _manager.ScreenResolutionScaler.Register(_dialogsCanvasScaler);
            InitInventoryUiController();
            _manager.ModelView.DialogsModel.Dialogs.AddExternalDialogs(_dialogs);
            OnInited?.Invoke();
        }

        // PORTED_RVA: 0x5062cec
        private void SetupCamera()
        {
            _dialogsCanvas.worldCamera = _manager.ModelView.DialogsModel.Dialogs.DialogsCanvas.worldCamera;
        }

        // PORTED_RVA: 0x5062d7c
        private void InitDialogs()
        {
            foreach (var dialog in _dialogs)
            {
                if (dialog.DialogId == StatsDialogId)
                {
                    continue;
                }
                dialog.Init(_manager, _manager.ModelView.DialogsModel.Dialogs, _manager.References.GetDialogDescription(dialog.DialogId));
            }
        }

        // PORTED_RVA: 0x5062ac0
        private global::Assets.Core.Game.Dialogs.DialogController GetDialog(string dialogId)
        {
            foreach (var dialog in _dialogs)
            {
                if (dialog.DialogId == dialogId)
                {
                    return dialog;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5062f98
        private void DisposeDialogs()
        {
            foreach (var dialog in _dialogs)
            {
                if (!dialog.InitedController)
                {
                    continue;
                }
                if (dialog.IsShow)
                {
                    dialog.Hide();
                }
                dialog.Dispose();
            }
        }

        // PORTED_RVA: 0x5062d44
        private void InitInventoryUiController()
        {
            _inventoryUiController.Init(_manager, _manager.GameSceneManager.CurrentScene.SceneController);
        }

        // PORTED_RVA: 0x50630e8
        private void DisposeInventoryUiController()
        {
            _inventoryUiController.Dispose();
        }

        // PORTED_RVA: 0x5063104
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            DisposeDialogs();
            DisposeInventoryUiController();
            _dialogsCanvas.worldCamera = null;
        }

        // PORTED_RVA: 0x506315c
        public void AddChild(string id, global::Assets.Core.Game.Scenes.ISceneController controller)
        {
            throw new global::System.Exception("In the Inventory scene there can not be child scenes.");
        }

        // PORTED_RVA: 0x50631a8
        void global::Assets.Core.Game.Scenes.ISceneController.OnSceneLoad(global::Assets.Core.Manager.GameManager manager, string sceneName)
        {
            _manager = manager;
            _manager.ScreenResolutionScaler.Register(_dialogsCanvasScaler);
        }

        // PORTED_RVA: 0x50631ec
        void global::Assets.Core.Game.Scenes.ISceneController.OnSceneUnload()
        {
            _manager.ScreenResolutionScaler.Unregister(_dialogsCanvasScaler);
            _manager = null;
        }

        // PORTED_RVA: 0x5063234
        public InventorySceneController()
        {
        }
    }
}
