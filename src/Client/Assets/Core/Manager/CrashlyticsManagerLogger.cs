// PORTED_CLASS: Assets.Core.Manager.CrashlyticsManagerLogger
using System;

namespace Assets.Core.Manager
{
    public sealed class CrashlyticsManagerLogger : ICrashlyticsLogger
    {
        // PORTED_RVA: 0x57911a4
        public void Log(string message)
        {
            CrashlyticsManager.LogCustom(message);
        }

        // PORTED_RVA: 0x57911f8
        public void SetCustomKey(string key, string value)
        {
            CrashlyticsManager.SetKey(key, value);
        }

        // PORTED_RVA: 0x579125c
        public void SetUserId(string uid)
        {
            CrashlyticsManager.SetUserUid(uid);
        }

        // PORTED_RVA: 0x57912b0
        public void LogException(Exception exception)
        {
            if (!(exception is SystemException systemException))
            {
                systemException = new SystemException(exception.Message, exception);
            }

            CrashlyticsManager.LogException(systemException);
        }

        // PORTED_RVA: 0x5791388
        public CrashlyticsManagerLogger()
        {
        }
    }
}
