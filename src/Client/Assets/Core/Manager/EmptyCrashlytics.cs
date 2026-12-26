// PORTED_CLASS: Assets.Core.Manager.EmptyCrashlytics
using System;

namespace Assets.Core.Manager
{
    public class EmptyCrashlytics : ICrashlyticsLogger
    {
        // PORTED_RVA: 0x5791994
        public void Log(string message)
        {
        }

        // PORTED_RVA: 0x5791998
        public void SetCustomKey(string key, string value)
        {
        }

        // PORTED_RVA: 0x579199c
        public void SetUserId(string uid)
        {
        }

        // PORTED_RVA: 0x57919a0
        public void LogException(Exception exception)
        {
        }

        // PORTED_RVA: 0x578dfec
        public EmptyCrashlytics()
        {
        }
    }
}
