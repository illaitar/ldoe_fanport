// PORTED_CLASS: Assets.Core.Game.Battle.Quests.QuestTaskViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Battle.Quests
{
    public class QuestTaskViewDescription : Description
    {
        // PORTED_RVA: 0x4a7b670
        public string Description { get; }

        // PORTED_RVA: 0x4a7b678
        public string Name { get; }

        // PORTED_RVA: 0x4a7b680
        public bool HideBottomPanel { get; }

        // PORTED_RVA: 0x4a7b688
        public QuestTaskViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
            HideBottomPanel = descrNode.GetBool("hide_bottom_panel", false);
        }
    }
}
