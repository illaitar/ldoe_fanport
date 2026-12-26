// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.LocationBossEncounterContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using Assets.Core.Models.RegionalEncounters;
using Assets.Core.UI.Common.TimerView.View;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class LocationBossEncounterContainer : MonoBehaviour
    {
        public enum BossCountState
        {
            Enabled = 0,
            Disabled = 1,
        }

        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private StateElementBase _bossState;

        [SerializeField]
        private StateElementBase _bossCountState;

        [SerializeField]
        private Image _bossIcon;

        [SerializeField]
        private CustomText _bossDescription;

        [SerializeField]
        private CustomText _bossProgress;

        [SerializeField]
        private Image _bossPointsIcon;

        [SerializeField]
        private CustomText _progressDescription;

        [SerializeField]
        private Image _bossProgressBar;

        [SerializeField]
        private TimerView _endOfCycleTimerView;

        // PORTED_RVA: 0x5006c8c
        public ITimerView EndOfCycleTimerView => _endOfCycleTimerView;

        // PORTED_RVA: 0x5006c94
        public void SetActive(bool isActive)
        {
            _root.SetSafeActive(isActive);
        }

        // PORTED_RVA: 0x5006ca0
        public void UpdateBossData(
            RegionalEncountersModel.BossState bossState,
            BossCountState bossCountState,
            Sprite bossIcon,
            string bossDescription,
            string bossProgressText,
            Sprite bossPointsIcon,
            string progressDescription,
            float progressAmount)
        {
            _bossState.State = (int)bossState;
            _bossCountState.State = (int)bossCountState;
            _bossIcon.sprite = bossIcon;
            _bossDescription.text = bossDescription;
            _bossProgress.text = bossProgressText;
            _bossPointsIcon.sprite = bossPointsIcon;
            _progressDescription.text = progressDescription;
            _bossProgressBar.fillAmount = Mathf.Clamp01(progressAmount);
        }

        // PORTED_RVA: 0x5006d90
        public LocationBossEncounterContainer()
        {
        }
    }
}
