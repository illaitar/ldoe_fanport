// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.DestinationInfo.DestinationInfoContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.DestinationInfo
{
    public class DestinationInfoContainer : MonoBehaviour
    {
        [Space]
        public CustomText NameLabel;

        [Space]
        public CustomText DestinationLabel;

        public CustomText LocationLabel;

        [Space]
        public Button FocusButton;

        // PORTED_RVA: 0x4854dcc
        public DestinationInfoContainer()
        {
        }
    }
}
