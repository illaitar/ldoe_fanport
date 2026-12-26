// PORTED_CLASS: Assets.Core.Game.Battle.Quests.QuestsTasksViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Battle.Quests
{
    public class QuestsTasksViewDescription : Descriptions<QuestTaskViewDescription>
    {
        // PORTED_RVA: 0x4a7ba20
        public QuestsTasksViewDescription(IDictionary<string, object> viewNode)
        {
            foreach (var kv in viewNode)
            {
                Add(kv.Key, new QuestTaskViewDescription(kv.Key, viewNode.GetNode(kv.Key)));
            }
        }
    }
}
