// PORTED_CLASS: Assets.Core.Models.PetFeedItem.PetFeedItemDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.PetFeedItem
{
    public class PetFeedItemDescription : Description.Description
    {
        // PORTED_RVA: 0x5cbb540
        public IAmount Feed { get; private set; }

        // PORTED_RVA: 0x5cbb550
        public IReward Reward { get; private set; }

        // PORTED_RVA: 0x5cbb560
        public IReward AnalyticTrackReward { get; }

        // PORTED_RVA: 0x5cbb568
        public PetFeedItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Feed = BuildTypedDescription<IAmount>(descrNode.TryGetNode("feed"));
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            AnalyticTrackReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("analytic_track_reward"));
        }
    }
}
