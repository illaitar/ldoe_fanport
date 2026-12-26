// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualDialogContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualDialogContainer : MonoBehaviour
    {
        [Space]
        public StateGroup RitualDialogState;
        public Image RitualIcon;
        [Space]
        public CustomText NameText;
        public CustomText DescriptionText;
        [Space]
        public CustomText CurrencyAmount;
        public Image CurrencyIcon;
        public CustomText CurrencyText;
        [Space]
        public CustomText MechanicDescriptionText;
        [Space]
        public CustomText Timer;
        public Button CloseButton;
        [Space]
        public RitualStageContainer LeftStageContainer;
        public RitualStageContainer RightStageContainer;

        // PORTED_RVA: 0x4f3a820
        public RitualDialogContainer()
        {
        }
    }
}
