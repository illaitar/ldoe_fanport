// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog.ThreePictureTutorialSubDialogPageDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public class ThreePictureTutorialSubDialogPageDescription : ITutorialSubDialogPageDescription
    {
        // PORTED_RVA: 0x4f28be0
        public string Type { get; }

        // PORTED_RVA: 0x4f28be8
        public int Order { get; }

        // PORTED_RVA: 0x4f28bf0
        public string Subtitle { get; }

        // PORTED_RVA: 0x4f28bf8
        public string BottomTip { get; }

        // PORTED_RVA: 0x4f28c00
        public string FirstTerm { get; }

        // PORTED_RVA: 0x4f28c08
        public string FirstImage { get; }

        // PORTED_RVA: 0x4f28c10
        public string SecondTerm { get; }

        // PORTED_RVA: 0x4f28c18
        public string SecondImage { get; }

        // PORTED_RVA: 0x4f28c20
        public string ThirdTerm { get; }

        // PORTED_RVA: 0x4f28c28
        public string ThirdImage { get; }

        // PORTED_RVA: 0x4f28c30
        public ThreePictureTutorialSubDialogPageDescription(IDictionary<string, object> descrNode, int order)
        {
            Type = descrNode.GetString("type", string.Empty);
            Order = order;
            Subtitle = descrNode.GetString("subtitle", string.Empty);
            BottomTip = descrNode.GetString("bottom_tip", string.Empty);
            FirstTerm = descrNode.GetString("first_term", string.Empty);
            FirstImage = descrNode.GetString("first_image", string.Empty);
            SecondTerm = descrNode.GetString("second_term", string.Empty);
            SecondImage = descrNode.GetString("second_image", string.Empty);
            ThirdTerm = descrNode.GetString("third_term", string.Empty);
            ThirdImage = descrNode.GetString("third_image", string.Empty);
        }
    }
}
