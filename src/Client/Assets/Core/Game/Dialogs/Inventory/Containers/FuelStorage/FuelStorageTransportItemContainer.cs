// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage.FuelStorageTransportItemContainer
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage
{
    public class FuelStorageTransportItemContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private StateGroup _transportState;
        [SerializeField]
        private Image _transportIcon;
        [SerializeField]
        private CustomText _fuelAmountText;
        [SerializeField]
        private Button _button;

        public GameObject Root
        {
            // PORTED_RVA: 0x5145704
            get => _root;
        }

        public StateGroup TransportState
        {
            // PORTED_RVA: 0x514570c
            get => _transportState;
        }

        public Image TransportIcon
        {
            // PORTED_RVA: 0x5145714
            get => _transportIcon;
        }

        public CustomText FuelAmountText
        {
            // PORTED_RVA: 0x514571c
            get => _fuelAmountText;
        }

        public Button Button
        {
            // PORTED_RVA: 0x5145724
            get => _button;
        }

        // PORTED_RVA: 0x514572c
        public FuelStorageTransportItemContainer()
        {
        }
    }
}
