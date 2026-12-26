// PORTED_CLASS: Assets.Core.Game.Dialogs.WindowLayerHost
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.ScreenScale;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class WindowLayerHost : MonoBehaviour
    {
        [SerializeField]
        private Canvas _uguiCanvas;
        [SerializeField]
        private UIDocument _uiToolkitDocument;

        // PORTED_RVA: 0x4d53248
        public Canvas UguiCanvas => _uguiCanvas;

        // PORTED_RVA: 0x4d53250
        public UIDocument UiToolkitDocument => _uiToolkitDocument;

        // PORTED_RVA: 0x4d53258
        public void SetRoots(Canvas uguiCanvas, UIDocument uiToolkitDocument)
        {
            _uguiCanvas = uguiCanvas;
            _uiToolkitDocument = uiToolkitDocument;
        }

        // PORTED_RVA: 0x4d52b60
        public bool TryGetUguiCanvas(out Canvas canvas)
        {
            canvas = _uguiCanvas;
            return canvas != null;
        }

        // PORTED_RVA: 0x4d52ef8
        public void RegisterScaler(UIScreenResolutionScaler screenScaler)
        {
            if (_uguiCanvas != null)
            {
                screenScaler.Register(_uguiCanvas.GetComponent<CanvasScaler>());
            }
        }

        // PORTED_RVA: 0x4d53018
        public void UnregisterScaler(UIScreenResolutionScaler screenScaler)
        {
            if (_uguiCanvas != null)
            {
                screenScaler.Unregister(_uguiCanvas.GetComponent<CanvasScaler>());
            }
        }

        // PORTED_RVA: 0x4d52cf0
        public bool TryAcquireUiToolkitRoot(out VisualElement root)
        {
            root = null;
            if (_uiToolkitDocument == null || _uiToolkitDocument.panelSettings == null)
            {
                return false;
            }

            GameManager instance = GameManager.Instance;
            if (instance != null)
            {
                instance.ScreenResolutionScaler.Register(_uiToolkitDocument.panelSettings);
            }

            if (!_uiToolkitDocument.enabled)
            {
                _uiToolkitDocument.enabled = true;
            }

            root = _uiToolkitDocument.rootVisualElement;
            return root != null;
        }

        // PORTED_RVA: 0x4d530d8
        public void ConfigureRenderOrder(WindowUiLayer layer)
        {
            if (_uguiCanvas != null)
            {
                _uguiCanvas.overrideSorting = true;
                _uguiCanvas.sortingOrder = WindowLayerRenderOrder.Get(WindowUiTechnology.Ugui, layer);
            }

            if (_uiToolkitDocument != null && _uiToolkitDocument.panelSettings != null)
            {
                _uiToolkitDocument.panelSettings.sortingOrder = WindowLayerRenderOrder.Get(WindowUiTechnology.UiToolkit, layer);
            }
        }

        // PORTED_RVA: 0x4d532e0
        public WindowLayerHost()
        {
        }
    }
}
