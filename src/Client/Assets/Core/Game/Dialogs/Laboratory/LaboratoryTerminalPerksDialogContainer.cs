// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.LaboratoryTerminalPerksDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class LaboratoryTerminalPerksDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button CloseWindowButton;
        [Space]
        public CustomText SectorName;
        public Animator PerksPanelsAnimator;
        public StateGroup PerksPanelStateGroup;
        [Space]
        public Button ApplyPerkButton;
        public Button ApplyPerkConfirmButton;
        public Button ApplyPerkDeclineButton;
        [Space]
        public List<Button> ThreatsDescriptionButtons;
        public GameObject ThreatsDescriptionContainer;
        public Button ThreatsDescriptionCloseButton;
        public Button ThreatsDescriptionBackgroundButton;
        [Space]
        public CustomText NotSelectedPanelCaption;
        public CustomText SelectedPanelCaption;
        public CustomText SelectedPanelDescription;
        public CustomText SelectedPanelPerkDescription;
        public TerminalPerkController SelectedPerkControler;
        [Space]
        public Button RerollButton;
        public CustomText RerollButtonText;
        public CustomText RerollButtonAmountText;
        [Space]
        public GameObject RerollPanel;
        public Button RerollPanelBgButton;
        public CustomText RerollPanelTitleText;
        public CustomText RerollPanelSubtitleText;
        public CustomText RerollPanelDescriptionText;
        public CustomText RerollConfirmButtonText;
        public CustomText RerollConfirmButtonAmountText;
        public Button RerollConfirmButton;
        public CustomText RerollDeclineButtonText;
        public Button RerollDeclineButton;
        [Space]
        public List<StateGroup> EnergyIcons;
        [Space]
        public CustomText PerksListCaption;
        public CustomText PerksListDescription;
        public StateElementBase PerksListTextColorState;
        public List<TerminalPerkController> AvailablePerksListControllers;
        [Space]
        public List<TerminalSectorPerkController> SectorsPerksListControllers;
        [Space]
        public List<StateImage> ThreatsList;
        [Space]
        public List<TerminalSectorThreatController> ThreatsDescriptionList;

        // PORTED_RVA: 0x4fd5860
        public LaboratoryTerminalPerksDialogContainer()
        {
        }
    }
}
