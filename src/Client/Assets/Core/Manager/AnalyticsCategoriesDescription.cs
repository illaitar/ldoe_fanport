// PORTED_CLASS: Assets.Core.Manager.AnalyticsCategoriesDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Manager
{
    public class AnalyticsCategoriesDescription : Description
    {
        // PORTED_RVA: 0x5787da4
        public Dictionary<string, string> QuestsCategories { get; } = new Dictionary<string, string>();

        // PORTED_RVA: 0x5787dac
        public Dictionary<string, List<string>> CategoriesQuests { get; } = new Dictionary<string, List<string>>();

        // PORTED_RVA: 0x5787db4
        public AnalyticsCategoriesDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                List<string> quests = ((IDictionary<string, object>)pair.Value).GetStringList("quests");
                CategoriesQuests.Add(pair.Key, quests);
                foreach (string quest in quests)
                {
                    QuestsCategories.Add(quest, pair.Key);
                }
            }
        }
    }
}
