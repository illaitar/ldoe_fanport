// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog.ProcessingPanelContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog
{
    public sealed class ProcessingPanelContainer : MonoBehaviour
    {
        [Space]
        public CustomText LevelLabel;
        [Space]
        public CustomText CurrencyAmount;
        public CustomText CurrencyName;
        public Image CurrencyIcon;
        public CustomText CurrencyButtonAmount;
        public CustomText CurrencyButtonText;
        public Image CurrencyButtonIcon;
        [Space]
        public CustomText Timer;
        [Space]
        public Image BpRewardIcon;
        public Image LootResourceRewardIcon;
        public Image ThirdResourceRewardIcon;
        public CustomText BpRewardAmount;
        public CustomText LootResourceRewardAmount;
        public CustomText ThirdResourceRewardAmount;
        public Button CloseButton;
        public Button StartButton;
        public List<ProcessingThreatInteractiveItem> ItemThreats;
        public List<StateGroup> ExtractorsState;
        public List<CustomText> ExtractorsNames;

        // PORTED_RVA: 0x4f7c06c
        public ProcessingPanelContainer()
        {
        }
    }
}
