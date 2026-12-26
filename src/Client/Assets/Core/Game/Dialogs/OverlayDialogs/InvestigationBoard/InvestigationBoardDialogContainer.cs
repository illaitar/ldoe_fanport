// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationBoardDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public class InvestigationBoardDialogContainer : MonoBehaviour
    {
        public StateGroup State;
        public CustomText Timer;
        public CustomText ClaimRewardText;
        public Button CloseButton;
        public InvestigationCardContainer CardContainer;
        public InvestigationBoardItemContainer[] ItemContainers;
    }
}
