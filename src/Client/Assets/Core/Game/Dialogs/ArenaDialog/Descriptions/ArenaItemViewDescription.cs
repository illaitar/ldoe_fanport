// PORTED_CLASS: Assets.Core.Game.Dialogs.ArenaDialog.Descriptions.ArenaItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.ArenaDialog.Descriptions
{
    public class ArenaItemViewDescription
    {
        // PORTED_RVA: 0x52d54c0
        public string Name { get; }

        // PORTED_RVA: 0x52d54c8
        public string Image { get; }

        // PORTED_RVA: 0x52d54d0
        public string Description { get; }

        // PORTED_RVA: 0x52d54d8
        public string Perk { get; }

        // PORTED_RVA: 0x52d54e0
        public string RateLabel { get; }

        // PORTED_RVA: 0x52d54e8
        public int RateAmount { get; }

        // PORTED_RVA: 0x52d54f0
        public string StartActionId { get; }

        // PORTED_RVA: 0x52d54f8
        public IList<IReward> Rewards { get; }

        // PORTED_RVA: 0x52d5500
        public ArenaItemViewDescription(IDictionary<string, object> descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Image = descrNode.GetString("image", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            Perk = descrNode.GetString("perk", string.Empty);
            RateLabel = descrNode.GetString("rate_label", string.Empty);
            RateAmount = descrNode.GetInt("rate", 0);
            StartActionId = descrNode.GetString("start_action", string.Empty);
            Rewards = global::Assets.Core.Models.Description.Description.CreateTypedDescriptionList<IReward>(descrNode.GetNodeList("rewards"));
        }

        // PORTED_RVA: 0x52d4714
        public bool CheckToFight(Player player)
        {
            return player.Context.References.Actions[StartActionId].Check(player);
        }

        // PORTED_RVA: 0x52d4984
        public void StartFight(Player player)
        {
            player.Context.References.Actions[StartActionId].Make(player);
        }
    }
}
