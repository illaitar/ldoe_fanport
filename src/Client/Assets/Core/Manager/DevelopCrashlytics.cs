// PORTED_CLASS: Assets.Core.Manager.DevelopCrashlytics
using System;

namespace Assets.Core.Manager
{
    public class DevelopCrashlytics : ICrashlyticsLogger
    {
        // PORTED_RVA: 0x57917f0
        public void Log(string message)
        {
            PrintLog(message);
        }

        // PORTED_RVA: 0x57917f4
        private void PrintLog(string logMessage)
        {
        }

        // PORTED_RVA: 0x57917f8
        public void SetCustomKey(string key, string value)
        {
            PrintLog("[SetCustomKey] key='" + key + "' value='" + value + "'");
        }

        // PORTED_RVA: 0x579193c
        public void SetUserId(string uid)
        {
            PrintLog("[SetUserId] " + uid);
        }

        // PORTED_RVA: 0x5791988
        public void LogException(Exception exception)
        {
        }

        // PORTED_RVA: 0x579198c
        public DevelopCrashlytics()
        {
        }
    }
}
