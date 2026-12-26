// PORTED_CLASS: Assets.Core.Models.Companions.CompanionCommandDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionCommandDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x44f511c
        public string SkillId { get; }

        // PORTED_RVA: 0x44f5124
        public string CostStat { get; }

        // PORTED_RVA: 0x44f512c
        public string CooldownStat { get; }

        // PORTED_RVA: 0x44f5134
        public string RangeStat { get; }

        // PORTED_RVA: 0x44f513c
        public string ProducerId { get; }

        // PORTED_RVA: 0x44f5144
        public CompanionCommandTargetKind TargetKind { get; }

        // PORTED_RVA: 0x44f514c
        public IReadOnlyList<string> Targets { get; }

        // PORTED_RVA: 0x44f5154
        public CompanionCommandDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SkillId = descrNode.GetString("skill", string.Empty);
            CostStat = descrNode.GetString("cost_stat", string.Empty);
            CooldownStat = descrNode.GetString("cooldown_stat", string.Empty);
            RangeStat = descrNode.GetString("range_stat", string.Empty);
            ProducerId = descrNode.GetString("producer", string.Empty);
            TargetKind = descrNode.GetEnum<CompanionCommandTargetKind>("target").GetValueOrDefault();
            Targets = descrNode.GetStringList("targets");
        }
    }
}
