// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog.RewardsSetTutorialSubDialogPageDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public class RewardsSetTutorialSubDialogPageDescription : ITutorialSubDialogPageDescription
    {
        // PORTED_RVA: 0x4f28a44
        public string Type { get; }

        // PORTED_RVA: 0x4f28a4c
        public int Order { get; }

        // PORTED_RVA: 0x4f28a54
        public string Subtitle { get; }

        // PORTED_RVA: 0x4f28a5c
        public string BottomTip { get; }

        // PORTED_RVA: 0x4f28a64
        public RewardsSetTutorialSubDialogPageDescription(IDictionary<string, object> descrNode, int order)
        {
            Type = descrNode.GetString("type", string.Empty);
            Order = order;
            Subtitle = descrNode.GetString("subtitle", string.Empty);
            BottomTip = descrNode.GetString("bottom_tip", string.Empty);
        }
    }
}
