// PORTED_CLASS: Models.HidingBlockUtils.HidingBlockUtils
using System;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.BattleAgent;
using Models.Model.CharacterDescription;
using Models.Model.HidingZoneInfo;
using Models.Model.SelectedBattleAgent;

namespace Models.HidingBlockUtils
{
    public class HidingBlockUtils : IHidingBlockUtils
    {
        // PORTED_RVA: 0x8c13df0
        public HidingBlockUtils()
        {
        }

        // PORTED_RVA: 0x8c13648
        public void UpdateHidingBlock(IEntity entity, long duration)
        {
            if (!GetCharacterDescription(entity).IsPlayer)
            {
                return;
            }
            if (!GetBattleAgent(entity).BattleDescription.IsPvp)
            {
                return;
            }
            IHidingZoneInfo hidingZoneInfo = GetHidingZoneInfo(entity);
            long now = entity.Context.Timers.Now;
            long currentBlockOverTs = hidingZoneInfo.BlockOverTs;
            long newBlockOverTs = Math.Max(currentBlockOverTs, now + duration);
            if (newBlockOverTs > currentBlockOverTs)
            {
                hidingZoneInfo.SetBlockOverTs(newBlockOverTs);
            }
        }

        // PORTED_RVA: 0x8c13a94
        private ICharacterDescription GetCharacterDescription(IEntity entity)
        {
            return entity.Get<ISelectedModel<ICharacterDescription>>("d").Value;
        }

        // PORTED_RVA: 0x8c13bdc
        private IBattleAgent GetBattleAgent(IEntity entity)
        {
            return entity.Get<ISelectedBattleAgent>("battle_agent").Value;
        }

        // PORTED_RVA: 0x8c13d20
        private IHidingZoneInfo GetHidingZoneInfo(IEntity entity)
        {
            return entity.Get<IHidingZoneInfo>("hiding_zone_info");
        }
    }
}
