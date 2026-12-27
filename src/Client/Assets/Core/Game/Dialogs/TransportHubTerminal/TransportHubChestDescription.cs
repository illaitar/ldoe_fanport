// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubChestDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubChestDescription : Description
    {
        // PORTED_RVA: 0x4dd01f8
        public string Name { get; }

        // PORTED_RVA: 0x4dd0200
        public string Icon { get; }

        // PORTED_RVA: 0x4dd0208
        public string LocationObject { get; }

        // PORTED_RVA: 0x4dd0210
        public IRequirement UnlockRequirement { get; }

        // PORTED_RVA: 0x4dd0218
        public IRequirement ActiveRequirement { get; }

        // PORTED_RVA: 0x4dd0220
        public IReward Reward { get; }

        // PORTED_RVA: 0x4dd0228
        public List<IReward> PossibleRewardsView { get; }

        // PORTED_RVA: 0x4dd0230
        public TransportHubChestDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Name = descrNode.GetString("name", string.Empty);
            Icon = descrNode.GetString("icon", string.Empty);
            LocationObject = descrNode.GetString("location_object", string.Empty);
            UnlockRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("unlock_requirement"));
            ActiveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("active_requirement"));
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            PossibleRewardsView = new List<IReward>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("possible_rewards_view"))
            {
                PossibleRewardsView.Add(BuildTypedDescription<IReward>(node));
            }
        }
    }
}
