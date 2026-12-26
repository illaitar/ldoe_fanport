// PORTED_CLASS: Assets.Core.Game.Dialogs.GrowFundButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class GrowFundButtonContainer : PushButtonContainer
    {
        // PORTED_RVA: 0x4d2b578
        // PORTED_RVA: 0x4d2b580
        [field: SerializeField]
        public Button Button { get; private set; }

        // PORTED_RVA: 0x4d2b588
        // PORTED_RVA: 0x4d2b590
        [field: SerializeField]
        public GameObject NotifyGo { get; private set; }

        // PORTED_RVA: 0x4d2b598
        // PORTED_RVA: 0x4d2b5a0
        [field: SerializeField]
        public CustomText NotificationLabel { get; private set; }

        // PORTED_RVA: 0x4d2b5a8
        public GrowFundButtonContainer()
        {
        }
    }
}
