// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.DogsAbilities.PerkInRankViewDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.DogsAbilities
{
    public class PerkInRankViewDescription : Description
    {
        // PORTED_RVA: 0x4ef8448
        public string PerkId { get; }

        // PORTED_RVA: 0x4ef8450
        public string DropChanceStateId { get; }

        // PORTED_RVA: 0x4ef8458
        public IAmount PerkDropChance { get; }

        // PORTED_RVA: 0x4ef8460
        public PerkInRankViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PerkId = descrNode.GetString("perk_id", string.Empty);
            DropChanceStateId = descrNode.GetString("drop_chance_state_id", "gacha_rewards_probability_state");
            PerkDropChance = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue<object>("perk_drop_chance", 0));
        }
    }
}
