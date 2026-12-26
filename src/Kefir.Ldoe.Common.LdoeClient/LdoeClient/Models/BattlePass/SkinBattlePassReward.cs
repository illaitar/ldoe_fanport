// PORTED_CLASS: LdoeClient.Models.BattlePass.SkinBattlePassReward
using Models.Model.BattlePass;
using Models.Model.Skin;
using Models.Model.SkinGroup;
using Models.Model.SkinReward;

namespace LdoeClient.Models.BattlePass
{
    public class SkinBattlePassReward : BattlePassRewardModel
    {
        // PORTED_RVA: 0x89fb830
        public override bool IsSync => false;

        // PORTED_RVA: 0x89fb838
        public ISkinGroupDescription SkinGroup { get; }

        // PORTED_RVA: 0x89fb840
        public ISkinDescription Skin { get; }

        // PORTED_RVA: 0x89fb848
        public override RewardType RewardType => RewardType.Skin;

        // PORTED_RVA: 0x89fb6dc
        public SkinBattlePassReward(ISkinRewardDescription reward, IBattlePass battlePass, bool isPremium, int level, BattlePassLevelModel battlePassLevel)
            : base(battlePass, isPremium, level, battlePassLevel)
        {
            Skin = reward.Skin;
            SkinGroup = reward.SkinGroup;
        }
    }
}
