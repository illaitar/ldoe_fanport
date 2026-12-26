// PORTED_CLASS: Assets.Core.Game.Dialogs.WindowLayerContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.ScreenScale;
using Assets.Core.Models.Dialogs;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class WindowLayerContext : MonoBehaviour
    {
        [SerializeField]
        private Canvas _referenceCanvas;
        [SerializeField]
        private WindowLayerHost _fullScreen;
        [SerializeField]
        private WindowLayerHost _modal;
        [SerializeField]
        private WindowLayerHost _tooltip;
        [SerializeField]
        private WindowLayerHost _loading;

        // PORTED_RVA: 0x4d5295c
        public Canvas ReferenceCanvas => _referenceCanvas;

        // PORTED_RVA: 0x4d52964
        public void SetReferenceCanvas(Canvas referenceCanvas)
        {
            _referenceCanvas = referenceCanvas;
        }

        // PORTED_RVA: 0x4d5296c
        public void SetHost(WindowUiLayer layer, WindowLayerHost host)
        {
            switch (layer)
            {
                case WindowUiLayer.FullScreen:
                    _fullScreen = host;
                    break;
                case WindowUiLayer.Modal:
                    _modal = host;
                    break;
                case WindowUiLayer.Tooltip:
                    _tooltip = host;
                    break;
                case WindowUiLayer.Loading:
                    _loading = host;
                    break;
            }

            ConfigureRenderOrders();
        }

        // PORTED_RVA: 0x4d52a20
        public WindowLayerHost GetHost(WindowUiLayer layer)
        {
            return layer switch
            {
                WindowUiLayer.FullScreen => _fullScreen,
                WindowUiLayer.Modal => _modal,
                WindowUiLayer.Tooltip => _tooltip,
                WindowUiLayer.Loading => _loading,
                _ => null,
            };
        }

        // PORTED_RVA: 0x4d52a70
        public bool TryGetUguiCanvas(WindowUiLayer layer, out Canvas canvas)
        {
            WindowLayerHost host = GetHost(layer);
            if (host == null)
            {
                canvas = null;
                return false;
            }

            return host.TryGetUguiCanvas(out canvas);
        }

        // PORTED_RVA: 0x4d52bdc
        public bool TryAcquireUiToolkitRoot(WindowUiLayer layer, out WindowLayerHost host, out VisualElement root)
        {
            host = GetHost(layer);
            if (host != null && host.TryAcquireUiToolkitRoot(out root))
            {
                return true;
            }

            host = null;
            root = null;
            return false;
        }

        // PORTED_RVA: 0x4d52e94
        public void RegisterScalers(UIScreenResolutionScaler screenScaler)
        {
            if (_fullScreen != null)
            {
                _fullScreen.RegisterScaler(screenScaler);
            }

            if (_modal != null)
            {
                _modal.RegisterScaler(screenScaler);
            }

            if (_tooltip != null)
            {
                _tooltip.RegisterScaler(screenScaler);
            }

            if (_loading != null)
            {
                _loading.RegisterScaler(screenScaler);
            }
        }

        // PORTED_RVA: 0x4d52fb4
        public void UnregisterScalers(UIScreenResolutionScaler screenScaler)
        {
            if (_fullScreen != null)
            {
                _fullScreen.UnregisterScaler(screenScaler);
            }

            if (_modal != null)
            {
                _modal.UnregisterScaler(screenScaler);
            }

            if (_tooltip != null)
            {
                _tooltip.UnregisterScaler(screenScaler);
            }

            if (_loading != null)
            {
                _loading.UnregisterScaler(screenScaler);
            }
        }

        // PORTED_RVA: 0x4d530d4
        private void OnValidate()
        {
            ConfigureRenderOrders();
        }

        // PORTED_RVA: 0x4d529cc
        private void ConfigureRenderOrders()
        {
            if (_fullScreen != null)
            {
                _fullScreen.ConfigureRenderOrder(WindowUiLayer.FullScreen);
            }

            if (_modal != null)
            {
                _modal.ConfigureRenderOrder(WindowUiLayer.Modal);
            }

            if (_tooltip != null)
            {
                _tooltip.ConfigureRenderOrder(WindowUiLayer.Tooltip);
            }

            if (_loading != null)
            {
                _loading.ConfigureRenderOrder(WindowUiLayer.Loading);
            }
        }

        // PORTED_RVA: 0x4d53240
        public WindowLayerContext()
        {
        }
    }
}
