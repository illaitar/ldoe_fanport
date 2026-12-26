// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.RandomQuestViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class RandomQuestViewDescription
    {
        // PORTED_RVA: 0x4f775e8
        public string Message { get; }

        // PORTED_RVA: 0x4f775f0
        public string RequirementId { get; }

        // PORTED_RVA: 0x4f775f8
        public string Image { get; }

        // PORTED_RVA: 0x4f77600
        public string ResetQuestProgressRewardId { get; }

        // PORTED_RVA: 0x4f774a4
        public RandomQuestViewDescription(IDictionary<string, object> descrNode)
        {
            Message = descrNode.GetString("message", string.Empty);
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
            Image = descrNode.GetString("image", string.Empty);
            ResetQuestProgressRewardId = descrNode.GetString("reset_quest_progress_reward_id", string.Empty);
        }
    }
}
