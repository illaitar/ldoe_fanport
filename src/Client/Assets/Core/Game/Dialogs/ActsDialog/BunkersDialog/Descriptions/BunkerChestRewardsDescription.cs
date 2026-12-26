// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions.BunkerChestRewardsDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.Descriptions
{
    public class BunkerChestRewardsDescription : Description
    {
        // PORTED_RVA: 0x52fc8e0
        public IList<IList<int>> ViewRewardsOfBunkerLevels { get; }

        // PORTED_RVA: 0x52fc8e8
        public BunkerChestRewardsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ViewRewardsOfBunkerLevels = new List<IList<int>>();
            foreach (object obj in descrNode.GetObjectList("view_rewards_of_bunker_levels"))
            {
                List<int> list = new List<int>();
                foreach (object item in (IEnumerable)obj)
                {
                    list.Add(Convert.ToInt32(item));
                }

                ViewRewardsOfBunkerLevels.Add(list);
            }
        }
    }
}
