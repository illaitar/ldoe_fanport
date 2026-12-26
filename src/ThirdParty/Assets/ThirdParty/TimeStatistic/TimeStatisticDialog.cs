// PORTED_CLASS: Assets.ThirdParty.TimeStatistic.TimeStatisticDialog
using Extensions;
using LdoeClient.Controllers.Time;
using LdoeClient.Controllers.Time.Statistics;
using TMPro;
using UnityEngine;

namespace Assets.ThirdParty.TimeStatistic
{
    public class TimeStatisticDialog : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;
        [SerializeField]
        private long _period = 1L;
        [Space]
        [SerializeField]
        private TextMeshProUGUI _interpolationTimeText;
        [SerializeField]
        private TextMeshProUGUI _simulationDelay;
        [SerializeField]
        private TextMeshProUGUI _averageLatency;
        [SerializeField]
        private TextMeshProUGUI _goodUpdatesText;
        [SerializeField]
        private TextMeshProUGUI _updateDelayTimeText;
        [SerializeField]
        private TextMeshProUGUI _updateReserveTimeText;
        [SerializeField]
        private TextMeshProUGUI _lateUpdatesText;
        [SerializeField]
        private TextMeshProUGUI _extrapolateFramesText;
        [SerializeField]
        private TextMeshProUGUI _battleShiftText;
        [SerializeField]
        private TextMeshProUGUI _userShiftText;
        private TimeController _timeController;
        private TimeStatisticsController _statistics;
        private bool _isActive;
        private float _ts;

        // PORTED_RVA: 0x95909d8
        public void Init(TimeController timeController)
        {
            _timeController = timeController;
            _statistics = (TimeStatisticsController)_timeController.StatisticsController;
        }

        // PORTED_RVA: 0x9590aac
        private void Update()
        {
            if (!_isActive)
            {
                return;
            }

            _ts += Time.deltaTime;
            if (_ts > (float)_period)
            {
                _ts = 0f;
                var updateDelayTime = _statistics.UpdateDelayTime;
                SetText(_updateDelayTimeText, string.Format("UpdateDelayTime: {0:0.0} [{1}, {2}]", updateDelayTime.Average, updateDelayTime.Min, updateDelayTime.Max));
                var updateReserveTime = _statistics.UpdateReserveTime;
                SetText(_updateReserveTimeText, string.Format("UpdateReserveTime: {0:0.0} [{1}, {2}]", updateReserveTime.Average, updateReserveTime.Min, updateReserveTime.Max));
                SetText(_lateUpdatesText, string.Format("LateUpdates: {0}", _statistics.LateUpdates.PeriodDiff));
                SetText(_extrapolateFramesText, string.Format("ExtrapolateFrames: {0}", _statistics.ExtrapolateFrames.PeriodDiff));
                SetText(_battleShiftText, string.Format("BattleShift: {0} (last:{1} diff: {2})", _timeController.SmoothBattleShift, _timeController.LastBattleShift, _timeController.SmoothBattleShift - _timeController.LastBattleShift));
                SetText(_userShiftText, string.Format("UserShift: {0} (last:{1} diff: {2})", _timeController.SmoothUserShift, _timeController.LastUserShift, _timeController.SmoothUserShift - _timeController.LastUserShift));
            }

            var qualityUpdates = _timeController.QualityUpdates;
            SetText(_goodUpdatesText, string.Format("Good updates :  {0:0.0}% (count: {1})", qualityUpdates.Value, qualityUpdates.Count));
            SetText(_simulationDelay, string.Format("SimulationDelay: {0}", _timeController.SimulationDelay));
            SetText(_averageLatency, string.Format("Ping: {0}", _timeController.AverageLatency));
            SetText(_interpolationTimeText, string.Format("IT: {0}", _timeController.InterpolationTime));
        }

        // PORTED_RVA: 0x95910b0
        private void SetText(TextMeshProUGUI textMeshPro, string text)
        {
            if (textMeshPro.text != text)
            {
                textMeshPro.text = text;
            }
        }

        // PORTED_RVA: 0x9591118
        public void Activate()
        {
            _ts = _period;
            _root.SetSafeActive(true);
            _isActive = true;
        }

        // PORTED_RVA: 0x9591150
        public void Deactivate()
        {
            _isActive = false;
            _root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x9591168
        public TimeStatisticDialog()
        {
        }
    }
}
