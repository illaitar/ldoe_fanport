// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.IGoogleGroupingApiContext
using System;
using Unity.GoogleGroupingApi;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    public interface IGoogleGroupingApiContext
    {
        event Action SignedIntoGoogleSdk;
        bool CheckToken();
        void ClearToken();
        T Deserialize<T>(string data);
        (bool, string) GetAccessGrantData();
        string GetPersona();
        float GetRetrySendTagDelay();
        float GetRetryTokenDelay();
        TestConfig GetTestConfig();
        string GetToken();
        string GetUrl();
        bool IsLoggedIntoGoogleSdk();
        void Log(string text);
        void LogError(string text, bool logException);
        void RequestAccessGrant();
        void SaveToken(string token);
    }
}
