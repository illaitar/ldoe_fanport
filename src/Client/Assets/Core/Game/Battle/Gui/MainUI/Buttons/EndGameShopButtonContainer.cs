// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.EndGameShopButtonContainer
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class EndGameShopButtonContainer : PushButtonContainer
    {
        // PORTED_RVA: 0x4d06594
        // PORTED_RVA: 0x4d0659c
        [field: SerializeField]
        public Button Button { get; private set; }

        // PORTED_RVA: 0x4d065a4
        // PORTED_RVA: 0x4d065ac
        [field: SerializeField]
        public GameObject NotifyGo { get; private set; }

        // PORTED_RVA: 0x4d065b4
        public EndGameShopButtonContainer()
        {
        }
    }
}
