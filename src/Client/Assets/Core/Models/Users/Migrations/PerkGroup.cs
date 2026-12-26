// PORTED_CLASS: Assets.Core.Models.Users.Migrations.PerkGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    internal class PerkGroup
    {
        // PORTED_RVA: 0x600193c
        public IList<string> Perks { get; private set; }
        // PORTED_RVA: 0x600194c
        public string ExperienceResource { get; private set; }
        // PORTED_RVA: 0x600195c
        public IList<int> ExperienceTable { get; private set; }
        // PORTED_RVA: 0x600196c
        public string UsedPointsResource { get; private set; }

        // PORTED_RVA: 0x6000ab4
        public PerkGroup(IDictionary<string, object> node)
        {
            Perks = node.GetStringList("perks");
            ExperienceResource = node.GetString("experience_resource", "");
            ExperienceTable = node.GetIntList("experience_table");
            UsedPointsResource = node.GetString("used_points_resource", "");
        }
    }
}
