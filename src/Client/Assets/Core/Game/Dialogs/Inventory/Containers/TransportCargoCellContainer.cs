// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TransportCargoCellContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class TransportCargoCellContainer : MonoBehaviour
    {
        public GameObject CargoPanel;
        public Button TakeCargoButton;
        public StateElementBase TakeCargoButtonState;
        public CustomText CargoName;
        public CustomText CargoLabel;
        public Image Icon;
        public CustomText TakeCargoButtonLabel;

        // PORTED_RVA: 0x5145318
        public TransportCargoCellContainer()
        {
        }
    }
}
