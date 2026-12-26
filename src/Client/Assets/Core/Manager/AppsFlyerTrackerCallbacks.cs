// PORTED_CLASS: Assets.Core.Manager.AppsFlyerTrackerCallbacks
using System;
using System.Collections.Generic;
using System.Diagnostics;
using AppsFlyerSDK;
using Extensions;
using fastJSON;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Manager
{
    public sealed class AppsFlyerTrackerCallbacks : MonoBehaviour, IAppsFlyerConversionData
    {
        private const string _ldoeDeeplinkScheme = "ldoe";

        private DeepLinksCollection _collection = new DeepLinksCollection();

        // PORTED_RVA: 0x578c4b4
        // PORTED_RVA: 0x578c550
        public event Action OnChanged;

        // PORTED_RVA: 0x578c5ec
        public DeepLinksCollection Collection => _collection;

        // PORTED_RVA: 0x578cdc8
        public AppsFlyerTrackerCallbacks()
        {
        }

        // PORTED_RVA: 0x578c5f4
        private void Start()
        {
            _collection.Clear();
        }

        // PORTED_RVA: 0x578c658
        [UsedImplicitly]
        public void onConversionDataSuccess(string conversionData)
        {
            didReceiveConversionData(conversionData);
        }

        // PORTED_RVA: 0x578c83c
        [UsedImplicitly]
        public void onConversionDataFail(string error)
        {
        }

        // PORTED_RVA: 0x578c65c
        private void didReceiveConversionData(string conversionData)
        {
            Dictionary<string, object> data = ParseRawParametersString(conversionData);
            string mediaSource = data.GetString("media_source", "");
            string campaign = data.GetString("campaign", "");
            string adgroup = data.GetString("adgroup", "");

            GameManager.Instance.AnalyticsManager.SendSegment(campaign, adgroup, mediaSource);

            (bool hasDeeplink, string deeplink) = GetDeeplink(data);
            if (hasDeeplink)
            {
                _collection.Add(deeplink);
            }

            string adset = data.GetString("adset", "");
            if (!string.IsNullOrEmpty(adset))
            {
                _collection.Add(adset);
            }

            if (_collection.Count >= 1)
            {
                CallOnChanged();
            }
        }

        // PORTED_RVA: 0x578cd60
        [UsedImplicitly]
        public void didReceiveConversionDataWithError(string error)
        {
        }

        // PORTED_RVA: 0x578cd64
        [UsedImplicitly]
        public void didFinishValidateReceipt(string validateResult)
        {
        }

        // PORTED_RVA: 0x578cd68
        [UsedImplicitly]
        public void didFinishValidateReceiptWithError(string error)
        {
        }

        // PORTED_RVA: 0x578c840
        private Dictionary<string, object> ParseRawParametersString(string rawData)
        {
            return (Dictionary<string, object>)JSON.Parse(rawData);
        }

        // PORTED_RVA: 0x578c964
        private (bool, string) GetDeeplink(Dictionary<string, object> data)
        {
            string host = data.GetString("host", "");
            string scheme = data.GetString("scheme", "");
            if (scheme == _ldoeDeeplinkScheme && !string.IsNullOrEmpty(host))
            {
                return (true, host);
            }

            string afDp = data.GetString("af_dp", "");
            if (!string.IsNullOrEmpty(afDp))
            {
                Uri uri = new Uri(afDp.Replace("\\", ""));
                if (uri.Scheme == _ldoeDeeplinkScheme && !string.IsNullOrEmpty(uri.Host))
                {
                    return (true, uri.Host);
                }
            }

            return (false, string.Empty);
        }

        // PORTED_RVA: 0x578cd6c
        [UsedImplicitly]
        public void onAppOpenAttribution(string validateResult)
        {
            Dictionary<string, object> data = ParseRawParametersString(validateResult);
            (bool hasDeeplink, string deeplink) = GetDeeplink(data);
            if (hasDeeplink)
            {
                _collection.Add(deeplink);
            }

            CallOnChanged();
        }

        // PORTED_RVA: 0x578cd44
        private void CallOnChanged()
        {
            OnChanged?.Invoke();
        }

        // PORTED_RVA: 0x578cdb8
        [UsedImplicitly]
        public void onAppOpenAttributionFailure(string error)
        {
        }

        // PORTED_RVA: 0x578cdbc
        [UsedImplicitly]
        public void onInviteLinkGenerated(string link)
        {
        }

        // PORTED_RVA: 0x578cdc0
        [Conditional("LDOE_LOGS")]
        private void Log(string text)
        {
        }

        // PORTED_RVA: 0x578cdc4
        [Conditional("LDOE_LOGS")]
        private void LogError(string text)
        {
        }
    }
}
