// PORTED_CLASS: LdoeClient.Models.BattlePass.BattlePassTimelineModel
using System;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields.Base;
using Models.Model.BattlePass;

namespace LdoeClient.Models.BattlePass
{
    public class BattlePassTimelineModel : IBattlePassTimelineModel
    {
        private readonly IField<long> _startTs;
        private readonly IBattlePassDescription _description;
        private readonly ITimers _timers;
        private IDisposable _currentTimer;
        private SeasonState _currentState;

        // PORTED_RVA: 0x89fa740
        public event Action SeasonStateChanged;

        // PORTED_RVA: 0x89faef4
        public SeasonState State => _currentState;

        // PORTED_RVA: 0x89fa878
        public BattlePassTimelineModel(IField<long> startTs, IBattlePassDescription description, ITimers timers)
        {
            _startTs = startTs;
            _description = description;
            _timers = timers;
        }

        // PORTED_RVA: 0x89fa8d8
        private ValueTuple<SeasonState, long> GetCurrentState()
        {
            long now = _timers.Now;
            if (now < _description.StartTs)
            {
                return (SeasonState.Upcoming, _description.StartTs);
            }
            if (now < _description.EndTs)
            {
                return (SeasonState.Ongoing, _description.EndTs);
            }
            if (now < _description.RewardingEndTs)
            {
                return (SeasonState.Rewarding, _description.RewardingEndTs);
            }
            return (SeasonState.Over, -1L);
        }

        // PORTED_RVA: 0x89fac88
        private void UpdateTimer()
        {
            Stop();
            (SeasonState state, long nextTs) = GetCurrentState();
            if (_timers.Now < nextTs)
            {
                _currentTimer = _timers.StartTimer(nextTs, UpdateTimer);
            }
            _currentState = state;
            SeasonStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x89faef0
        private void OnStartTsChanged(string entityId, long oldValue, long newValue)
        {
            UpdateTimer();
        }

        // PORTED_RVA: 0x89fae48
        private void Stop()
        {
            _currentTimer?.Dispose();
        }

        // PORTED_RVA: 0x89faefc
        public void AddListeners()
        {
            UpdateTimer();
            _startTs.ValueChanged += OnStartTsChanged;
        }

        // PORTED_RVA: 0x89faff4
        public void RemoveListeners()
        {
            _startTs.ValueChanged -= OnStartTsChanged;
            Stop();
        }
    }
}
