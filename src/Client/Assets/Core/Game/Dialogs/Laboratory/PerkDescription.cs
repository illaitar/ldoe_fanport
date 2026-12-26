// PORTED_CLASS: Assets.Core.Game.Dialogs.Laboratory.PerkDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Laboratory
{
    public class PerkDescription
    {
        // PORTED_RVA: 0x4fceed8
        public string Icon { get; }

        // PORTED_RVA: 0x4fceee0
        public string Name { get; }

        // PORTED_RVA: 0x4fceee8
        public string Description { get; }

        // PORTED_RVA: 0x4fceef0
        public string[] DescriptionParameters { get; }

        // PORTED_RVA: 0x4fceef8
        public string RequirementId { get; }

        // PORTED_RVA: 0x4fcef00
        public string StartRewardId { get; }

        // PORTED_RVA: 0x4fcef08
        public int Rarity { get; }

        // PORTED_RVA: 0x4fcddcc
        public PerkDescription(IDictionary<string, object> perkData)
        {
            Icon = perkData.GetString("icon", string.Empty);
            Name = perkData.GetString("name", string.Empty);
            Description = perkData.GetString("description", string.Empty);
            DescriptionParameters = perkData.GetStringList("description_parameters").ToArray();
            RequirementId = perkData.GetString("requirement_id", string.Empty);
            StartRewardId = perkData.GetString("start_reward_id", string.Empty);
            Rarity = perkData.GetInt("rarity", 1);
        }
    }
}
