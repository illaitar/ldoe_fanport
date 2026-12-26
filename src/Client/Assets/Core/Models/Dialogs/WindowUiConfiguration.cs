// PORTED_CLASS: Assets.Core.Models.Dialogs.WindowUiConfiguration
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Dialogs
{
    public static class WindowUiConfiguration
    {
        public const string UiTechnologyKey = "ui_technology";
        public const string UiLayerKey = "ui_layer";
        public const string UxmlKey = "uxml";
        public const string UssKey = "uss";
        public const string CloseButtonKey = "close_button";
        public const string UseLayerHostKey = "use_layer_host";
        public const string AutoCloseKey = "auto_close";

        // PORTED_RVA: 0x5f6ea58
        public static WindowUiTechnology GetTechnology(IDictionary<string, object> descriptionNode, WindowUiTechnology defaultValue)
        {
            string value = descriptionNode.GetString(UiTechnologyKey, string.Empty).Trim().ToLowerInvariant();
            if (value == "ugui")
            {
                return WindowUiTechnology.Ugui;
            }
            if (value == "ui_toolkit")
            {
                return WindowUiTechnology.UiToolkit;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x5f6eb40
        public static WindowUiLayer GetLayer(IDictionary<string, object> descriptionNode, WindowUiLayer defaultValue)
        {
            string value = descriptionNode.GetString(UiLayerKey, string.Empty).Trim().ToLowerInvariant();
            if (value == "full_screen")
            {
                return WindowUiLayer.FullScreen;
            }
            if (value == "modal")
            {
                return WindowUiLayer.Modal;
            }
            if (value == "tooltip")
            {
                return WindowUiLayer.Tooltip;
            }
            if (value == "loading")
            {
                return WindowUiLayer.Loading;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x5f6f340
        public static WindowAutoClose GetAutoClose(IDictionary<string, object> descriptionNode, WindowAutoClose defaultValue)
        {
            string value = descriptionNode.GetString(AutoCloseKey, string.Empty).Trim().ToLowerInvariant();
            if (value == "always")
            {
                return WindowAutoClose.Always;
            }
            if (value == "on_scene_restart")
            {
                return WindowAutoClose.OnSceneRestart;
            }
            if (value == "never")
            {
                return WindowAutoClose.Never;
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x5f6f114
        public static string GetUxmlAddress(IDictionary<string, object> descriptionNode)
        {
            return descriptionNode.GetString(UxmlKey, string.Empty).Trim();
        }

        // PORTED_RVA: 0x5f6f184
        public static IReadOnlyList<string> GetUssAddresses(IDictionary<string, object> descriptionNode)
        {
            List<string> list = descriptionNode.GetStringList(UssKey, null);
            if (list == null || list.Count == 0)
            {
                return Array.Empty<string>();
            }
            list.RemoveAll(string.IsNullOrWhiteSpace);
            return list;
        }

        // PORTED_RVA: 0x5f6f2d0
        public static string GetCloseButtonName(IDictionary<string, object> descriptionNode)
        {
            return descriptionNode.GetString(CloseButtonKey, string.Empty).Trim();
        }
    }
}
