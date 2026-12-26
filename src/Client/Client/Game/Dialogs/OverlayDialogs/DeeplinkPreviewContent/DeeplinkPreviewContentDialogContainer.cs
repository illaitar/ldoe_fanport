// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.DeeplinkPreviewContent.DeeplinkPreviewContentDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Game.Dialogs.OverlayDialogs.DeeplinkPreviewContent
{
    public class DeeplinkPreviewContentDialogContainer : MonoBehaviour
    {
        public Image Image;
        public CustomText Title;
        public CustomText Text;
        public StateElementBase LockedState;
        public CustomText LockedText;
        public Localize ButtonText;
        public Button CloseButton;

        // PORTED_RVA: 0x51254b8
        public DeeplinkPreviewContentDialogContainer()
        {
        }
    }
}
