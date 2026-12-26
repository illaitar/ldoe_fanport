// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.RandomQuestsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class RandomQuestsViewDescription
    {
        // PORTED_RVA: 0x4f797c8
        public string WelcomeMessage { get; }

        // PORTED_RVA: 0x4f797d0
        public string CompleteWessage { get; }

        // PORTED_RVA: 0x4f797d8
        public string ActualPeriodResource { get; }

        // PORTED_RVA: 0x4f797e0
        public string RewardTakenResourceId { get; }

        // PORTED_RVA: 0x4f797e8
        public string NowPeriodAmount { get; }

        // PORTED_RVA: 0x4f797f0
        // PORTED_RVA: 0x4f797f8
        public Dictionary<int, RandomQuestSetViewDescription> Quests { get; private set; }

        // PORTED_RVA: 0x4f784d0
        public RandomQuestsViewDescription(IDictionary<string, object> descrNode)
        {
            WelcomeMessage = descrNode.GetString("welcome_message", string.Empty);
            CompleteWessage = descrNode.GetString("complete_phrase", string.Empty);
            RewardTakenResourceId = descrNode.GetString("reward_taken_resource_id", string.Empty);
            ActualPeriodResource = descrNode.GetString("actual_period_resource", string.Empty);
            NowPeriodAmount = descrNode.GetString("now_period_amount", string.Empty);
            IDictionary<string, object> questsNode = descrNode.GetNode("quests");
            Quests = new Dictionary<int, RandomQuestSetViewDescription>();
            int index = 0;
            foreach (KeyValuePair<string, object> kvp in questsNode)
            {
                Quests[index] = new RandomQuestSetViewDescription(questsNode.GetNode(kvp.Key));
                index++;
            }
        }
    }
}
