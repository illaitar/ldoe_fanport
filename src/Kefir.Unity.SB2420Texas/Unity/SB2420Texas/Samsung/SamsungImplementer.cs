// PORTED_CLASS: Unity.SB2420Texas.Samsung.SamsungImplementer
using UnityEngine;

namespace Unity.SB2420Texas.Samsung
{
    public class SamsungImplementer : IPlatformImplementer
    {
        private readonly AndroidJavaObject _nativeImplementer;

        // PORTED_RVA: 0x8c5a6e4
        public SamsungImplementer()
        {
            AndroidJavaObject applicationContext = GetApplicationContext();
            _nativeImplementer = new AndroidJavaObject("unity.sb2420texas.NativeSamsungImplementer", applicationContext);
        }

        // PORTED_RVA: 0x8c5b338
        public void RequestConsent()
        {
            Log("RequestConsent start");
            _nativeImplementer.Call("getAgeSignalResult");
        }

        // PORTED_RVA: 0x8c5b4ac
        public RequestStateEnum GetRequestState()
        {
            return (RequestStateEnum)_nativeImplementer.Call<int>("getRequestState");
        }

        // PORTED_RVA: 0x8c5b584
        public IConsentData GetConsentData()
        {
            string userStatus = _nativeImplementer.Call<string>("getUserStatus");
            string ageLower = _nativeImplementer.Call<string>("getAgeLower");
            string ageUpper = _nativeImplementer.Call<string>("getAgeUpper");
            string approvalDate = _nativeImplementer.Call<string>("getApprovalDate");
            string installId = _nativeImplementer.Call<string>("getInstallID");
            string resultMessage = _nativeImplementer.Call<string>("getResultMessage");
            var customRequestError = (SamsungCustomRequestErrorEnum)_nativeImplementer.Call<int>("getCustomRequestError");
            Log("GetConsentData consentStatus: " + userStatus);
            var data = new SamsungConsentData(userStatus, ageLower, ageUpper, approvalDate, installId, resultMessage, customRequestError);
            Log(string.Format("GetConsentData data: {0}", data));
            return data;
        }

        // PORTED_RVA: 0x8c5ba70
        public void RequestTestConsent(IConsentData data)
        {
            Log("RequestTestConsent start");
            _nativeImplementer.Call("getAgeSignalResult");
        }

        // PORTED_RVA: 0x8c5b1e8
        private AndroidJavaObject GetApplicationContext()
        {
            var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
            return currentActivity.Call<AndroidJavaObject>("getApplicationContext");
        }

        // PORTED_RVA: 0x8c5b420
        private void Log(string text)
        {
            Debug.Log("SB2420texas SamsungImplementer: " + text);
        }
    }
}
