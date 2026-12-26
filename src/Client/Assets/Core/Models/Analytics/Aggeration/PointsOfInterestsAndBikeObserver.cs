// PORTED_CLASS: Assets.Core.Models.Analytics.Aggeration.PointsOfInterestsAndBikeObserver
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.Analytics.Aggeration
{
    public class PointsOfInterestsAndBikeObserver : ILocationAggregationAnalyticsObserver
    {
        private const string InactiveState = "Inactive";
        private const string ActiveState = "Active";
        private readonly LevelAnalyticsStateMachine _stateMachine;

        // PORTED_RVA: 0x5f52f9c
        public PointsOfInterestsAndBikeObserver(GameManager manager)
        {
            _stateMachine = new LevelAnalyticsStateMachine();
            Dictionary<string, ILocationAnalyticsAggregatorState> states = new Dictionary<string, ILocationAnalyticsAggregatorState>();
            states.Add(InactiveState, new EmptyLocationAnalyticsAggregatorState());
            states.Add(ActiveState, new PointsOfInterestsAndBikeListenerState(manager));
            _stateMachine.Init(states);
            _stateMachine.SetState(InactiveState);
        }

        // PORTED_RVA: 0x5f5314c
        public void ArrivedToLocation()
        {
            _stateMachine.SetState(ActiveState);
        }

        // PORTED_RVA: 0x5f5319c
        public void LeftLocation()
        {
            _stateMachine.SetState(InactiveState);
        }

        // PORTED_RVA: 0x5f531ec
        public void Dispose()
        {
            _stateMachine.Dispose();
        }
    }
}
