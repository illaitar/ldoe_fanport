// PORTED_CLASS: Unity.SB2420Texas.Google.GoogleImplementer
using UnityEngine;

namespace Unity.SB2420Texas.Google
{
    public class GoogleImplementer : IPlatformImplementer
    {
        private AndroidJavaObject _nativeImplementer;

        // PORTED_RVA: 0x8c5a4d8
        public GoogleImplementer()
        {
            AndroidJavaObject applicationContext = GetApplicationContext();
            _nativeImplementer = new AndroidJavaObject("unity.sb2420texas.NativeGoogleImplementer", applicationContext);
        }

        // PORTED_RVA: 0x8c5c100
        public void RequestConsent()
        {
            Reset();
            _nativeImplementer.Call("requestProductionConsent", GetActivity());
        }

        // PORTED_RVA: 0x8c5c33c
        public RequestStateEnum GetRequestState()
        {
            return (RequestStateEnum)_nativeImplementer.Call<int>("getRequestState");
        }

        // PORTED_RVA: 0x8c5c414
        public IConsentData GetConsentData()
        {
            var userStatus = (GoogleConsentStatusEnum)_nativeImplementer.Call<int>("getConsentStatus");
            int ageLower = _nativeImplementer.Call<int>("getAgeLower");
            int ageUpper = _nativeImplementer.Call<int>("getAgeUpper");
            long mostRecentApprovalDate = _nativeImplementer.Call<long>("getMostRecentApprovalDate");
            string installId = _nativeImplementer.Call<string>("getInstallID");
            var errorCode = (GoogleErrorCodeEnum)_nativeImplementer.Call<int>("getErrorCode");
            var customRequestError = (GoogleCustomRequestErrorEnum)_nativeImplementer.Call<int>("getCustomRequestError");
            return new GoogleConsentData(userStatus, ageLower, ageUpper, mostRecentApprovalDate, installId, errorCode, customRequestError);
        }

        // PORTED_RVA: 0x8c5c8bc
        public void RequestTestConsent(IConsentData data)
        {
            Log("RequestTestConsent start");
            Reset();
            var googleData = (GoogleConsentData)data;
            if (googleData.ErrorCode == GoogleErrorCodeEnum.API_NOT_AVAILABLE
                || googleData.ErrorCode == GoogleErrorCodeEnum.PLAY_STORE_NOT_FOUND
                || googleData.ErrorCode == GoogleErrorCodeEnum.NETWORK_ERROR
                || googleData.ErrorCode == GoogleErrorCodeEnum.PLAY_SERVICES_NOT_FOUND
                || googleData.ErrorCode == GoogleErrorCodeEnum.CANNOT_BIND_TO_SERVICE
                || googleData.ErrorCode == GoogleErrorCodeEnum.PLAY_STORE_VERSION_OUTDATED
                || googleData.ErrorCode == GoogleErrorCodeEnum.PLAY_SERVICES_VERSION_OUTDATED
                || googleData.ErrorCode == GoogleErrorCodeEnum.CLIENT_TRANSIENT_ERROR
                || googleData.ErrorCode == GoogleErrorCodeEnum.APP_NOT_OWNED
                || googleData.ErrorCode == GoogleErrorCodeEnum.INTERNAL_ERROR)
            {
                Log(string.Format("RequestTestConsent requestTestErrorCodeConsent, googleData: {0}", googleData));
                _nativeImplementer.Call("requestTestErrorCodeConsent", GetActivity(), (int)googleData.ErrorCode);
            }
            else
            {
                Log(string.Format("RequestTestConsent requestTestConsent, googleData: {0}", googleData));
                _nativeImplementer.Call(
                    "requestTestConsent",
                    GetActivity(),
                    (int)googleData.UserStatus,
                    googleData.AgeLower,
                    googleData.AgeUpper,
                    googleData.MostRecentApprovalDate);
            }
        }

        // PORTED_RVA: 0x8c5c1d4
        private void Reset()
        {
            _nativeImplementer.Call("reset");
        }

        // PORTED_RVA: 0x8c5c298
        private AndroidJavaObject GetActivity()
        {
            var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            return unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        }

        // PORTED_RVA: 0x8c5c028
        private AndroidJavaObject GetApplicationContext()
        {
            return GetActivity().Call<AndroidJavaObject>("getApplicationContext");
        }

        // PORTED_RVA: 0x8c5cc7c
        private void Log(string text)
        {
            Debug.Log("[SB2420Texas] GoogleImplementer, " + text);
        }
    }
}
