// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkSlot
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkSlot : PlayerPerkSlotBase
    {
        // PORTED_RVA: 0x5c965a0
        public PlayerPerkSlot(PlayerPerkSlotDescription description, IDictionary<string, object> initNode, ITsNow tsNow)
            : base(description, initNode, tsNow)
        {
        }

        // PORTED_RVA: 0x5c96698
        public override void SetPerk(IEntity player, string perkId)
        {
            CurrentPerkId = perkId;
            PlayerPerk perk = player.Get<PlayerPerks>("perks")[perkId];
            CooldownTs = TsNow.Now + perk.CurrentGrade.CooldownAmount.Generate(player, null);
            CallSetPerk();
            CallUsed();
        }

        // PORTED_RVA: 0x5c96b38
        protected override void OnUsePerk(IEntity player)
        {
            PlayerPerkGradeDescription currentGrade = player.Get<PlayerPerks>("perks")[CurrentPerkId].CurrentGrade;
            currentGrade.UsePrice.Pay(player, null, 1);
            currentGrade.UseReward.Award(player, null);
            CooldownTs = TsNow.Now + currentGrade.CooldownAmount.Generate(player, null);
            currentGrade.PostUseReward.Award(player, null);
            CallUsed();
        }
    }
}
