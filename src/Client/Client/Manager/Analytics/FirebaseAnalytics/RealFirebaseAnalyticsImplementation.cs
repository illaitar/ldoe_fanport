// PORTED_CLASS: Client.Manager.Analytics.FirebaseAnalytics.RealFirebaseAnalyticsImplementation
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Analytics;

namespace Client.Manager.Analytics.FirebaseAnalytics
{
    public class RealFirebaseAnalyticsImplementation : IFirebaseAnalyticsImplementation
    {
        // PORTED_RVA: 0x4eab998
        public void LogLvlUpEvent(int level)
        {
            Firebase.Analytics.FirebaseAnalytics.LogEvent(
                Firebase.Analytics.FirebaseAnalytics.EventLevelUp,
                new Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterCharacter, "hero"),
                new Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterLevel, level));
        }

        // PORTED_RVA: 0x4eabb28
        public void LogEvent(string name, Parameter[] parameters)
        {
            Firebase.Analytics.FirebaseAnalytics.LogEvent(name, parameters);
        }

        // PORTED_RVA: 0x4eabb90
        public void LogEvent(string name)
        {
            Firebase.Analytics.FirebaseAnalytics.LogEvent(name);
        }

        // PORTED_RVA: 0x4eabbe8
        // PORTED_RVA: 0x4eabe10
        public async Task<string> GetAnalyticsInstanceIdAsync()
        {
            return await Firebase.Analytics.FirebaseAnalytics.GetAnalyticsInstanceIdAsync();
        }

        // PORTED_RVA: 0x4eabcd4
        public void StartCollectEvents()
        {
            Firebase.Analytics.FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
        }

        // PORTED_RVA: 0x4eabd28
        public void StopCollectEvents()
        {
            Firebase.Analytics.FirebaseAnalytics.SetAnalyticsCollectionEnabled(false);
        }

        // PORTED_RVA: 0x4eabd7c
        public IEnumerable<IFirebaseAnalyticEvent> GetStoredEvents()
        {
            return Array.Empty<IFirebaseAnalyticEvent>();
        }

        // PORTED_RVA: 0x4eaa69c
        public RealFirebaseAnalyticsImplementation()
        {
        }
    }
}
