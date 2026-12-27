using UnityEngine;

namespace Assets.Core.Manager
{
    public sealed class AndroidScreenOrientationController
    {
        private const float PolicyRefreshInterval = 0.5f;
        private int _width;
        private int _height;
        private ScreenOrientation _orientation;
        private bool? _portraitAllowed;
        private bool _errorLogged;
        private float _nextPolicyRefreshTime;

        public void Update()
        {
            if (_width == Screen.width && _height == Screen.height && _orientation == Screen.orientation && Time.unscaledTime < _nextPolicyRefreshTime)
            {
                return;
            }
            Refresh(false);
        }

        public void Refresh(bool force = true)
        {
            _width = Screen.width;
            _height = Screen.height;
            _orientation = Screen.orientation;
            _nextPolicyRefreshTime = Time.unscaledTime + PolicyRefreshInterval;

            if (Application.platform != RuntimePlatform.Android)
            {
                return;
            }

            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    if (activity == null)
                    {
                        return;
                    }

                    bool isPortraitAllowed = activity.Call<bool>("isPortraitAllowed");
                    if (force
                        || !_portraitAllowed.HasValue
                        || _portraitAllowed.Value != isPortraitAllowed
                        || !Screen.autorotateToLandscapeLeft
                        || !Screen.autorotateToLandscapeRight
                        || Screen.autorotateToPortrait != isPortraitAllowed
                        || Screen.autorotateToPortraitUpsideDown != isPortraitAllowed)
                    {
                        Screen.autorotateToLandscapeLeft = true;
                        Screen.autorotateToLandscapeRight = true;
                        Screen.autorotateToPortrait = isPortraitAllowed;
                        Screen.autorotateToPortraitUpsideDown = isPortraitAllowed;
                        Screen.orientation = ScreenOrientation.AutoRotation;
                        activity.Call("restoreAutoRotation", isPortraitAllowed);
                        _portraitAllowed = isPortraitAllowed;
                        _orientation = Screen.orientation;
                    }
                }
            }
            catch (AndroidJavaException exception)
            {
                LogExceptionOnce(exception);
            }
        }

        private void LogExceptionOnce(AndroidJavaException exception)
        {
            if (!_errorLogged)
            {
                Debug.LogException(exception);
                _errorLogged = true;
            }
        }

        public AndroidScreenOrientationController()
        {
        }
    }
}
