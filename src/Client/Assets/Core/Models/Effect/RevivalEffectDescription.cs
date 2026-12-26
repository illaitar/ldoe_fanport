// PORTED_CLASS: Assets.Core.Models.Effect.RevivalEffectDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class RevivalEffectDescription : TimeEffectDescription
    {
        // PORTED_RVA: 0x5df14cc
        public IReward ReviveReward { get; }

        // PORTED_RVA: 0x5df14d4
        public RevivalEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ReviveReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("revive_reward"));
        }
    }
}
