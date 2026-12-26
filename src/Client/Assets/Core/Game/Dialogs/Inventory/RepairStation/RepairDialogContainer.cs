// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RepairStation.RepairDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.RepairStation
{
    public sealed class RepairDialogContainer : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _root;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _fillAnimationImage;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _descriptionLabel;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _timeLabel;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _repairPanelState;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _skipButtonGo;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _skipAmountLabel;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _skpButton;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _skipResourceIcon;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController _inputInventory;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController _outputInventory;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGameObject _currencyPanelState;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _currencyIcon;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _currencyLabelAmount;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController _failNotification;

        public global::UnityEngine.GameObject Root
        {
            // PORTED_RVA: 0x50a5acc
            get => _root;
        }

        public global::UnityEngine.GameObject SkipButtonGo
        {
            // PORTED_RVA: 0x50a5ad4
            get => _skipButtonGo;
        }

        public global::UnityEngine.UI.Image FillAnimationImage
        {
            // PORTED_RVA: 0x50a5adc
            get => _fillAnimationImage;
        }

        public global::TMPro.CustomText TimeLabel
        {
            // PORTED_RVA: 0x50a5ae4
            get => _timeLabel;
        }

        public global::TMPro.CustomText SkipAmountLabel
        {
            // PORTED_RVA: 0x50a5aec
            get => _skipAmountLabel;
        }

        public global::UnityEngine.UI.Image SkipResourceIcon
        {
            // PORTED_RVA: 0x50a5af4
            get => _skipResourceIcon;
        }

        public global::TMPro.CustomText DescriptionLabel
        {
            // PORTED_RVA: 0x50a5afc
            get => _descriptionLabel;
        }

        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController InputInventory
        {
            // PORTED_RVA: 0x50a5b04
            get => _inputInventory;
        }

        public global::Assets.Core.Game.Dialogs.Inventory.InventorySlotsController OutputInventory
        {
            // PORTED_RVA: 0x50a5b0c
            get => _outputInventory;
        }

        public global::UnityEngine.UI.Button SkipButton
        {
            // PORTED_RVA: 0x50a5b14
            get => _skpButton;
        }

        public global::UnityEngine.UI.Image CurrencyIcon
        {
            // PORTED_RVA: 0x50a5b1c
            get => _currencyIcon;
        }

        public global::TMPro.CustomText CurrencyLabelAmount
        {
            // PORTED_RVA: 0x50a5b24
            get => _currencyLabelAmount;
        }

        public global::Assets.Core.Game.UI.State.StateGameObject CurrencyPanelState
        {
            // PORTED_RVA: 0x50a5b2c
            get => _currencyPanelState;
        }

        public global::Assets.Core.Game.UI.State.StateGroup RepairPanelState
        {
            // PORTED_RVA: 0x50a5b34
            get => _repairPanelState;
        }

        // PORTED_RVA: 0x50a291c
        public void ShowFailNotification(string label)
        {
            if (_failNotification != null)
            {
                _failNotification.Show(label);
            }
        }

        // PORTED_RVA: 0x50a5b3c
        public RepairDialogContainer()
        {
        }
    }
}
