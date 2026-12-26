// PORTED_CLASS: Assets.Core.Game.Dialogs.HardMode.HardModeTerminalViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.HardMode
{
    public sealed class HardModeTerminalViewDescription
    {
        // PORTED_RVA: 0x4ffe22c
        // PORTED_RVA: 0x4ffe234
        public string ActionId { get; private set; }

        // PORTED_RVA: 0x4ffe23c
        // PORTED_RVA: 0x4ffe244
        public string CancelActionId { get; private set; }

        // PORTED_RVA: 0x4ffe24c
        // PORTED_RVA: 0x4ffe254
        public string CaptionLabel { get; private set; }

        // PORTED_RVA: 0x4ffe25c
        // PORTED_RVA: 0x4ffe264
        public string DescriptionLabel { get; private set; }

        // PORTED_RVA: 0x4ffe26c
        // PORTED_RVA: 0x4ffe274
        public string StatusLabel { get; private set; }

        // PORTED_RVA: 0x4ffe27c
        // PORTED_RVA: 0x4ffe284
        public string ConfirmLabel { get; private set; }

        // PORTED_RVA: 0x4ffe28c
        // PORTED_RVA: 0x4ffe294
        public string ExitLabel { get; private set; }

        // PORTED_RVA: 0x4ffe29c
        // PORTED_RVA: 0x4ffe2a4
        public float BarFillDuration { get; private set; }

        // PORTED_RVA: 0x4ffd8a4
        public HardModeTerminalViewDescription(IDictionary<string, object> descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
            CancelActionId = descrNode.GetString("cancel_action_id", string.Empty);
            CaptionLabel = descrNode.GetString("caption_label", string.Empty);
            DescriptionLabel = descrNode.GetString("description_label", string.Empty);
            StatusLabel = descrNode.GetString("status_label", string.Empty);
            ConfirmLabel = descrNode.GetString("confirm_label", string.Empty);
            ExitLabel = descrNode.GetString("exit_label", string.Empty);
            BarFillDuration = descrNode.GetFloat("bar_fill_duration", 0f);
        }
    }
}
