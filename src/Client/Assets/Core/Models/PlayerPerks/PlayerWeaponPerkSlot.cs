// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerWeaponPerkSlot
using System.Collections.Generic;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerWeaponPerkSlot : PlayerPerkSlotBase
    {
        private DataItem<int> _cooldownData;

        // PORTED_RVA: 0x5c98f60
        public PlayerWeaponPerkSlot(PlayerPerkSlotDescription description, IDictionary<string, object> initNode, ITsNow tsNow)
            : base(description, initNode, tsNow)
        {
        }

        // PORTED_RVA: 0x5c98f64
        public override void SetPerk(IEntity player, string perkId)
        {
            CurrentPerkId = perkId;
            RefreshCooldownData((Player)player);
            CallSetPerk();
            CallUsed();
        }

        // PORTED_RVA: 0x5c990ac
        protected override void OnUsePerk(IEntity player)
        {
            PlayerPerkGradeDescription currentGrade = player.Get<PlayerPerks>("perks")[CurrentPerkId].CurrentGrade;
            currentGrade.UsePrice.Pay(player, null, 1);
            currentGrade.UseReward.Award(player, null);
            _cooldownData.SetValue((int)(TsNow.Now + currentGrade.CooldownAmount.Generate(player, null)));
            CooldownTs = _cooldownData.GetValue();
            currentGrade.PostUseReward.Award(player, null);
            CallUsed();
        }

        // PORTED_RVA: 0x5c99014
        private void RefreshCooldownData(Player player)
        {
            _cooldownData = player.CacheIntDataItems.GetItem(CurrentPerkId, 0);
            CooldownTs = _cooldownData.GetValue();
        }
    }
}
