// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.Descriptions.EventNpcQuestViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.Descriptions
{
    public class EventNpcQuestViewDescription
    {
        // PORTED_RVA: 0x50e14e0
        public string Image { get; }

        // PORTED_RVA: 0x50e14e8
        public string Message { get; }

        // PORTED_RVA: 0x50e14f0
        public string GetDescription { get; }

        // PORTED_RVA: 0x50e14f8
        public string QuestDescription { get; }

        // PORTED_RVA: 0x50e1500
        public string RequirementId { get; }

        // PORTED_RVA: 0x50e1508
        public List<EventNpcQuestRewardViewDescription> Rewards { get; }

        // PORTED_RVA: 0x50dfc8c
        public EventNpcQuestViewDescription(IDictionary<string, object> descrNode)
        {
            Image = descrNode.GetString("image");
            Message = descrNode.GetString("message");
            GetDescription = descrNode.GetString("get_description");
            QuestDescription = descrNode.GetString("quest_description");
            RequirementId = descrNode.GetString("requirement_id");
            IList<IDictionary<string, object>> rewards = descrNode.GetNodeList("rewards");
            Rewards = new List<EventNpcQuestRewardViewDescription>(rewards.Count);
            foreach (IDictionary<string, object> rewardNode in rewards)
            {
                Rewards.Add(new EventNpcQuestRewardViewDescription(rewardNode));
            }
        }
    }
}
