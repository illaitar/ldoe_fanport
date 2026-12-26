// PORTED_CLASS: Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats.PerksDialogViewDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.EpicPerksAndAntiThreats
{
    public class PerksDialogViewDescription : Description
    {
        // PORTED_RVA: 0x51ee968
        public List<PerkDescription> PerksDescriptions { get; }

        // PORTED_RVA: 0x51ee970
        public List<SlotDescription> SlotDescriptions { get; }

        // PORTED_RVA: 0x51ee978
        public IRequirement AccessRequirement { get; }

        // PORTED_RVA: 0x51ee980
        public string TimerId { get; }

        // PORTED_RVA: 0x51ee988
        public IReward PerkAppliedReward { get; }

        // PORTED_RVA: 0x51ee990
        public IReward PerkRemovedReward { get; }

        // PORTED_RVA: 0x51ebc14
        public PerksDialogViewDescription(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            AccessRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("access_requirement"));
            TimerId = descrNode.GetString("timer_id", "");
            PerkAppliedReward = TryBuildReward(descrNode, "perk_applied_reward");
            PerkRemovedReward = TryBuildReward(descrNode, "perk_removed_reward");

            var perksArray = descrNode.GetArray("perks_and_anti_threats");
            PerksDescriptions = new List<PerkDescription>(perksArray.Count);
            for (int i = 0; i < perksArray.Count; i++)
            {
                PerksDescriptions.Add(new PerkDescription(perksArray.GetNode(i)));
            }

            var slotsArray = descrNode.GetArray("slots");
            SlotDescriptions = new List<SlotDescription>(slotsArray.Count);
            for (int i = 0; i < slotsArray.Count; i++)
            {
                SlotDescriptions.Add(new SlotDescription(slotsArray.GetNode(i)));
            }
        }

        // PORTED_RVA: 0x51ee998
        private static IReward TryBuildReward(IDictionary<string, object> descrNode, string key)
        {
            IDictionary<string, object> node = descrNode.TryGetNode(key);
            if (!node.ContainsKey("type"))
            {
                return null;
            }
            return BuildTypedDescription<IReward>(node);
        }
    }
}
