// PORTED_CLASS: LdoeClient.Models.BattlePass.GachaBattlePassReward
using Models.Model.BattlePass;
using Models.Model.DescriptionCounter;
using Models.Model.Gacha;

namespace LdoeClient.Models.BattlePass
{
    public class GachaBattlePassReward : BattlePassRewardModel
    {
        // PORTED_RVA: 0x89fb23c
        public override bool IsSync => true;

        // PORTED_RVA: 0x89fb244
        public IGachaDescription Gacha { get; }

        public int Count { get; }

        // PORTED_RVA: 0x89fb24c
        public override RewardType RewardType => RewardType.Gacha;

        // PORTED_RVA: 0x89fb0f0
        public GachaBattlePassReward(IDescriptionCounter<IGachaDescription> reward, IBattlePass battlePass, bool isPremium, int level, BattlePassLevelModel battlePassLevel)
            : base(battlePass, isPremium, level, battlePassLevel)
        {
            Gacha = reward.Description;
            Count = reward.Count;
        }
    }
}
