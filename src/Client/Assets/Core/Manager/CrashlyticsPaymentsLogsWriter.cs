// PORTED_CLASS: Assets.Core.Manager.CrashlyticsPaymentsLogsWriter
using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using Assets.Core.Exceptions;
using UnityEngine;

namespace Assets.Core.Manager
{
    public static class CrashlyticsPaymentsLogsWriter
    {
        // PORTED_RVA: 0x5791774
        private static readonly StringBuilder _stacktraceStringBuilder = new StringBuilder();

        // PORTED_RVA: 0x5791390
        public static void Log(string log)
        {
            _stacktraceStringBuilder.AppendLine("[" + GetFormattedUtc3Time() + "] " + log);
            CrashlyticsManager.LogCustom(log);
        }

        // PORTED_RVA: 0x5791588
        public static void LogException(string message, string stackTrace = null)
        {
            string fullMessage = "[Payments] " + message + " " + _stacktraceStringBuilder;
            if (stackTrace == null)
            {
                stackTrace = new StackTrace().ToString();
            }

            CrashlyticsManager.LogException(new FirstCustomException(fullMessage, stackTrace));
            _stacktraceStringBuilder.Clear();
        }

        // PORTED_RVA: 0x579147c
        private static string GetFormattedUtc3Time()
        {
            TimeSpan offset = TimeSpan.FromHours(3.0);
            return DateTimeOffset.UtcNow.ToOffset(offset).ToString("MMM d, yyyy, HH:mm:ss.fff", CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x5791710
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _stacktraceStringBuilder.Clear();
        }
    }
}
