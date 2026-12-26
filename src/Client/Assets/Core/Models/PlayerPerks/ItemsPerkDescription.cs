// PORTED_CLASS: Assets.Core.Models.PlayerPerks.ItemsPerkDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class ItemsPerkDescription : Description.Description
    {
        // PORTED_RVA: 0x5c94a34
        public ItemPerkGroup? Group { get; }

        // PORTED_RVA: 0x5c94a3c
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5c94a44
        public Dictionary<string, ItemPerkGradeDescription> Grades { get; } = new Dictionary<string, ItemPerkGradeDescription>();

        // PORTED_RVA: 0x5c94a4c
        public ItemsPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Group = descrNode.GetEnum<ItemPerkGroup>("group", null);
            AnalyticsCategory = descrNode.GetString("analytics_category", string.Empty);
            IDictionary<string, object> gradesNode = descrNode.GetNode("grades");
            foreach (string key in gradesNode.Keys)
            {
                Grades[key] = new ItemPerkGradeDescription(gradesNode.GetNode(key));
            }
        }
    }
}
