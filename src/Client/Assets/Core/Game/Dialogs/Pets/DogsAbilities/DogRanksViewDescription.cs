// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.DogRanksViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class DogRanksViewDescription
    {
        // PORTED_RVA: 0x4ef7590
        public List<DogRankViewDescription> RanksDescriptions { get; }

        // PORTED_RVA: 0x4ef7598
        public string ShowChanceIncreaseRankStateId { get; }

        // PORTED_RVA: 0x4ef75a0
        public IDictionary<string, float> ChanceIncreaseRank { get; }

        // PORTED_RVA: 0x4ef75a8
        public DogRanksViewDescription(IDictionary<string, object> paramsNode)
        {
            RanksDescriptions = new List<DogRankViewDescription>();
            IDictionary<string, object> ranksNode = paramsNode.GetNode("ranks");
            foreach (string key in ranksNode.Keys)
            {
                RanksDescriptions.Add(new DogRankViewDescription(ranksNode.GetNode(key)));
            }

            ShowChanceIncreaseRankStateId = paramsNode.GetString("show_chance_increase_rank_state_id", "gacha_rewards_probability_state");
            ChanceIncreaseRank = paramsNode.GetFloatDictionary("chance_increase_rank");
        }
    }
}
