// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CatHouse.MultiCatHouseTabContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Models.Cats;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.CatHouse
{
    public class MultiCatHouseTabContainer : MonoBehaviour
    {
        [SerializeField]
        private StateElementBase _tabActiveState;
        [SerializeField]
        private StateElementBase _tabCatState;
        [SerializeField]
        private Button _selfButton;
        [SerializeField]
        private Image _image;
        [SerializeField]
        private Image _colorImage;
        [SerializeField]
        private Image _сatCollar;
        [SerializeField]
        private StateRectTransform _catCollarState;
        [SerializeField]
        private StateRectTransform _kittenCollarState;
        [SerializeField]
        private StateGroup _rewardNotificationState;
        [SerializeField]
        private StateGroup _rankState;

        // PORTED_RVA: 0x5170b8c
        public Button SelfButton => _selfButton;

        // PORTED_RVA: 0x5170b94
        public void SetActiveTab(bool isActive)
        {
            _tabActiveState.State = isActive ? 1 : 2;
        }

        // PORTED_RVA: 0x5170bbc
        public void SelectTab()
        {
            _tabActiveState.State = 0;
        }

        // PORTED_RVA: 0x5170bdc
        public void DeselectTab()
        {
            _tabActiveState.State = 1;
        }

        // PORTED_RVA: 0x5170bfc
        public void SetCatState(bool hasCat)
        {
            _tabCatState.State = hasCat ? 0 : 1;
        }

        // PORTED_RVA: 0x5170c20
        public void SetCatIcon(CatIconInfo catIconInfo)
        {
            _image.sprite = catIconInfo.Icon;
            _colorImage.sprite = catIconInfo.ColorIcon;
            _сatCollar.sprite = catIconInfo.CollarIcon;
            StateRectTransform collarState = !catIconInfo.IsKitten ? _catCollarState : _kittenCollarState;
            collarState.State = catIconInfo.CollarPositionState;
        }

        // PORTED_RVA: 0x5170ca4
        public void SetRewardNotificationState(bool hasReward)
        {
            _rewardNotificationState.State = hasReward ? 0 : 1;
        }

        // PORTED_RVA: 0x5170cc8
        public void SetCatRankState(int state)
        {
            _rankState.State = state;
        }

        // PORTED_RVA: 0x5170ce4
        public MultiCatHouseTabContainer()
        {
        }
    }
}
