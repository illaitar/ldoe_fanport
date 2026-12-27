// PORTED_CLASS: Assets.Core.Game.Dialogs.BirthdayWindow.BirthdayDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.BirthdayWindow
{
    public sealed class BirthdayDialogContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private Localize _nameText;
        [SerializeField]
        private Localize _descriptionText;
        [SerializeField]
        private Button _closeDialogButton;
        [Space]
        [SerializeField]
        private CustomText _rerollButtonCost;
        [SerializeField]
        private Image _rerollButtonResourceImage;
        [Space]
        [SerializeField]
        private Image _buyResourceImage;
        [SerializeField]
        private CustomText _buyResourceAmount;
        [Space]
        [SerializeField]
        private CustomText _openButtonCost;
        [SerializeField]
        private Image _openButtonResourceImage;
        [SerializeField]
        private CustomText _timer;
        [Space]
        [SerializeField]
        private List<BirthdayDialogCardContainer> birthdayCardContainers;
        [Space]
        [SerializeField]
        private Button _rerollButton;
        [SerializeField]
        private Button _openButton;
        [SerializeField]
        private Button _buyResourceButton;
        [SerializeField]
        private BirthdayDialogUpgradeSkinWindowContainer _upgradeContainer;

        public GameObject Root
        {
            // PORTED_RVA: 0x529ae1c
            get => _root;
        }

        public IList<BirthdayDialogCardContainer> BirthdayCardContainers
        {
            // PORTED_RVA: 0x529ae24
            get => birthdayCardContainers;
        }

        public Localize NameText
        {
            // PORTED_RVA: 0x529ae2c
            get => _nameText;
        }

        public Localize DescriptionText
        {
            // PORTED_RVA: 0x529ae34
            get => _descriptionText;
        }

        public CustomText RerollButtonCost
        {
            // PORTED_RVA: 0x529ae3c
            get => _rerollButtonCost;
        }

        public CustomText OpenButtonCost
        {
            // PORTED_RVA: 0x529ae44
            get => _openButtonCost;
        }

        public CustomText BuyResourceAmount
        {
            // PORTED_RVA: 0x529ae4c
            get => _buyResourceAmount;
        }

        public CustomText Timer
        {
            // PORTED_RVA: 0x529ae54
            get => _timer;
        }

        public Button RerollButton
        {
            // PORTED_RVA: 0x529ae5c
            get => _rerollButton;
        }

        public Button OpenButton
        {
            // PORTED_RVA: 0x529ae64
            get => _openButton;
        }

        public Button BuyResourceButton
        {
            // PORTED_RVA: 0x529ae6c
            get => _buyResourceButton;
        }

        public Button CloseDialogButton
        {
            // PORTED_RVA: 0x529ae74
            get => _closeDialogButton;
        }

        public Image RerollButtonResourceImage
        {
            // PORTED_RVA: 0x529ae7c
            get => _rerollButtonResourceImage;
        }

        public Image OpenButtonResourceImage
        {
            // PORTED_RVA: 0x529ae84
            get => _openButtonResourceImage;
        }

        public Image BuyResourceImage
        {
            // PORTED_RVA: 0x529ae8c
            get => _buyResourceImage;
        }

        public BirthdayDialogUpgradeSkinWindowContainer UpgradeContainer
        {
            // PORTED_RVA: 0x529ae94
            get => _upgradeContainer;
        }

        // PORTED_RVA: 0x529ae9c
        public BirthdayDialogContainer()
        {
        }
    }
}
