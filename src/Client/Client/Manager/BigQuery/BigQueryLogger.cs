// PORTED_CLASS: Client.Manager.BigQuery.BigQueryLogger
using System;
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Client.Manager.BigQuery
{
    public class BigQueryLogger : IBigQueryLogger
    {
        private readonly AnalyticsManager _analyticsManager;

        // PORTED_RVA: 0x4ea9a6c
        public BigQueryLogger(AnalyticsManager analyticsManager)
        {
            _analyticsManager = analyticsManager;
        }

        // PORTED_RVA: 0x4ea9a9c
        public void Log(
            string category,
            string action,
            string label,
            int value = 1,
            string sublabel = "",
            IDictionary<string, object> additionalFields = null)
        {
            _analyticsManager.CustomTrack(true, false, category, action, label, value, sublabel, additionalFields);
        }

        // PORTED_RVA: 0x4ea9ae4
        public void LogException(string category, string action, string label, Exception exception)
        {
            var (targetSite, name) = exception.ExtractExceptionCompact();
            _analyticsManager.CustomTrack(true, false, category, action, label, 1, targetSite + "_" + name);
        }
    }
}
