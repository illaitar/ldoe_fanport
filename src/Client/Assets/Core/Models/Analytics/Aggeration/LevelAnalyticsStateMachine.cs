// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.LevelAnalyticsStateMachine
using System.Collections.Generic;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class LevelAnalyticsStateMachine
    {
        private readonly Dictionary<string, ILocationAnalyticsAggregatorState> _states;
        private string _currentStateId;

        // PORTED_RVA: 0x5f51e70
        public LevelAnalyticsStateMachine()
        {
            _states = new Dictionary<string, ILocationAnalyticsAggregatorState>();
            _currentStateId = string.Empty;
        }

        // PORTED_RVA: 0x5f51954
        public void Init(Dictionary<string, ILocationAnalyticsAggregatorState> states)
        {
            foreach (KeyValuePair<string, ILocationAnalyticsAggregatorState> pair in states)
            {
                _states[pair.Key] = pair.Value;
            }
        }

        // PORTED_RVA: 0x5f51af8
        public void Dispose()
        {
            _currentStateId = string.Empty;
            foreach (KeyValuePair<string, ILocationAnalyticsAggregatorState> pair in _states)
            {
                pair.Value.Dispose();
            }
            _states.Clear();
        }

        // PORTED_RVA: 0x5f51cf8
        public void SetState(string stateId)
        {
            if (!string.IsNullOrEmpty(_currentStateId))
            {
                _states[_currentStateId].LeftLocation();
            }
            _currentStateId = stateId;
            _states[stateId].ArrivedToLocation();
        }
    }
}
