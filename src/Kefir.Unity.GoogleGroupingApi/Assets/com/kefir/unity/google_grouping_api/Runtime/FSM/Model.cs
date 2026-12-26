// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.Model
using System;
using System.Collections.Generic;
using System.Net.Http;
using Unity.GoogleGroupingApi;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    public class Model
    {
        private string _groupingApiTokenCached;
        private readonly GoogleGroupingApiClient _client;

        // PORTED_RVA: 0x8c52570
        private IGoogleGroupingApiContext _context { get; }

        // PORTED_RVA: 0x8c52578
        // PORTED_RVA: 0x8c52580
        internal bool GroupingApiTokenRequestIsFinished { get; private set; }

        // PORTED_RVA: 0x8c52588
        internal TagsCollection TagsCollection { get; }

        // PORTED_RVA: 0x8c5324c
        // PORTED_RVA: 0x8c532f4
        public event Action SignedIntoGoogleSdk
        {
            add => _context.SignedIntoGoogleSdk += value;
            remove => _context.SignedIntoGoogleSdk -= value;
        }

        // PORTED_RVA: 0x8c52590
        public Model(IGoogleGroupingApiContext context)
        {
            _context = context;
            TagsCollection = new TagsCollection();
            _client = new GoogleGroupingApiClient(_context.GetUrl(), _context.GetTestConfig());
        }

        // PORTED_RVA: 0x8c52148
        public bool CheckToken()
        {
            return _context.CheckToken();
        }

        // PORTED_RVA: 0x8c52880
        public string GetGroupingApiToken()
        {
            if (string.IsNullOrEmpty(_groupingApiTokenCached))
            {
                _groupingApiTokenCached = _context.GetToken();
                Log("GetGroupingApiToken set _groupingApiTokenCached: '" + _groupingApiTokenCached + "'");
            }

            return _groupingApiTokenCached;
        }

        // PORTED_RVA: 0x8c52a44
        private void SaveToken(string token)
        {
            Log("SaveToken token: '" + token + "'");
            _context.SaveToken(token);
        }

        // PORTED_RVA: 0x8c52418
        public void ClearToken()
        {
            Log("ClearToken");
            _groupingApiTokenCached = string.Empty;
            _context.ClearToken();
            GroupingApiTokenRequestIsFinished = false;
        }

        // PORTED_RVA: 0x8c52b40
        public void RequestAccessGrant()
        {
            _context.RequestAccessGrant();
        }

        // PORTED_RVA: 0x8c52be4
        public (bool, string) GetAccessGrantData()
        {
            return _context.GetAccessGrantData();
        }

        // PORTED_RVA: 0x8c52c88
        // PORTED_RVA: 0x8c535a4
        // PORTED_RVA: 0x8c53c44
        public async void RequestGroupingApiToken(string accessGrant, string persona)
        {
            try
            {
                Log("RequestGroupingApiToken Start, accessGrant: '" + accessGrant + "', persona: '" + persona + "'");
                GroupingApiTokenResponse result = await _client.RequestGroupingApiToken(accessGrant, persona);
                Log("RequestGroupingApiToken result: '" + result.Body + "'");
                if (!result.Success)
                {
                    Log(string.Format("RequestGroupingApiToken rejected with status {0}: '{1}'", result.StatusCode, result.Body));
                }
                else if (TryReadToken(result.Body, out string token))
                {
                    SaveToken(token);
                }
                else
                {
                    LogError("RequestGroupingApiToken response carries no token: '" + result.Body + "'", false);
                }
            }
            catch (Exception ex)
            {
                LogError("RequestGroupingApiToken HANDLED exception: '" + ex + "'", true);
            }

            GroupingApiTokenRequestIsFinished = true;
        }

        // PORTED_RVA: 0x8c52d60
        private bool TryReadToken(string response, out string token)
        {
            IDictionary<string, object> dict = _context.Deserialize<IDictionary<string, object>>(response);
            if (dict.TryGetValue("token", out object value))
            {
                token = value?.ToString();
                return !string.IsNullOrEmpty(token);
            }

            token = null;
            return false;
        }

        // PORTED_RVA: 0x8c52f28
        public string GetPersona()
        {
            return _context.GetPersona();
        }

        // PORTED_RVA: 0x8c52fcc
        public void EnqueueTag(string data)
        {
            Log("EnqueueTag data: " + data);
            TagsCollection.Enqueue(data);
        }

        // PORTED_RVA: 0x8c530e4
        // PORTED_RVA: 0x8c53c50
        // PORTED_RVA: 0x8c54384
        public async void SendTag(TagItem item)
        {
            string groupingApiToken = GetGroupingApiToken();
            Log(string.Format("SendTag Start, item: {0}, groupingApiToken: '{1}'", item, groupingApiToken));
            try
            {
                HttpResponseMessage response = await _client.SendTag(item.Data, groupingApiToken);
                item.ResponseStatusCode = response.StatusCode;
                Log(string.Format("SendTag Finished, StatusCode: '{0}', item: '{1}'", response.StatusCode, item));
                if (response.IsSuccessStatusCode)
                {
                    item.State = TagState.Success;
                    Log(string.Format("SendTag success, item: '{0}'", item));
                }
                else
                {
                    item.State = TagState.Failed;
                    string content = await response.Content.ReadAsStringAsync();
                    Log(string.Format("SendTag failed: {0}, item: '{1}'", content, item));
                }
            }
            catch (Exception ex)
            {
                item.State = TagState.Failed;
                LogError("SendTag HANDLED exception: " + ex, true);
            }
        }

        // PORTED_RVA: 0x8c531a8
        public bool IsLoggedIntoGoogleSdk()
        {
            return _context.IsLoggedIntoGoogleSdk();
        }

        // PORTED_RVA: 0x8c533a0
        public float GetRetryTokenDelay()
        {
            return _context.GetRetryTokenDelay();
        }

        // PORTED_RVA: 0x8c53444
        public float GetRetrySendTagDelay()
        {
            return _context.GetRetrySendTagDelay();
        }

        // PORTED_RVA: 0x8c52998
        public void Log(string text)
        {
            _context.Log(text);
        }

        // PORTED_RVA: 0x8c534e8
        public void LogError(string text, bool logException)
        {
            _context.LogError(text, logException);
        }
    }
}
