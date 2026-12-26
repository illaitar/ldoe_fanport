// PORTED_CLASS: Assets.Core.Game.Battle.Quests.QuestCharacterUIViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Battle.Quests
{
    public class QuestCharacterUIViewDescription : Description
    {
        // PORTED_RVA: 0x4a7b528
        public string ResourceId { get; private set; }

        // PORTED_RVA: 0x4a7b538
        public string Notification { get; private set; }

        // PORTED_RVA: 0x4a7b548
        public string Sound { get; private set; }

        // PORTED_RVA: 0x4a7b558
        public QuestCharacterUIViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", "");
            Notification = descrNode.GetString("notification", "");
            Sound = descrNode.GetString("sound", "");
        }
    }
}
