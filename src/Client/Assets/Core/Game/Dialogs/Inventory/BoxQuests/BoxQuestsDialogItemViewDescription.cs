// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BoxQuests.BoxQuestsDialogItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.BoxQuests
{
    public class BoxQuestsDialogItemViewDescription
    {
        public string SpriteId { get; }
        public string Description { get; }
        public string FactionResourceId { get; }
        public IAmount FactionResourceMaxAmount { get; }
        public IRequirement AvailabilityRequirement { get; }
        public IRequirement WeekAvailabilityRequirement { get; }
        public IReward StartReward { get; }
        public IRequirement BoxTypeRequirementId { get; }
        public IRequirement QuestIsActiveRequirement { get; }

        // PORTED_RVA: 0x51585e8
        public BoxQuestsDialogItemViewDescription(GameManager manager, IDictionary<string, object> data)
        {
            SpriteId = data.GetString("sprite", string.Empty);
            Description = data.GetString("description", string.Empty);
            FactionResourceId = data.GetString("faction_resource", string.Empty);
            FactionResourceMaxAmount = manager.References.Amounts[data.GetString("faction_resource_max_amount_id", string.Empty)].Amount;
            AvailabilityRequirement = manager.References.Requirements[data.GetString("availability_requirement_id", string.Empty)].Requirement;
            WeekAvailabilityRequirement = manager.References.Requirements[data.GetString("week_availability_requirement_id", string.Empty)].Requirement;
            StartReward = manager.References.Rewards[data.GetString("start_reward_id", string.Empty)].Reward;
            BoxTypeRequirementId = manager.References.Requirements[data.GetString("box_type_requirement_id", string.Empty)].Requirement;
            QuestIsActiveRequirement = manager.References.Requirements[data.GetString("quest_is_active_requirement_id", string.Empty)].Requirement;
        }
    }
}
