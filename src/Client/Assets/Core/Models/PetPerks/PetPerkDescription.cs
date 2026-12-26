// PORTED_CLASS: Assets.Core.Models.PetPerks.PetPerkDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.PetPerks
{
    public class PetPerkDescription : Description.Description
    {
        // PORTED_RVA: 0x5cbb378
        public IReward ApplyReward { get; private set; }

        // PORTED_RVA: 0x5cbb388
        public IReward CancelReward { get; private set; }

        // PORTED_RVA: 0x5cbb398
        public PetPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ApplyReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("apply_reward"));
            CancelReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("cancel_reward"));
        }
    }
}
