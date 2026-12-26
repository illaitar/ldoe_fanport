// PORTED_CLASS: Models.Extensions.BattleExtensions
using Models.BattleType;

namespace Models.Extensions
{
    public static class BattleExtensions
    {
        // PORTED_RVA: 0x8c13ef8
        public static bool IsBattleTypeCoop(BattleType.BattleType battleType)
        {
            return battleType == BattleType.BattleType.WaitingRoom || battleType == BattleType.BattleType.CoopParty;
        }
    }
}
