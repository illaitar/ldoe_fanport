// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog.UnpackBunkerRewardsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Craft.Controllers;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.UnpackDialog
{
    public class UnpackBunkerRewardsContainer : MonoBehaviour
    {
        public CustomText Title;
        public UnpackProgressBarController ProgressBar;
        public UnpackRewardsLineController RewardsLine;
        public UnpackButtonsController Buttons;
        public LabelNotifyController Notify;
        public float TimeOfHideAfterUnpack;

        // PORTED_RVA: 0x52f8c70
        public UnpackBunkerRewardsContainer()
        {
        }
    }
}
