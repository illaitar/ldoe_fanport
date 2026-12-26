// PORTED_CLASS: Client.Game.Dialogs.Inventory.HomeRepairStation.HomeRepairDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Game.Dialogs.Inventory.HomeRepairStation
{
    public sealed class HomeRepairDialogContainer : MonoBehaviour
    {
        [Space]
        [SerializeField]
        private Image _currentDurabilityBar;
        [SerializeField]
        private Image _potentialDurabilityBar;
        [SerializeField]
        private float _maxDurabilityBarValue;
        [SerializeField]
        private StateGroup _buttonState;
        [Space]
        [SerializeField]
        private Animation _repairInProgressAnimation;

        // PORTED_RVA: 0x524b288
        // PORTED_RVA: 0x524b290
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x524b298
        // PORTED_RVA: 0x524b2a0
        [field: SerializeField]
        public List<InventoryCellController> InputCells { get; private set; }

        // PORTED_RVA: 0x524b2a8
        // PORTED_RVA: 0x524b2b0
        [field: SerializeField]
        public List<CustomText> RepairPercents { get; private set; }

        // PORTED_RVA: 0x524b2b8
        // PORTED_RVA: 0x524b2c0
        [field: SerializeField]
        public InventoryCellController ResultCell { get; private set; }

        // PORTED_RVA: 0x524b2c8
        // PORTED_RVA: 0x524b2d0
        [field: SerializeField]
        public CustomText CurrentDurability { get; private set; }

        // PORTED_RVA: 0x524b2d8
        // PORTED_RVA: 0x524b2e0
        [field: SerializeField]
        public CustomText RepairTime { get; private set; }

        // PORTED_RVA: 0x524b2e8
        // PORTED_RVA: 0x524b2f0
        [field: SerializeField]
        [field: Space]
        public Button StartButton { get; private set; }

        // PORTED_RVA: 0x524b2f8
        // PORTED_RVA: 0x524b300
        [field: SerializeField]
        public GameObject SkipButtonGo { get; private set; }

        // PORTED_RVA: 0x524b308
        // PORTED_RVA: 0x524b310
        [field: SerializeField]
        public CustomText SkipAmountLabel { get; private set; }

        // PORTED_RVA: 0x524b318
        // PORTED_RVA: 0x524b320
        [field: SerializeField]
        public StateElementBase PriceEnabledState { get; private set; }

        // PORTED_RVA: 0x524b328
        // PORTED_RVA: 0x524b330
        [field: SerializeField]
        public Button SkipButton { get; private set; }

        // PORTED_RVA: 0x524b338
        // PORTED_RVA: 0x524b340
        [field: SerializeField]
        public AdsButtonContainer AdsButtonContainer { get; private set; }

        // PORTED_RVA: 0x5248dc8
        public void SetProgressBarValues(int currentDurabilityPercents, int finalDurabilityPercents)
        {
            _currentDurabilityBar.fillAmount = currentDurabilityPercents * 0.01f * _maxDurabilityBarValue;
            _potentialDurabilityBar.fillAmount = finalDurabilityPercents * 0.01f * _maxDurabilityBarValue;
        }

        // PORTED_RVA: 0x5248e34
        public void SetButtonsState(ButtonsState state)
        {
            _buttonState.State = (int)state;
        }

        // PORTED_RVA: 0x5248e50
        public void RunRepairInProgressAnimation()
        {
            if (_repairInProgressAnimation.clip == null)
            {
                return;
            }

            AnimationState state = _repairInProgressAnimation[_repairInProgressAnimation.clip.name];
            state.speed = 1f;
            state.time = 0f;
            _repairInProgressAnimation.Play();
        }

        // PORTED_RVA: 0x5248e5c
        public void StopRepairInProgressAnimation()
        {
            _repairInProgressAnimation.Stop();
        }

        // PORTED_RVA: 0x524b348
        public HomeRepairDialogContainer()
        {
        }
    }
}
