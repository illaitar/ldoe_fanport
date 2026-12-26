// PORTED_CLASS: Assets.Core.Models.Dialogs.DialogDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Dialogs
{
    public class DialogDescription : global::Assets.Core.Models.Description.Description
    {
        public class ShowHideInfoDescription : global::Assets.Core.Models.Description.Description
        {
            public bool IsAnimated { get; }
            public float ShowAnimationDuration { get; }
            public float HideAnimationDuration { get; }

            // PORTED_RVA: 0x5f6ec8c
            public ShowHideInfoDescription(IDictionary<string, object> descrNode)
                : base(string.Empty, descrNode)
            {
                IsAnimated = descrNode.GetBool("is_animated", false);
                ShowAnimationDuration = descrNode.GetFloat("show_animation_duration", 1f);
                HideAnimationDuration = descrNode.GetFloat("hide_animation_duration", 1f);
            }
        }

        public string Name { get; }
        public string Description { get; }
        public string Sprite { get; }
        public string PathBundle { get; }
        public WindowUiTechnology UiTechnology { get; }
        public WindowUiLayer UiLayer { get; }
        public string PlayerStatisticsDialogTag { get; }
        public bool FullScreen { get; }
        public ShowHideInfoDescription ShowHideMainUiInfo { get; }
        public bool IsDrawOnlyUpperUi { get; }
        public bool IsSetUiCameraMode { get; }
        public bool IsWithAnimation { get; }
        public bool CloseOverlayDialogs { get; }
        public IDictionary<string, object> Params { get; }
        public string SubScene { get; }

        // PORTED_RVA: 0x5f6e638
        public bool IsForSubScene => !string.IsNullOrEmpty(SubScene);

        public bool DoNotUnload { get; }
        public string InfoDialogId { get; }

        // PORTED_RVA: 0x5f6e668
        public DialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            Sprite = descrNode.GetString("sprite", string.Empty);
            PathBundle = descrNode.GetString("path_bundle", string.Empty);
            UiTechnology = WindowUiConfiguration.GetTechnology(descrNode, WindowUiTechnology.Ugui);
            UiLayer = WindowUiConfiguration.GetLayer(descrNode, WindowUiLayer.FullScreen);
            PlayerStatisticsDialogTag = descrNode.GetString("player_statistics_dialog_tag", string.Empty);
            FullScreen = descrNode.GetBool("full_screen", true);
            ShowHideMainUiInfo = new ShowHideInfoDescription(descrNode.TryGetNode("show_hide_main_ui_info"));
            IsDrawOnlyUpperUi = descrNode.GetBool("is_draw_only_upper_ui", true);
            IsSetUiCameraMode = descrNode.GetBool("is_set_ui_camera_mode", true);
            IsWithAnimation = descrNode.GetBool("is_with_animation", false);
            CloseOverlayDialogs = descrNode.GetBool("close_overlay_dialogs", false);
            Params = RawNodeDetacher.DetachRawNode(descrNode.TryGetNode("params"));
            SubScene = descrNode.GetString("sub_scene", string.Empty);
            DoNotUnload = descrNode.GetBool("do_not_unload", false);
            InfoDialogId = descrNode.GetString("info_dialog_id", string.Empty);
        }

        // PORTED_RVA: 0x5f6ed78
        private void DebugAddressables()
        {
        }
    }
}
