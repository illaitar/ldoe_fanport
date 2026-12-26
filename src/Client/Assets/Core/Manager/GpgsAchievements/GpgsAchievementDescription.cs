// PORTED_CLASS: Assets.Core.Manager.GpgsAchievements.GpgsAchievementDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Manager.GpgsAchievements
{
    public sealed class GpgsAchievementDescription : Description
    {
        // PORTED_RVA: 0x588e6f4
        public string GpgsId { get; }

        // PORTED_RVA: 0x588e6fc
        public string GpgsType { get; }

        // PORTED_RVA: 0x588e704
        public GpgsAchievementReportType ReportType { get; }

        // PORTED_RVA: 0x588e70c
        public int Target { get; }

        // PORTED_RVA: 0x588e714
        public int ReportInterval { get; }

        // PORTED_RVA: 0x588e71c
        internal IGpgsAchievementProgressDescription Progress { get; }

        // PORTED_RVA: 0x588e724
        public bool HasGpgsId => !string.IsNullOrEmpty(GpgsId);

        // PORTED_RVA: 0x588e744
        public GpgsAchievementDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GpgsId = descrNode.GetString("gpgs_id", "");
            Target = Math.Max(1, descrNode.GetInt("target", 0));
            ReportInterval = Math.Max(1, descrNode.GetInt("report_interval", 1));
            GpgsType = descrNode.GetString("gpgs_type", "standard");
            ReportType = ParseReportType(GpgsType);
            IDictionary<string, object> progressNode = descrNode.GetNode("progress");
            Progress = FactoryManager.Factory.Build<IGpgsAchievementProgressDescription>(progressNode.GetString("type", ""), progressNode);
        }

        // PORTED_RVA: 0x588ea28
        private static GpgsAchievementReportType ParseReportType(string gpgsType)
        {
            string normalized = gpgsType?.ToLowerInvariant();
            if (normalized == "standard")
            {
                return GpgsAchievementReportType.Standard;
            }
            if (normalized == "incremental")
            {
                return GpgsAchievementReportType.Incremental;
            }
            throw new ArgumentOutOfRangeException("gpgsType", gpgsType, null);
        }
    }
}
