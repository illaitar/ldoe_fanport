// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardsSetTutorialSubDialogView
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class RewardsSetTutorialSubDialogView : BaseTutorialSubDialogView
    {
        // PORTED_RVA: 0x4f1c6d8
        [field: SerializeField]
        public List<RewardSetView> SetViewList { get; private set; }

        // PORTED_RVA: 0x4f1c6e8
        [field: SerializeField]
        public Transform SetViewsRoot { get; private set; }

        // PORTED_RVA: 0x4f1c6f8
        public RewardsSetTutorialSubDialogView()
        {
        }
    }
}
