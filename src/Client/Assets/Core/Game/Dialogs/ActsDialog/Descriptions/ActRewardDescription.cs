// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Descriptions.ActRewardDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.ActsDialog.Descriptions
{
    public class ActRewardDescription : Description
    {
        // PORTED_RVA: 0x52e4f4c
        public IReward Reward { get; }

        // PORTED_RVA: 0x52e4f54
        public bool IsPremiumReward { get; }

        // PORTED_RVA: 0x52e4f5c
        public IRequirement ReceivedRequirement { get; }

        // PORTED_RVA: 0x52e42a4
        public ActRewardDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            IsPremiumReward = descrNode.GetBool("is_premium_reward", false);
            ReceivedRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("received_requirement"));
        }
    }
}
