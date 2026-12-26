// PORTED_CLASS: LdoeClient.Models.BattlePass.StallSkinBattlePassReward
using Models.Model.BattlePass;
using Models.Model.StallSkins;

namespace LdoeClient.Models.BattlePass
{
    public class StallSkinBattlePassReward : BattlePassRewardModel
    {
        // PORTED_RVA: 0x89fb88c
        public override bool IsSync => true;

        // PORTED_RVA: 0x89fb894
        public IStallSkinDescription StallSkin { get; }

        // PORTED_RVA: 0x89fb89c
        public override RewardType RewardType => RewardType.StallSkin;

        // PORTED_RVA: 0x89fb850
        public StallSkinBattlePassReward(IStallSkinDescription stallSkinDescription, IBattlePass battlePass, bool isPremium, int level, BattlePassLevelModel battlePassLevel)
            : base(battlePass, isPremium, level, battlePassLevel)
        {
            StallSkin = stallSkinDescription;
        }
    }
}
