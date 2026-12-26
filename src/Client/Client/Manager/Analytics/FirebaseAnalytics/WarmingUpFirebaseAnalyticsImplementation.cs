// PORTED_CLASS: Client.Manager.Analytics.FirebaseAnalytics.WarmingUpFirebaseAnalyticsImplementation
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Analytics;

namespace Client.Manager.Analytics.FirebaseAnalytics
{
    public class WarmingUpFirebaseAnalyticsImplementation : IFirebaseAnalyticsImplementation
    {
        private readonly List<IFirebaseAnalyticEvent> _parameters = new List<IFirebaseAnalyticEvent>();
        private bool _collectEvents;

        // PORTED_RVA: 0x4eac104
        public IEnumerable<IFirebaseAnalyticEvent> GetStoredEvents()
        {
            return _parameters;
        }

        // PORTED_RVA: 0x4eac10c
        public void LogLvlUpEvent(int level)
        {
            LogEvent(new FirebaseAnalyticLvlEvent { Level = level });
        }

        // PORTED_RVA: 0x4eac234
        public void LogEvent(string name, Parameter[] parameters)
        {
            LogEvent(new FirebaseAnalyticEventWithParameters { Name = name, Parameters = parameters });
        }

        // PORTED_RVA: 0x4eac2d0
        public void LogEvent(string name)
        {
            LogEvent(new FirebaseAnalyticSimpleEvent { Name = name });
        }

        // PORTED_RVA: 0x4eac174
        private void LogEvent(IFirebaseAnalyticEvent @event)
        {
            if (_collectEvents)
            {
                _parameters.Add(@event);
            }
        }

        // PORTED_RVA: 0x4eac354
        public Task<string> GetAnalyticsInstanceIdAsync()
        {
            return Task.FromResult("undefined");
        }

        // PORTED_RVA: 0x4eac3d0
        public void StartCollectEvents()
        {
            _collectEvents = true;
        }

        // PORTED_RVA: 0x4eac3dc
        public void StopCollectEvents()
        {
            _collectEvents = false;
        }

        // PORTED_RVA: 0x4eaa614
        public WarmingUpFirebaseAnalyticsImplementation()
        {
        }
    }
}
