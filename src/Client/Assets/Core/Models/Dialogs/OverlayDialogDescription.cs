// PORTED_CLASS: Assets.Core.Models.Dialogs.OverlayDialogDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Dialogs
{
    public class OverlayDialogDescription : global::Assets.Core.Models.Description.Description
    {
        public string PathBundle { get; }
        public WindowUiTechnology UiTechnology { get; }
        public WindowUiLayer UiLayer { get; }
        public bool UseLayerHost { get; }
        public string UxmlAddress { get; }
        public IReadOnlyList<string> UssAddresses { get; }
        public string CloseButtonName { get; }
        public bool Unload { get; }
        public WindowAutoClose AutoClose { get; }
        public string PlayerStatisticsDialogTag { get; set; }
        public IDictionary<string, object> Params { get; }

        // PORTED_RVA: 0x5f6ef08
        public bool IgnoreAutoClose => AutoClose != WindowAutoClose.Always;

        // PORTED_RVA: 0x5f6ef18
        public OverlayDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PathBundle = descrNode.GetString("path_bundle", string.Empty);
            UiTechnology = WindowUiConfiguration.GetTechnology(descrNode, WindowUiTechnology.Ugui);
            UiLayer = WindowUiConfiguration.GetLayer(descrNode, WindowUiLayer.Modal);
            UseLayerHost = descrNode.GetBool("use_layer_host", true);
            UxmlAddress = WindowUiConfiguration.GetUxmlAddress(descrNode);
            UssAddresses = WindowUiConfiguration.GetUssAddresses(descrNode);
            CloseButtonName = WindowUiConfiguration.GetCloseButtonName(descrNode);
            Unload = descrNode.GetBool("unload", true);
            AutoClose = WindowUiConfiguration.GetAutoClose(descrNode, WindowAutoClose.Always);
            PlayerStatisticsDialogTag = descrNode.GetString("player_statistics_dialog_tag", string.Empty);
            Params = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
        }

        // PORTED_RVA: 0x5f6f45c
        public OverlayDialogDescription(string id, string pathBundle, bool unload, IDictionary<string, object> @params)
            : base(id, null)
        {
            PathBundle = pathBundle;
            UiTechnology = WindowUiTechnology.Ugui;
            UiLayer = WindowUiLayer.Modal;
            UseLayerHost = true;
            UxmlAddress = string.Empty;
            UssAddresses = Array.Empty<string>();
            CloseButtonName = string.Empty;
            Unload = unload;
            AutoClose = WindowAutoClose.Always;
            Params = @params;
        }

        // PORTED_RVA: 0x5f6f5a8
        private void DebugAddressables()
        {
        }
    }
}
