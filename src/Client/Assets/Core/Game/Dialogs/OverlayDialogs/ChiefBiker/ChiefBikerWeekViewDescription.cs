// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker.ChiefBikerWeekViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker
{
    public class ChiefBikerWeekViewDescription
    {
        // PORTED_RVA: 0x4fad97c
        public string RequirementId { get; }

        // PORTED_RVA: 0x4fad984
        public string QuestsRequirementId { get; }

        // PORTED_RVA: 0x4fad98c
        public string QuestsAmountId { get; }

        // PORTED_RVA: 0x4fad994
        public string QuestsCount { get; }

        // PORTED_RVA: 0x4fad99c
        public string RobberyRequirementId { get; }

        // PORTED_RVA: 0x4fad9a4
        public string StartRewardId { get; }

        // PORTED_RVA: 0x4fad9ac
        public string TimerAmountId { get; }

        // PORTED_RVA: 0x4fad9b4
        public string Message { get; }

        // PORTED_RVA: 0x4fad750
        public ChiefBikerWeekViewDescription(IDictionary<string, object> node)
        {
            RequirementId = node.GetString("requirement_id", string.Empty);
            QuestsRequirementId = node.GetString("quests_requirement_id", string.Empty);
            QuestsAmountId = node.GetString("quests_amount_id", string.Empty);
            QuestsCount = node.GetString("quests_count", string.Empty);
            RobberyRequirementId = node.GetString("robbery_requirement_id", string.Empty);
            StartRewardId = node.GetString("start_reward_id", string.Empty);
            TimerAmountId = node.GetString("timer_amount_id", string.Empty);
            Message = node.GetString("message", string.Empty);
        }
    }
}
