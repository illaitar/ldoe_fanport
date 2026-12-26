// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog.TutorialSubDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Client.Game.Dialogs.OverlayDialogs.TutorialDialog;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public class TutorialSubDialogDescription
    {
        // PORTED_RVA: 0x4f28e9c
        public string DialogHeader { get; }

        // PORTED_RVA: 0x4f28ea4
        public string BottomTip { get; }

        // PORTED_RVA: 0x4f28eac
        public List<ITutorialSubDialogPageDescription> Pages { get; } = new List<ITutorialSubDialogPageDescription>();

        // PORTED_RVA: 0x4f28eb4
        public TutorialSubDialogDescription(IDictionary<string, object> descrNode)
        {
            DialogHeader = descrNode.GetString("dialog_header", string.Empty);
            BottomTip = descrNode.GetString("bottom_tip", string.Empty);
            var pages = descrNode.GetNodeList("pages");
            for (var i = 0; i < pages.Count; i++)
            {
                var pageNode = pages[i];
                var type = pageNode.GetString("type", string.Empty);
                ITutorialSubDialogPageDescription page = type switch
                {
                    "three_image" => new ThreePictureTutorialSubDialogPageDescription(pageNode, i + 1),
                    "equipment_set" => new RewardsSetTutorialSubDialogPageDescription(pageNode, i + 1),
                    "possible_items" => new PossibleItemsTutorialSubDialogPageDescription(pageNode, i + 1),
                    _ => throw new ArgumentOutOfRangeException()
                };
                Pages.Add(page);
            }
        }
    }
}
