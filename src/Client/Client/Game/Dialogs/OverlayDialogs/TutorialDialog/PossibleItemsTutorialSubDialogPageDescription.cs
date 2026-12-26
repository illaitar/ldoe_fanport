// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.TutorialDialog.PossibleItemsTutorialSubDialogPageDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Extensions;

namespace Client.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public class PossibleItemsTutorialSubDialogPageDescription : ITutorialSubDialogPageDescription
    {
        // PORTED_RVA: 0x512427c
        public string Type { get; }

        // PORTED_RVA: 0x5124284
        public int Order { get; }

        // PORTED_RVA: 0x512428c
        public string Subtitle { get; }

        // PORTED_RVA: 0x5124294
        public string BottomTip { get; }

        // PORTED_RVA: 0x512429c
        public string Tag { get; }

        // PORTED_RVA: 0x51242a4
        public PossibleItemsTutorialSubDialogPageDescription(IDictionary<string, object> descrNode, int order)
        {
            Type = descrNode.GetString("type", "");
            Order = order;
            Subtitle = descrNode.GetString("subtitle", "");
            BottomTip = descrNode.GetString("bottom_tip", "");
            Tag = descrNode.GetString("tag", "");
        }
    }
}
