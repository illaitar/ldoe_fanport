// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.ThreatDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class ThreatDescription
    {
        // PORTED_RVA: 0x4fcef10
        public string Description { get; }

        // PORTED_RVA: 0x4fcef18
        public string[] DescriptionParameters { get; }

        // PORTED_RVA: 0x4fcef20
        public string RequirementId { get; }

        // PORTED_RVA: 0x4fcef28
        public string RewardId { get; }

        // PORTED_RVA: 0x4fcef30
        public string Icon { get; }

        // PORTED_RVA: 0x4fcdfd0
        public ThreatDescription(IDictionary<string, object> data)
        {
            Description = data.GetString("description", string.Empty);
            DescriptionParameters = data.GetStringList("description_parameters").ToArray();
            RequirementId = data.GetString("requirement_id", string.Empty);
            RewardId = data.GetString("reward_id", string.Empty);
            Icon = data.GetString("icon", string.Empty);
        }
    }
}
