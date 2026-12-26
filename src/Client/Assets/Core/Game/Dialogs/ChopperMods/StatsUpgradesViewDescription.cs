// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.StatsUpgradesViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class StatsUpgradesViewDescription : Description
    {
        // PORTED_RVA: 0x5275398
        // PORTED_RVA: 0x52753a0
        public Dictionary<string, Dictionary<int, float>> TransportStatsUpgrades { get; private set; }

        // PORTED_RVA: 0x52753a8
        public StatsUpgradesViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TransportStatsUpgrades = new Descriptions<Dictionary<int, float>>();
            IDictionary<string, object> statsUpgrades = descrNode.GetNode("stats_upgrades");
            foreach (KeyValuePair<string, object> pair in statsUpgrades)
            {
                Dictionary<int, float> dict = new Dictionary<int, float>();
                foreach (object item in (IEnumerable)pair.Value)
                {
                    IList<object> list = (IList<object>)item;
                    dict.Add(Convert.ToInt32(list[0]), Convert.ToSingle(list[1]));
                }

                TransportStatsUpgrades.Add(pair.Key, dict);
            }
        }
    }
}
