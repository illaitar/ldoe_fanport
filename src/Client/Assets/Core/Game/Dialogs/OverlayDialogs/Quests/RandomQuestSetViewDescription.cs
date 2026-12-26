// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.RandomQuestSetViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class RandomQuestSetViewDescription
    {
        // PORTED_RVA: 0x4f77044
        public IDictionary<string, RandomQuestViewDescription> Quests { get; }

        // PORTED_RVA: 0x4f7704c
        public string CompleteReward { get; }

        // PORTED_RVA: 0x4f77054
        public RandomQuestSetViewDescription(IDictionary<string, object> descrNode)
        {
            CompleteReward = descrNode.GetString("complete_reward", string.Empty);
            Quests = new Dictionary<string, RandomQuestViewDescription>();
            IDictionary<string, object> questsNode = descrNode.GetNode("quests");
            foreach (KeyValuePair<string, object> kvp in questsNode)
            {
                Quests[kvp.Key] = new RandomQuestViewDescription(questsNode.GetNode(kvp.Key));
            }
        }
    }
}
