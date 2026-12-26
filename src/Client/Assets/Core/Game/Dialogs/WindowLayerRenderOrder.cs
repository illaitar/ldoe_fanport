// PORTED_CLASS: Assets.Core.Game.Dialogs.WindowLayerRenderOrder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Dialogs;

namespace Assets.Core.Game.Dialogs
{
    public static class WindowLayerRenderOrder
    {
        public const int UguiFullScreen = 100;
        public const int UiToolkitFullScreen = 110;
        public const int UguiModal = 200;
        public const int UiToolkitModal = 210;
        public const int UguiTooltip = 300;
        public const int UiToolkitTooltip = 310;
        public const int Loading = 999;

        // PORTED_RVA: 0x4d53288
        public static int Get(WindowUiTechnology technology, WindowUiLayer layer)
        {
            if (technology == WindowUiTechnology.UiToolkit)
            {
                return layer switch
                {
                    WindowUiLayer.FullScreen => UiToolkitFullScreen,
                    WindowUiLayer.Modal => UiToolkitModal,
                    WindowUiLayer.Tooltip => UiToolkitTooltip,
                    WindowUiLayer.Loading => Loading,
                    _ => UguiFullScreen,
                };
            }

            if (technology == WindowUiTechnology.Ugui)
            {
                return layer switch
                {
                    WindowUiLayer.Modal => UguiModal,
                    WindowUiLayer.Tooltip => UguiTooltip,
                    WindowUiLayer.Loading => Loading,
                    _ => UguiFullScreen,
                };
            }

            return layer == WindowUiLayer.Loading ? Loading : UguiFullScreen;
        }
    }
}
