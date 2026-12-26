using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Start;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Models.Dialogs;
using Framework.Legacy.Core.Awaiter;
using LdoeClient.Models;
using Models.Unit;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Manager
{
    public class LoadingScreensManager : MonoManagerBase
    {
        [SerializeField]
        private DefaultScreenController _defaultScreen;
        [SerializeField]
        private SingleSyncSwitchScreenController _singleSyncSwitchScreen;
        [SerializeField]
        private LocationScreenController _locationScreen;
        [SerializeField]
        private Material _imageMaterial;
        [SerializeField]
        private WindowLayerContext _windowLayerContext;
        private ScreenLoaderBase _currentScreenLoader;
        private ScreenLoaderBase _nextScreenLoader;
        private IAwaiter<Unit> _currentScreenShowingAwaiter;

        public GameManager Manager { get; private set; }
        public DefaultScreenController DefaultScreen => _defaultScreen;
        public Material ImageMaterial => _imageMaterial;

        public override async IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            Manager = manager;
            _windowLayerContext.TryAcquireUiToolkitRoot(WindowUiLayer.Loading, out _, out _);
            _defaultScreen.Init(Manager);
            _locationScreen.Init(Manager);
            _singleSyncSwitchScreen.Init(Manager);
            _currentScreenLoader = _defaultScreen;
            _nextScreenLoader = _defaultScreen;
            return Unit.unit;
        }

        public void MountScreens()
        {
            if (!_windowLayerContext.TryAcquireUiToolkitRoot(WindowUiLayer.Loading, out _, out VisualElement root))
            {
                return;
            }

            root.pickingMode = PickingMode.Ignore;
            _defaultScreen.Mount(root);
            _locationScreen.Mount(root);
            _singleSyncSwitchScreen.Mount(root);
            _locationScreen.HideImmediately();
            _singleSyncSwitchScreen.HideImmediately();
        }

        public void SetOverlayMode(bool overlay)
        {
            _defaultScreen.SetOverlayMode(overlay);
        }

        public void SetDefaultScreen()
        {
            _nextScreenLoader = _defaultScreen;
        }

        public void SetLocationScreen(bool isLocation)
        {
            _locationScreen.SetLoadType(isLocation);
            _nextScreenLoader = _locationScreen;
        }

        public void SetSyncLocationScreen(SyncPlayerScreenValue playerScreenValue, string locationId)
        {
            _locationScreen.SetSyncLoadType(playerScreenValue, locationId);
            _nextScreenLoader = _locationScreen;
        }

        public void SetSingleSyncSwitchScreen()
        {
            _nextScreenLoader = _singleSyncSwitchScreen;
        }

        public IAwaiter<Unit> ShowLoaderPreview()
        {
            if (_currentScreenShowingAwaiter != null && !_currentScreenShowingAwaiter.IsCompleted)
            {
                return _currentScreenShowingAwaiter;
            }

            StopAllCoroutines();
            Manager.ModelView.UiFrameModelView.ResetFrameMode();
            _currentScreenLoader = _nextScreenLoader;
            _currentScreenShowingAwaiter = _currentScreenLoader.Show();
            return _currentScreenShowingAwaiter;
        }

        public void SetProgress(float progress)
        {
            _currentScreenLoader.SetProgress(progress);
        }

        public void Hide()
        {
            StopAllCoroutines();
            _currentScreenLoader.Hide();
            _currentScreenLoader = _defaultScreen;
            if (Manager != null)
            {
                Manager.ReportLoadingScreenHidden();
            }
        }

        public override void Dispose()
        {
        }
    }
}
