// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDefenceRewards
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Radio
{
    public static class RadioDefenceRewards
    {
        // PORTED_RVA: 0x4eca5e8
        public static bool Draw(GameManager manager, GameObject group, IReadOnlyList<RewardCell> cells, IReward reward, IArguments arguments, bool claimed = false)
        {
            if (reward != null)
            {
                List<SingleRewardInfo> list = RewardInfoCalculator.GetInfo(reward, manager, arguments).ToList();
                group.SetSafeActive(list.Count > 0);
                if (list.Count > 0)
                {
                    if (claimed)
                    {
                        foreach (SingleRewardInfo info in list)
                        {
                            info.SetClaimed(true);
                        }
                    }

                    RewardsDrawer.DrawRewards(manager, cells, list);
                    return true;
                }
            }

            group.SetSafeActive(false);
            return false;
        }
    }
}
