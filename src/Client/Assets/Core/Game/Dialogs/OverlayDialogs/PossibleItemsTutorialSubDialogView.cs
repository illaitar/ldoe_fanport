// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.PossibleItemsTutorialSubDialogView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class PossibleItemsTutorialSubDialogView : BaseTutorialSubDialogView
    {
        // PORTED_RVA: 0x4f1c648
        // PORTED_RVA: 0x4f1c650
        [field: SerializeField]
        public List<RewardCell> ViewList { get; private set; }

        // PORTED_RVA: 0x4f1c658
        // PORTED_RVA: 0x4f1c660
        [field: SerializeField]
        public Transform ViewsRoot { get; private set; }

        // PORTED_RVA: 0x4f1c668
        public PossibleItemsTutorialSubDialogView()
        {
        }
    }
}
