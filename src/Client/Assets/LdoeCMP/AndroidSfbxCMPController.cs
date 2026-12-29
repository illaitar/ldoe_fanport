// PORTED_CLASS: Assets.LdoeCMP.AndroidSfbxCMPController
using System;
using System.Collections;
using Assets.Core.Manager;
using SFBX.AppConsent;
using UnityEngine;

namespace Assets.LdoeCMP
{
    internal sealed class AndroidSfbxCMPController : BaseSfbxCMPController, ISDKCallbackListener, ISDKPresentNoticeListener
    {
        private enum SfbxRequestStateEnum
        {
            InProcess = 0,
            Success = 1,
            Fail = 2,
        }

        private (SfbxRequestStateEnum, AndroidJavaObject) _initACNoticeResponse;
        private (SfbxRequestStateEnum, AndroidJavaObject) _consentGivenResponse;
        private Coroutine _initializationProcessCoroutineInstance;
        private const float InitializationTimeoutSeconds = 5f;

        // PORTED_RVA: 0x53cd674
        public AndroidSfbxCMPController(GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x53cd7ac
        protected override void OnActivate()
        {
            if (Application.platform != RuntimePlatform.Android)
            {
                _initACNoticeResponse = (SfbxRequestStateEnum.Fail, null);
                _consentGivenResponse = (SfbxRequestStateEnum.Fail, null);
                ManageAdsSdkConsent(false);
                CompleteInitialAwaiter(false);
                return;
            }
            _initACNoticeResponse = (SfbxRequestStateEnum.InProcess, null);
            _consentGivenResponse = (SfbxRequestStateEnum.InProcess, null);
            ACNotice.SetNoticeCallback(this);
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    currentActivity.Call("runOnUiThread", new AndroidJavaRunnable(InitializeAppConsent));
                }
            }
            catch (Exception)
            {
                _initACNoticeResponse = (SfbxRequestStateEnum.Fail, null);
            }

            _initializationProcessCoroutineInstance = _manager.StartCoroutine(InitializationProcessInMainThreadCoroutine());
        }

        // PORTED_RVA: 0x53cdce0
        private void InitializeAppConsent()
        {
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaObject context = currentActivity.Call<AndroidJavaObject>("getApplicationContext"))
                using (AndroidJavaClass appInitializerClass = new AndroidJavaClass("androidx.startup.AppInitializer"))
                using (AndroidJavaObject appInitializer = appInitializerClass.CallStatic<AndroidJavaObject>("getInstance", context))
                using (AndroidJavaClass consentInitializerClass = new AndroidJavaClass("com.sfbx.appconsentv3.startup.AppConsentInitializer"))
                using (appInitializer.Call<AndroidJavaObject>("initializeComponent", consentInitializerClass))
                {
                    _bridge.InitACNotice();
                }
            }
            catch (Exception)
            {
                _initACNoticeResponse = (SfbxRequestStateEnum.Fail, null);
            }
        }

        // PORTED_RVA: 0x53cdc74
        // PORTED_RVA: 0x53ce8ac
        private IEnumerator InitializationProcessInMainThreadCoroutine()
        {
            float startTime = Time.realtimeSinceStartup;
            while (_initACNoticeResponse.Item1 == SfbxRequestStateEnum.InProcess)
            {
                if (Time.realtimeSinceStartup - startTime >= InitializationTimeoutSeconds)
                {
                    ManageAdsSdkConsent(false);
                    CompleteInitialAwaiter(false);
                    yield break;
                }
                yield return null;
            }

            if (_initACNoticeResponse.Item1 == SfbxRequestStateEnum.Fail)
            {
                ManageAdsSdkConsent(false);
                CompleteInitialAwaiter(false);
                yield break;
            }

            if (_initACNoticeResponse.Item1 == SfbxRequestStateEnum.Success)
            {
                if (!_bridge.IsSubjectToGDPR())
                {
                    ManageAdsSdkConsent(_bridge.ConsentGiven());
                    CompleteInitialAwaiter(true);
                    yield break;
                }

                _bridge.SetPresentNoticeListener(this);
                if (!_bridge.ShowNotice())
                {
                    _bridge.RemovePresentNoticeListener();
                    ManageAdsSdkConsent(_bridge.ConsentGiven());
                    CompleteInitialAwaiter(true);
                    yield break;
                }

                SendConsentWindowShowAnalytics();
            }

            while (_consentGivenResponse.Item1 == SfbxRequestStateEnum.InProcess)
            {
                yield return null;
            }

            _bridge.RemovePresentNoticeListener();
            if (_consentGivenResponse.Item1 == SfbxRequestStateEnum.Success)
            {
                ManageAdsSdkConsent(_bridge.ConsentGiven());
                CompleteInitialAwaiter(true);
            }
            else if (_consentGivenResponse.Item1 == SfbxRequestStateEnum.Fail)
            {
                ManageAdsSdkConsent(false);
                CompleteInitialAwaiter(false);
            }
        }

        // PORTED_RVA: 0x53ce660
        public void OnReadyOnSuccess()
        {
            _initACNoticeResponse = (SfbxRequestStateEnum.Success, null);
        }

        // PORTED_RVA: 0x53ce6d4
        public void OnReadyOnError(AndroidJavaObject error)
        {
            _initACNoticeResponse = (SfbxRequestStateEnum.Fail, error);
        }

        // PORTED_RVA: 0x53ce754
        public void OnConsentGiven()
        {
            _consentGivenResponse = (SfbxRequestStateEnum.Success, null);
        }

        // PORTED_RVA: 0x53ce7c8
        public void OnConsentGivenError(AndroidJavaObject err)
        {
            _consentGivenResponse = (SfbxRequestStateEnum.Fail, err);
        }

        // PORTED_RVA: 0x53ce848
        protected override void OnDeactivate()
        {
            _bridge.RemovePresentNoticeListener();
            if (_initializationProcessCoroutineInstance != null)
            {
                _manager.StopCoroutine(_initializationProcessCoroutineInstance);
                _initializationProcessCoroutineInstance = null;
            }
        }
    }
}
