// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.Descriptions.EventNpcQuestRewardViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcQuest.Descriptions
{
    public class EventNpcQuestRewardViewDescription
    {
        // PORTED_RVA: 0x50e1388
        public int Count { get; }

        // PORTED_RVA: 0x50e1390
        public string StackId { get; }

        // PORTED_RVA: 0x50e1398
        public string RewardId { get; }

        // PORTED_RVA: 0x50e13a0
        public string RequirementId { get; }

        // PORTED_RVA: 0x50e13a8
        public EventNpcQuestRewardViewDescription(IDictionary<string, object> descrNode)
        {
            Count = descrNode.GetInt("count");
            StackId = descrNode.GetString("stack_id");
            RewardId = descrNode.GetString("reward_id");
            RequirementId = descrNode.GetString("requirement_id");
        }
    }
}
