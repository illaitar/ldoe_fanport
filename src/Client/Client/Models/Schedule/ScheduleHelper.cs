// PORTED_CLASS: Client.Models.Schedule.ScheduleHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Client.Models.Schedule
{
    internal static class ScheduleHelper
    {
        public const string SeasonAnchorId = "season_live_ops_events_global_start_ts";
        public const double EndInclusiveOffsetSec = 1d;

        // PORTED_RVA: 0x4a2ca80
        public static double InclusiveActive(double activeSec)
        {
            return activeSec > 0d ? activeSec - EndInclusiveOffsetSec : activeSec;
        }

        // PORTED_RVA: 0x4a2b270
        public static double ParseDuration(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0d;
            }
            int num = int.Parse(value.Substring(0, value.Length - 1));
            char unit = value[value.Length - 1];
            return unit switch
            {
                'm' => num * 60d,
                'h' => num * 3600d,
                'd' => num * 86400d,
                _ => num,
            };
        }

        // PORTED_RVA: 0x4a2b5bc
        public static double PeriodicBorder(double start, double period, double span, double now)
        {
            if (start <= now)
            {
                int cycles = (int)((now - start) / period);
                start += cycles * period;
                if (now - start >= span)
                {
                    start += period;
                }
            }
            return start;
        }

        // PORTED_RVA: 0x4a2b31c
        public static double WindowChain(IList<double> starts, double activeSec, double now)
        {
            if (starts.Count == 0)
            {
                return 0d;
            }
            for (int i = 0; i < starts.Count - 1; i++)
            {
                if (now <= starts[i] + activeSec)
                {
                    return starts[i];
                }
            }
            return starts[starts.Count - 1];
        }

        // PORTED_RVA: 0x4a2b068
        public static void ParseAnchor(IDictionary<string, object> anchor, out bool hasFixed, out double fixedAnchor, out double offsetSec)
        {
            hasFixed = anchor != null && anchor.ContainsKey("fixed");
            fixedAnchor = hasFixed ? Convert.ToDouble(anchor.GetValue("fixed", 0)) : 0d;
            offsetSec = anchor != null ? ParseDuration(anchor.GetString("offset", string.Empty)) : 0d;
        }

        // PORTED_RVA: 0x4a2b228
        public static IAmount BuildAmount(IDictionary<string, object> node)
        {
            return Description.BuildTypedDescription<IAmount>(node);
        }

        // PORTED_RVA: 0x4a2ab0c
        public static IRequirement BuildRequirement(IDictionary<string, object> node)
        {
            return Description.BuildTypedDescription<IRequirement>(node);
        }

        // PORTED_RVA: 0x4a2aa18
        public static IDictionary<string, object> External(string id)
        {
            return new Dictionary<string, object>
            {
                { "type", "external" },
                { "id", id },
            };
        }

        // PORTED_RVA: 0x4a2bd2c
        public static IDictionary<string, object> EventModel(string model, string select)
        {
            return new Dictionary<string, object>
            {
                { "type", "event_model" },
                { "model", model },
                { "select", select },
            };
        }

        // PORTED_RVA: 0x4a2be54
        public static IDictionary<string, object> EventModelAvailable(string model, string filter)
        {
            Dictionary<string, object> result = new Dictionary<string, object>
            {
                { "type", "event_model_available" },
                { "model", model },
            };
            if (!string.IsNullOrEmpty(filter))
            {
                result["filter_by"] = filter;
            }
            return result;
        }

        // PORTED_RVA: 0x4a2bf98
        public static IDictionary<string, object> EventModelSoonAvailable(string model)
        {
            return new Dictionary<string, object>
            {
                { "type", "event_model_soon_available" },
                { "model", model },
            };
        }

        // PORTED_RVA: 0x4a2cd14
        public static IDictionary<string, object> LocalTimezoneOffset()
        {
            return new Dictionary<string, object>
            {
                { "type", "local_timezone_offset" },
            };
        }
    }
}
