// PORTED_CLASS: Models.Message.BattlePass.GetBattlePassRewardsMessage

namespace Models.Message.BattlePass
{
    public class GetBattlePassRewardsMessage : Framework.Legacy.Core.Message.Message
    {
        // PORTED_RVA: 0x8b2a680
        public GetBattlePassRewardsMessage()
            : base("get_battle_pass_rewards")
        {
        }
    }
}
