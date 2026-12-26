// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Quests
{
    public class QuestViewDescription
    {
        // PORTED_RVA: 0x4f75f74
        public string Message1 { get; }

        // PORTED_RVA: 0x4f75f7c
        public string Message2 { get; }

        // PORTED_RVA: 0x4f75f84
        public string Description { get; }

        // PORTED_RVA: 0x4f75f8c
        public string RequirementId { get; }

        // PORTED_RVA: 0x4f75f94
        public string Image { get; }

        // PORTED_RVA: 0x4f75f9c
        public QuestViewDescription(IDictionary<string, object> descrNode)
        {
            Message1 = descrNode.GetString("message_1", string.Empty);
            Message2 = descrNode.GetString("message_2", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            RequirementId = descrNode.GetString("requirement_id", string.Empty);
            Image = descrNode.GetString("image", string.Empty);
        }
    }
}
