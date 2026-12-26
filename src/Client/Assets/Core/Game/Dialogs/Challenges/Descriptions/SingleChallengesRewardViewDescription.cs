// PORTED_CLASS: Assets.Core.Game.Dialogs.Challenges.Descriptions.SingleChallengesRewardViewDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Challenges.Descriptions
{
    public class SingleChallengesRewardViewDescription
    {
        public List<List<(string, int)>> Rewards { get; }

        // PORTED_RVA: 0x527bca8
        public SingleChallengesRewardViewDescription(IDictionary<string, object> descrNode)
        {
            Rewards = new List<List<(string, int)>>();
            foreach (object item in descrNode.GetObjectList("rewards"))
            {
                List<(string, int)> list = new List<(string, int)>();
                foreach (object inner in (IList<object>)item)
                {
                    IList<object> pair = (IList<object>)inner;
                    list.Add((pair[0].ToString(), Convert.ToInt32(pair[1])));
                }
                Rewards.Add(list);
            }
        }
    }
}
