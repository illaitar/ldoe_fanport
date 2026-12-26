// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SummonBoss.SummonBossDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.SummonBoss
{
    public class SummonBossDescription
    {
        public readonly string Name;
        public readonly string Icon;
        public readonly List<SummonBossLevelDescription> Levels;
        public readonly string LevelResourceId;

        // PORTED_RVA: 0x5094dd0
        public SummonBossDescription(IDictionary<string, object> descrNode)
        {
            Icon = descrNode.GetString("icon", string.Empty);
            Name = descrNode.GetString("name", string.Empty);
            LevelResourceId = descrNode.GetString("resource_id", string.Empty);
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("levels");
            Levels = new List<SummonBossLevelDescription>(nodeList.Count);
            foreach (IDictionary<string, object> levelNode in nodeList)
            {
                Levels.Add(new SummonBossLevelDescription(levelNode));
            }
        }
    }
}
