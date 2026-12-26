// PORTED_CLASS: Assets.Core.Models.Location.LootObjectGenerateDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class LootObjectGenerateDescription : SimpleObjectGenerateDescription
    {
        // PORTED_RVA: 0x5d1226c
        public IReward Reward { get; }

        // PORTED_RVA: 0x5d12274
        public LootObjectGenerateDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
        }
    }
}
