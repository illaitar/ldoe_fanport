// PORTED_CLASS: Client.Manager.Analytics.FirebaseAnalytics.FirebaseAnalyticsManager
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Exceptions;
using Assets.Core.Manager;
using Firebase.Analytics;
using UnityEngine;

namespace Client.Manager.Analytics.FirebaseAnalytics
{
    public static class FirebaseAnalyticsManager
    {
        // PORTED_RVA: 0x4eab3c4
        private static readonly List<Parameter> _adImpressionParametersCache = new List<Parameter>(10);
        private static IFirebaseAnalyticsImplementation _firebaseAnalytics = new WarmingUpFirebaseAnalyticsImplementation();

        // PORTED_RVA: 0x4eaa4d0
        public static void Init(bool realFirebaseImplementation, IEnumerable<IFirebaseAnalyticEvent> storedEvents)
        {
            _firebaseAnalytics = realFirebaseImplementation
                ? (IFirebaseAnalyticsImplementation)new RealFirebaseAnalyticsImplementation()
                : new WarmingUpFirebaseAnalyticsImplementation();
            _firebaseAnalytics.StartCollectEvents();
            LogEvents(storedEvents);
        }

        // PORTED_RVA: 0x4eaa6a4
        private static void LogEvents(IEnumerable<IFirebaseAnalyticEvent> events)
        {
            foreach (IFirebaseAnalyticEvent @event in events)
            {
                if (@event is FirebaseAnalyticSimpleEvent simpleEvent)
                {
                    _firebaseAnalytics.LogEvent(simpleEvent.Name);
                }
                else if (@event is FirebaseAnalyticEventWithParameters eventWithParameters)
                {
                    _firebaseAnalytics.LogEvent(eventWithParameters.Name, eventWithParameters.Parameters);
                }
                else if (@event is FirebaseAnalyticLvlEvent lvlEvent)
                {
                    _firebaseAnalytics.LogLvlUpEvent(lvlEvent.Level);
                }
            }
        }

        // PORTED_RVA: 0x4eaabbc
        public static void LogEvent(string eventName)
        {
            _firebaseAnalytics.LogEvent(eventName);
        }

        // PORTED_RVA: 0x4eaac90
        // PORTED_RVA: 0x4eab498
        public static async Task<string> GetAnalyticsInstanceIdAsync()
        {
            string instanceAppId = "undefined";
            try
            {
                instanceAppId = await _firebaseAnalytics.GetAnalyticsInstanceIdAsync();
            }
            catch (Exception ex)
            {
                CrashlyticsManager.LogFirstException(new FirstCustomException(ex.Message, ex.StackTrace));
            }
            return instanceAppId;
        }

        // PORTED_RVA: 0x4eaad7c
        public static void LogLvlUpEvent(int level)
        {
            _firebaseAnalytics.LogLvlUpEvent(level);
        }

        // PORTED_RVA: 0x4eaae4c
        public static void SendImpressionEvent(ImpressionAnalyticsEventData impressionData)
        {
            _adImpressionParametersCache.Clear();
            _adImpressionParametersCache.TryAddStringParameter("ad_platform", "AppLovin");
            _adImpressionParametersCache.TryAddStringParameter("ad_source", impressionData.AdNetwork);
            _adImpressionParametersCache.TryAddStringParameter("ad_unit_name", impressionData.AdUnit);
            _adImpressionParametersCache.TryAddStringParameter("ad_format", impressionData.Placement);
            _adImpressionParametersCache.TryAddStringParameter("currency", impressionData.RevenueCurrency);
            _adImpressionParametersCache.TryAddDoubleParameter("value", impressionData.Revenue);
            _firebaseAnalytics.LogEvent("ad_impression", _adImpressionParametersCache.ToArray());
        }

        // PORTED_RVA: 0x4eab10c
        private static void TryAddStringParameter(this IList<Parameter> parameters, string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                parameters.Add(new Parameter(key, value));
            }
        }

        // PORTED_RVA: 0x4eab210
        private static void TryAddDoubleParameter(this IList<Parameter> parameters, string key, double? nullable)
        {
            if (nullable.HasValue)
            {
                parameters.Add(new Parameter(key, nullable.Value));
            }
        }

        // PORTED_RVA: 0x4eab344
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _firebaseAnalytics = new WarmingUpFirebaseAnalyticsImplementation();
        }
    }
}
