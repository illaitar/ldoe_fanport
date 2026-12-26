// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.Containers.BravoTerminalDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Terminal.Containers
{
    public class BravoTerminalDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button CloseButton;
        public List<BravoTerminalDialogButtonController> ActivateButtons;
        public CanvasGroup ButtonsCanvas;
        public Button ActivateButton;
        public StateGroup ActivateButtonState;
        public CustomText StartButtonText;
        public StateGroup EnergyPalelState;
        public StateGraphicColor EnergyIconState;
        public List<StateGraphicColor> UseEnergyIconStates;
        public CustomText Desciption;
        public CustomText Notification;
        public AlphaAnimation NotificationAnimation;

        // PORTED_RVA: 0x4dd6c3c
        public BravoTerminalDialogContainer()
        {
        }
    }
}
