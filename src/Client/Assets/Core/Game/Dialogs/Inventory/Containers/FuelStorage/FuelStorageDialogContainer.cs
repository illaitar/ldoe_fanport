// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage.FuelStorageDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Inventory;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers.FuelStorage
{
    public sealed class FuelStorageDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private InventoryCellController _fuelCell;
        [SerializeField]
        private Button _pourOnButton;
        [SerializeField]
        private Button _pourOffButton;
        [SerializeField]
        private Image _fuelProgressBar;
        [SerializeField]
        private CustomText _fuelAmountText;
        [SerializeField]
        private List<FuelStorageTransportItemContainer> _transports;
        [SerializeField]
        private Button _useAllFuelStacks;
        [SerializeField]
        private Button _fillAllFuelStacks;
        [SerializeField]
        private Button _upgradeButton;
        [SerializeField]
        private GameObject _upgradeButtonRoot;
        [SerializeField]
        private LabelNotifyController _labelNotifyController;

        public GameObject Root
        {
            // PORTED_RVA: 0x5145694
            get => _root;
        }

        public CustomText Title
        {
            // PORTED_RVA: 0x514569c
            get => _title;
        }

        public InventoryCellController FuelCell
        {
            // PORTED_RVA: 0x51456a4
            get => _fuelCell;
        }

        public Button PourOnButton
        {
            // PORTED_RVA: 0x51456ac
            get => _pourOnButton;
        }

        public Button PourOffButton
        {
            // PORTED_RVA: 0x51456b4
            get => _pourOffButton;
        }

        public Image FuelProgressBar
        {
            // PORTED_RVA: 0x51456bc
            get => _fuelProgressBar;
        }

        public CustomText FuelAmountText
        {
            // PORTED_RVA: 0x51456c4
            get => _fuelAmountText;
        }

        public List<FuelStorageTransportItemContainer> Transports
        {
            // PORTED_RVA: 0x51456cc
            get => _transports;
        }

        public Button UseAllFuelStacks
        {
            // PORTED_RVA: 0x51456d4
            get => _useAllFuelStacks;
        }

        public Button FillAllFuelStacks
        {
            // PORTED_RVA: 0x51456dc
            get => _fillAllFuelStacks;
        }

        public Button UpgradeButton
        {
            // PORTED_RVA: 0x51456e4
            get => _upgradeButton;
        }

        public GameObject UpgradeButtonRoot
        {
            // PORTED_RVA: 0x51456ec
            get => _upgradeButtonRoot;
        }

        public LabelNotifyController LabelNotifyController
        {
            // PORTED_RVA: 0x51456f4
            get => _labelNotifyController;
        }

        // PORTED_RVA: 0x51456fc
        public FuelStorageDialogContainer()
        {
        }
    }
}
