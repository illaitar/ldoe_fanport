// PORTED_CLASS: Assets.Core.Game.Battle.Quests.QuestsCharacterUIViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Battle.Quests
{
    public class QuestsCharacterUIViewDescription
    {
        // PORTED_RVA: 0x4a7b79c
        public List<QuestCharacterUIViewDescription> QuestsDescriptions { get; private set; }

        // PORTED_RVA: 0x4a7b7ac
        public QuestsCharacterUIViewDescription(IDictionary<string, object> descrNode)
        {
            QuestsDescriptions = new List<QuestCharacterUIViewDescription>();
            var nodeList = descrNode.GetNodeList("quests");
            for (int i = 0; i < nodeList.Count; i++)
            {
                QuestsDescriptions.Add(new QuestCharacterUIViewDescription(null, nodeList[i]));
            }
        }
    }
}
