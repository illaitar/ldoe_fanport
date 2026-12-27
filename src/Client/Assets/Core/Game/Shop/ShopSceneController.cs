// DISABLED_SCOPE: Shop scene disabled offline per user scope (keeps Shop.unity scene load/unload safe)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Shop
{
    public class ShopSceneController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Scenes.ISceneController
    {
        private static readonly global::System.Collections.Generic.HashSet<string> _knownDialogIds = new global::System.Collections.Generic.HashSet<string>();
        [global::UnityEngine.HeaderAttribute("Common")]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.GameCache.ObjectsCacheItem _pool;
        [global::UnityEngine.HeaderAttribute("Main Dialog")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Canvas _dialogsCanvas;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.CanvasScaler _dialogsCanvasScaler;
        [global::UnityEngine.HeaderAttribute("Overlay")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Canvas _overlayDialogsCanvas;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.CanvasScaler _overlayDialogsCanvasScaler;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Preinitialized.IPreinitializedDialogController> _preinitializedDialogControllers = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Preinitialized.IPreinitializedDialogController>();
        private bool _poolLoad;
        private bool _dialogsInited;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Shop.SyncCumulativePackController _syncCumulativePackController;
        public event global::System.Action OnInited;

        public global::System.Collections.IEnumerator LoadPool()
        {
            _poolLoad = true;
            yield break;
        }

        public bool ContainsDialog(string dialogId) => false;

        public bool EnsureInitialized(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            return false;
        }

        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            if (!InitedController)
            {
                CallInited();
                OnInited?.Invoke();
            }
        }

        public void AddChild(string id, global::Assets.Core.Game.Scenes.ISceneController controller)
        {
        }

        public void OnSceneLoad(global::Assets.Core.Manager.GameManager manager, string sceneName)
        {
            _manager = manager;
            if (_dialogsCanvas != null)
            {
                _dialogsCanvas.gameObject.SetActive(false);
            }
            if (_overlayDialogsCanvas != null)
            {
                _overlayDialogsCanvas.gameObject.SetActive(false);
            }
        }

        public void OnSceneUnload()
        {
            Dispose();
        }

        public override void Dispose()
        {
            if (InitedController)
            {
                CallDisposed();
            }
            _dialogsInited = false;
            _poolLoad = false;
        }

        private void LoadPoolInternal()
        {
        }

        private void AddPreinitializedDialogsToViewModel()
        {
        }

        private void InitOtherControllers()
        {
        }

        private void SetupCamera()
        {
        }

        private void InitDialogs()
        {
        }

        public ShopSceneController()
        {
        }
    }
}
