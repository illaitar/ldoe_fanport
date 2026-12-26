// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.JanitorBuyControllerContainer
using Assets.Core.Game.Dialogs.Craft.Controllers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class JanitorBuyControllerContainer : MonoBehaviour
    {
        public Button TradeButton;
        public Button BuyButton;
        [SpaceAttribute]
        public CustomText BuyButtonText;
        [SpaceAttribute]
        public LabelNotifyController Notify;

        // PORTED_RVA: 0x5144530
        public JanitorBuyControllerContainer()
        {
        }
    }
}
