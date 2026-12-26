// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BikerNPCDonate.BikerNPCDonateDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.UI.Common.TimerView.View;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BikerNPCDonate
{
    public class BikerNPCDonateDialogContainer : MonoBehaviour
    {
        public CustomText NpcNameLabel;
        public CustomText PhraseLabel;
        public CustomText DescriptionLabel;

        [Space]
        public CustomText ButtonLabel;
        public CustomText PriceAmount;
        public Button PayButton;

        [Space]
        public Image Icon;
        public Image ActionIcon;
        public Image PriceIcon;
        public GameObject PriceGO;

        [Space]
        public TimerView TimerView;

        // PORTED_RVA: 0x4fa7cfc
        public BikerNPCDonateDialogContainer()
        {
        }
    }
}
