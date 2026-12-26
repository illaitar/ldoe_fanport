// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards.BestRewardsItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BestRewards
{
    public class BestRewardsItemViewDescription
    {
        // PORTED_RVA: 0x4fa8ec4
        public IRequirement ClaimedRequirement { get; }

        // PORTED_RVA: 0x4fa8ecc
        public IRequirement AvailableRequirement { get; }

        // PORTED_RVA: 0x4fa8ed4
        public (string, string) Stack { get; }

        // PORTED_RVA: 0x4fa8ee0
        public string Sprite { get; }

        // PORTED_RVA: 0x4fa8ee8
        public BestRewardsItemViewDescription(IDictionary<string, object> node)
        {
            IDictionary<string, object> claimedNode = node.TryGetNode("claimed_requirement");
            ClaimedRequirement = FactoryManager.Factory.Build<IRequirement>(claimedNode.GetString("type", "false"), claimedNode);
            IDictionary<string, object> availableNode = node.TryGetNode("available_requirement");
            AvailableRequirement = FactoryManager.Factory.Build<IRequirement>(availableNode.GetString("type", string.Empty), availableNode);
            Sprite = node.GetString("sprite", string.Empty);
            IList<object> stackList = node.GetObjectList("stack");
            Stack = (Convert.ToString(stackList[0]), Convert.ToString(stackList[1]));
        }
    }
}
