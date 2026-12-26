using System;
using Firebase.Crashlytics;

namespace Assets.Core.Manager
{
    public class RealCrashlytics : ICrashlyticsLogger
    {
        public void Log(string message)
        {
            Crashlytics.Log(message);
        }

        public void SetCustomKey(string key, string value)
        {
            Crashlytics.SetCustomKey(key, value);
        }

        public void SetUserId(string uid)
        {
            Crashlytics.SetUserId(uid);
        }

        public void LogException(Exception exception)
        {
            Crashlytics.LogException(exception);
        }

        public RealCrashlytics()
        {
        }
    }
}
