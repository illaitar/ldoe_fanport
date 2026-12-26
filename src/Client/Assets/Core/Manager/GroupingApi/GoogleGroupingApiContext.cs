// PORTED_CLASS: Assets.Core.Manager.GroupingApi.GoogleGroupingApiContext
using Extensions;

namespace Assets.Core.Manager.GroupingApi
{
    public class GoogleGroupingApiContext : global::Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.IGoogleGroupingApiContext
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Unity.GoogleGroupingApi.IJsonSerializer _jsonSerializer;
        private const string _googleGroupingApiDataKey = "ldoe_google_grouping_api_data";
        private const string _testConfigContentView = "google_grouping_api";
        private const string _requestGroupingApiTokenExceptionParameterId = "RequestGroupingApiTokenException";
        private const string _sendTagExceptionParameterId = "SendTagException";
        private global::Assets.Core.Manager.GroupingApi.SocialProxy.IGoogleSocialServiceProxy _googleSocialServiceProxy;
        private global::System.ValueTuple<bool, string> _accessGrantData = new global::System.ValueTuple<bool, string>(false, string.Empty);

        // PORTED_RVA: 0x586540c
        // PORTED_RVA: 0x58654b8
        public event global::System.Action SignedIntoGoogleSdk
        {
            add => _googleSocialServiceProxy.SignedIntoGoogleSdk += value;
            remove => _googleSocialServiceProxy.SignedIntoGoogleSdk -= value;
        }

        // PORTED_RVA: 0x5864f28
        public GoogleGroupingApiContext(global::Assets.Core.Manager.GameManager manager, global::Unity.GoogleGroupingApi.IJsonSerializer jsonSerializer)
        {
            _manager = manager;
            _jsonSerializer = jsonSerializer;
            _googleSocialServiceProxy = CreateGoogleSocialServiceProxy();
        }

        // PORTED_RVA: 0x5864ffc
        private global::Assets.Core.Manager.GroupingApi.SocialProxy.IGoogleSocialServiceProxy CreateGoogleSocialServiceProxy()
        {
            return new global::Assets.Core.Manager.GroupingApi.SocialProxy.GoogleSocialServiceProxy();
        }

        // PORTED_RVA: 0x5865058
        public string GetUrl()
        {
            return _manager.ConnectionInfo.GoogleGroupingAPI.Item1;
        }

        // PORTED_RVA: 0x5865080
        public float GetRetryTokenDelay()
        {
            return _manager.ConnectionInfo.GoogleGroupingAPI.Item3;
        }

        // PORTED_RVA: 0x58650a8
        public float GetRetrySendTagDelay()
        {
            return _manager.ConnectionInfo.GoogleGroupingAPI.Item4;
        }

        // PORTED_RVA: 0x58650d0
        public bool CheckToken()
        {
            if (!global::Utils.LdoePlayerPrefs.HasKey(_googleGroupingApiDataKey))
            {
                return false;
            }

            return global::Utils.LdoePlayerPrefs.GetBytes(_googleGroupingApiDataKey).Length != 0;
        }

        // PORTED_RVA: 0x5865178
        public string GetToken()
        {
            byte[] bytes = global::Utils.LdoePlayerPrefs.GetBytes(_googleGroupingApiDataKey);
            return global::System.Text.Encoding.UTF8.GetString(bytes);
        }

        // PORTED_RVA: 0x5865208
        public void SaveToken(string token)
        {
            byte[] bytes = global::System.Text.Encoding.UTF8.GetBytes(token);
            global::Utils.LdoePlayerPrefs.SetBytes(_googleGroupingApiDataKey, bytes);
        }

        // PORTED_RVA: 0x58652a4
        public void ClearToken()
        {
            global::Utils.LdoePlayerPrefs.DeleteKey(_googleGroupingApiDataKey);
            _accessGrantData = new global::System.ValueTuple<bool, string>(false, string.Empty);
        }

        // PORTED_RVA: 0x586536c
        public bool IsLoggedIntoGoogleSdk()
        {
            return _googleSocialServiceProxy.IsLoggedIntoGoogleSdk();
        }

        // PORTED_RVA: 0x5865564
        public void RequestAccessGrant()
        {
            _accessGrantData = new global::System.ValueTuple<bool, string>(false, string.Empty);
            _googleSocialServiceProxy.RequestAccessGrant(OnRequestServerSideAccess);
        }

        // PORTED_RVA: 0x58656b4
        private void OnRequestServerSideAccess(string accessGrant)
        {
            _accessGrantData = new global::System.ValueTuple<bool, string>(true, accessGrant);
        }

        // PORTED_RVA: 0x5865734
        public global::System.ValueTuple<bool, string> GetAccessGrantData()
        {
            return _accessGrantData;
        }

        // PORTED_RVA: 0x5865740
        public string GetPersona()
        {
            return _manager.Player.Uid;
        }

        // PORTED_RVA: 0x66d1150
        public string Serialize<T>(T data)
        {
            return _jsonSerializer.Serialize(data);
        }

        // PORTED_RVA: 0x66d0f60
        public T Deserialize<T>(string data)
        {
            return _jsonSerializer.Deserialize<T>(data);
        }

        // PORTED_RVA: 0x5865768
        public void Log(string text)
        {
        }

        // PORTED_RVA: 0x586576c
        public void LogError(string text, bool logException)
        {
            if (logException)
            {
                global::Assets.Core.Manager.CrashlyticsPaymentsLogsWriter.LogException(text);
                return;
            }

            global::Assets.Core.Manager.CrashlyticsPaymentsLogsWriter.Log(text);
        }

        // PORTED_RVA: 0x58657f8
        public global::Unity.GoogleGroupingApi.TestConfig GetTestConfig()
        {
            global::Assets.Core.Models.Content.ContentViews contentViews = _manager.References.ContentViews;
            if (!contentViews.ContainsKey(_testConfigContentView))
            {
                return new global::Unity.GoogleGroupingApi.TestConfig(false, false, false);
            }

            global::System.Collections.Generic.IDictionary<string, object> paramsNode = contentViews[_testConfigContentView].ParamsNode;
            bool requestTokenException = paramsNode.GetBool(_requestGroupingApiTokenExceptionParameterId, false);
            bool sendTagException = paramsNode.GetBool(_sendTagExceptionParameterId, false);
            return new global::Unity.GoogleGroupingApi.TestConfig(true, requestTokenException, sendTagException);
        }
    }
}
