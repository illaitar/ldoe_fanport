// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.TransportPlatformObjectComponentDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class TransportPlatformObjectComponentDescription : LocationTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fb87dc
        public string PartyId { get; }

        // PORTED_RVA: 0x5fb87e4
        public IReward StopReward { get; }

        // PORTED_RVA: 0x5fb87ec
        public TransportPlatformObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PartyId = descrNode.GetString("party_id", string.Empty);
            IDictionary<string, object> node = descrNode.TryGetNode("stop_reward");
            StopReward = FactoryManager.Factory.Build<IReward>(node.GetString("type", string.Empty), node);
        }
    }
}
