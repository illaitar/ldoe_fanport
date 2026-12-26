// PORTED_CLASS: Assets.Core.Game.Dialogs.Terminal.Containers.TerminalDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Terminal.Containers
{
    public class TerminalDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button CloseButton;
        public Button ConfirmButton;
        public Image ConfirmImage;
        public CustomText DeniedText;
        [Space]
        public List<InputButtonController> InputKeys;
        [Space]
        public Button KeyBackspaceButton;
        [Space]
        public CustomText InputText;
        public Image InputCursorImage;
        public RectTransform InputCursorTransform;

        // PORTED_RVA: 0x4dd6c4c
        // PORTED_RVA: 0x4dd6c54
        [field: SerializeField]
        public AdsButtonContainer AdsButton { get; private set; }

        // PORTED_RVA: 0x4dd6c5c
        public TerminalDialogContainer()
        {
        }
    }
}
